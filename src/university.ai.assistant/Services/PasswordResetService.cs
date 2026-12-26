using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using System.Security.Cryptography;
using System.Text;
using university.ai.assistant.Data;

namespace university.ai.assistant.Services;

public class PasswordResetService
{
    private readonly IMemoryCache _cache;
    private readonly IDbContextFactory<AppDbContext> _dbFactory;
    private readonly EmailService _emailService;
    private readonly IPasswordHasher<User> _passwordHasher;
    private readonly ILogger<PasswordResetService> _logger;

    private static readonly byte[] SecretKey =
        RandomNumberGenerator.GetBytes(32);

    private static readonly object CacheLock = new();

    public PasswordResetService(
        IMemoryCache cache,
        IDbContextFactory<AppDbContext> dbFactory,
        EmailService emailService,
        IPasswordHasher<User> passwordHasher,
        ILogger<PasswordResetService> logger)
    {
        _cache = cache;
        _dbFactory = dbFactory;
        _emailService = emailService;
        _passwordHasher = passwordHasher;
        _logger = logger;
    }

    private sealed class ResetEntry
    {
        public required byte[] CodeHash { get; init; }
        public required string OriginalPasswordHash { get; init; }
        public int Attempts { get; set; }
    }

    private static byte[] ProtectCode(int userId, string code)
    {
        return HMACSHA256.HashData(
            SecretKey,
            Encoding.UTF8.GetBytes($"{userId}:{code}"));
    }

    public async Task SendCodeAsync(string email)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();

        var user = await db.User
            .AsNoTracking()
            .FirstOrDefaultAsync(u =>
                u.Email == email.Trim() &&
                !u.IsDeleted);

        if (user == null)
            return;

        var cacheKey = $"PasswordReset:{user.ID}";
        var cooldownKey = $"PasswordResetCooldown:{user.ID}";

        var code = RandomNumberGenerator
            .GetInt32(0, 1000000)
            .ToString("D6");

        var entry = new ResetEntry
        {
            CodeHash = ProtectCode(user.ID, code),
            OriginalPasswordHash = user.Password
        };

        lock (CacheLock)
        {
            if (_cache.TryGetValue(cooldownKey, out _))
                return;

            _cache.Set(
                cooldownKey,
                true,
                TimeSpan.FromMinutes(1));

            _cache.Set(
                cacheKey,
                entry,
                TimeSpan.FromMinutes(15));
        }

        var subject = "University AI Assistant - Password Reset";

        var body = $"""
            <div style="font-family:Arial,sans-serif;
                        max-width:500px;
                        margin:auto;
                        padding:30px;">

                <h2>University AI Assistant</h2>

                <h3>Password reset</h3>

                <p>Your verification code is:</p>

                <div style="background-color:#f1f3f5;
                            padding:20px;
                            text-align:center;
                            font-size:32px;
                            font-weight:bold;
                            letter-spacing:8px;
                            border-radius:10px;">
                    {code}
                </div>

                <p>This code expires in 15 minutes.</p>

                <p>Do not share this code with anyone.</p>

                <p>If you did not request a password reset,
                   you can ignore this email.</p>

                <hr>

                <small>University AI Assistant</small>

            </div>
            """;

        try
        {
            await _emailService.SendEmailAsync(
                user.Email, subject, body);
        }
        catch (Exception ex)
        {
            lock (CacheLock)
            {
                if (_cache.TryGetValue<ResetEntry>(
                    cacheKey, out var current) &&
                    ReferenceEquals(current, entry))
                {
                    _cache.Remove(cacheKey);
                    _cache.Remove(cooldownKey);
                }
            }

            _logger.LogError(
                "Password reset delivery failed. Error type: {Type}",
                ex.GetType().Name);
        }
    }

    public async Task<bool> ResetPasswordAsync(string email, string code, string newPassword)
    {
        if (string.IsNullOrWhiteSpace(newPassword) ||
            newPassword.Length < 15 ||
            newPassword.Length > 256 ||
            code.Length != 6 ||
            !code.All(char.IsAsciiDigit))
        {
            return false;
        }

        await using var db = await _dbFactory.CreateDbContextAsync();

        var user = await db.User
            .AsNoTracking()
            .FirstOrDefaultAsync(u =>
                u.Email == email.Trim() &&
                !u.IsDeleted);

        if (user == null)
            return false;

        var cacheKey = $"PasswordReset:{user.ID}";

        lock (CacheLock)
        {
            if (!_cache.TryGetValue<ResetEntry>(
                cacheKey, out var entry) ||
                entry == null)
            {
                return false;
            }

            if (entry.OriginalPasswordHash != user.Password)
            {
                _cache.Remove(cacheKey);
                return false;
            }

            var enteredCodeHash = ProtectCode(user.ID, code);

            if (!CryptographicOperations.FixedTimeEquals(
                entry.CodeHash, enteredCodeHash))
            {
                entry.Attempts++;

                if (entry.Attempts >= 5)
                    _cache.Remove(cacheKey);

                return false;
            }

            // Consume the code so it cannot be reused.
            _cache.Remove(cacheKey);
        }

        var newPasswordHash =
            _passwordHasher.HashPassword(user, newPassword);

        var updatedRows = await db.User
            .Where(u =>
                u.ID == user.ID &&
                !u.IsDeleted &&
                u.Password == user.Password)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(u => u.Password, newPasswordHash));

        return updatedRows == 1;
    }
}