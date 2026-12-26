using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using university.ai.assistant.Data;

namespace university.ai.assistant.Controllers;

[Route("auth")]
public class AuthController : Controller
{
    private readonly IDbContextFactory<AppDbContext> _dbFactory;
    private readonly IPasswordHasher<User> _passwordHasher;

    public AuthController(
        IDbContextFactory<AppDbContext> dbFactory,
        IPasswordHasher<User> passwordHasher)
    {
        _dbFactory = dbFactory;
        _passwordHasher = passwordHasher;
    }

    [HttpPost("login")]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(
        [FromForm] string email,
        [FromForm] string password)
    {
        if (string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrWhiteSpace(password))
        {
            return Redirect("/?error=1");
        }

        await using var db = await _dbFactory.CreateDbContextAsync();

        var user = await db.User
            .Include(u => u.Role)
            .FirstOrDefaultAsync(u =>
                u.Email == email.Trim() &&
                !u.IsDeleted);

        if (user == null || user.Role == null)
        {
            return Redirect("/?error=1");
        }

        PasswordVerificationResult result;

        try
        {
            result = _passwordHasher.VerifyHashedPassword(
                user,
                user.Password,
                password);
        }
        catch (FormatException)
        {
            return Redirect("/?error=1");
        }

        if (result == PasswordVerificationResult.Failed)
        {
            return Redirect("/?error=1");
        }

        if (result == PasswordVerificationResult.SuccessRehashNeeded)
        {
            user.Password = _passwordHasher.HashPassword(
                user, password);

            await db.SaveChangesAsync();
        }

        // Create user claims
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.ID.ToString()),
            new Claim(ClaimTypes.Name, user.FullName),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Role, user.Role.Name)
        };

        // Create authenticated identity
        var identity = new ClaimsIdentity(
            claims,
            CookieAuthenticationDefaults.AuthenticationScheme);

        var principal = new ClaimsPrincipal(identity);

        // Create authentication cookie
        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            principal);

        return Redirect("/home");
    }

    [HttpPost("logout")]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(
            CookieAuthenticationDefaults.AuthenticationScheme);

        return Redirect("/");
    }
}