using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using university.ai.assistant.Components;
using university.ai.assistant.Data;
using university.ai.assistant.Services;

var builder = WebApplication.CreateBuilder(args);

// Builder for SQL Server connection
builder.Services.AddDbContextFactory<AppDbContext>(options =>
options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Add services to the container
builder.Services
    .AddRazorComponents()
    .AddInteractiveServerComponents();

// Localization
builder.Services.AddLocalization();

// Controllers
builder.Services.AddControllersWithViews();

// Authentication
builder.Services.AddAuthentication(
    CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/";
        options.LogoutPath = "/auth/logout";

        options.Cookie.Name = "UniversityAssistant.Auth";
        options.Cookie.HttpOnly = true;
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
        options.Cookie.SameSite = SameSiteMode.Lax;

        options.ExpireTimeSpan = TimeSpan.FromHours(2);
        options.SlidingExpiration = true;

        options.Events.OnRedirectToAccessDenied = context =>
        {
            context.Response.Redirect("/?status=denied");
            return Task.CompletedTask;
        };
    });

// Authorization
builder.Services.AddAuthorization();

// Authentication state for Blazor components
builder.Services.AddCascadingAuthenticationState();

// Password hashing
builder.Services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();

// Memory cache for verification codes
builder.Services.AddMemoryCache();

// Email service
builder.Services.AddScoped<EmailService>();

// Password recovery service
builder.Services.AddScoped<PasswordResetService>();

var app = builder.Build();

// Supported cultures
string[] supportedCultures = ["en-US", "de-DE", "it-IT"];

var localizationOptions = new RequestLocalizationOptions()
    .SetDefaultCulture(supportedCultures[0])
    .AddSupportedCultures(supportedCultures)
    .AddSupportedUICultures(supportedCultures);

app.UseRequestLocalization(localizationOptions);

// Configure the HTTP request pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseStatusCodePagesWithReExecute(
    "/not-found",
    createScopeForStatusCodePages: true);

app.UseHttpsRedirection();

// Authentication and authorization
app.UseAuthentication();
app.UseAuthorization();

app.UseAntiforgery();

app.MapControllers();
app.MapStaticAssets();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();