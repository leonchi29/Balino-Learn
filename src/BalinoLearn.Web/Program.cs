using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.Authentication.Cookies;
using BalinoLearn.Web.Components;
using BalinoLearn.Web.Data;
using BalinoLearn.Web.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Authentication with Entra ID
builder.Services.AddAuthentication(options =>
{
    options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = OpenIdConnectDefaults.AuthenticationScheme;
})
.AddCookie()
.AddOpenIdConnect(options =>
{
    var entraConfig = builder.Configuration.GetSection("EntraID");
    options.Authority = $"https://login.microsoftonline.com/{entraConfig["TenantId"]}/v2.0";
    options.ClientId = entraConfig["ClientId"];
    options.ClientSecret = entraConfig["ClientSecret"];
    options.ResponseType = "code";
    options.SaveTokens = true;
    options.Scope.Add("openid");
    options.Scope.Add("profile");
    options.Scope.Add("email");
    options.CallbackPath = "/signin-oidc";
    options.SignedOutCallbackPath = "/signout-callback-oidc";
});

// Database - SQL Server for production, SQLite for development
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")!;
if (connectionString.Contains("Data Source=") && !connectionString.Contains("tcp:"))
{
    builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlite(connectionString));
}
else
{
    builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlServer(connectionString));
}

// Application services
builder.Services.AddScoped<ICourseService, CourseService>();
builder.Services.AddScoped<IModuleService, ModuleService>();
builder.Services.AddScoped<ILessonService, LessonService>();
builder.Services.AddScoped<IFileService, FileService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IUserProgressService, UserProgressService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

// Auto-create database in development
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await db.Database.EnsureCreatedAsync();

    // Seed admin user if none exists
    if (!await db.Users.AnyAsync(u => u.Role == BalinoLearn.Web.Models.UserRole.Admin))
    {
        db.Users.Add(new BalinoLearn.Web.Models.User
        {
            Name = "Carlitos",
            Email = "carlitos.leon@gearsolutions.cl",
            PasswordHash = Convert.ToBase64String(
                System.Security.Cryptography.SHA256.HashData(
                    System.Text.Encoding.UTF8.GetBytes("253617Mj"))),
            Role = BalinoLearn.Web.Models.UserRole.Admin
        });
        await db.SaveChangesAsync();
    }
}

app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAuthentication();
app.UseAuthorization();
app.UseAntiforgery();

// Entra ID login endpoint
app.MapGet("/login-entra", (HttpContext context) =>
{
    return Results.Challenge(new Microsoft.AspNetCore.Authentication.AuthenticationProperties
    {
        RedirectUri = "/entra-callback"
    }, [OpenIdConnectDefaults.AuthenticationScheme]);
});

// Callback after Entra ID login - create/find user and set session
app.MapGet("/entra-callback", async (HttpContext context, AppDbContext db, IAuthService authService) =>
{
    var email = context.User.FindFirst("preferred_username")?.Value
        ?? context.User.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value
        ?? context.User.FindFirst("email")?.Value;
    var name = context.User.FindFirst("name")?.Value
        ?? context.User.FindFirst(System.Security.Claims.ClaimTypes.Name)?.Value
        ?? "Usuario";

    if (string.IsNullOrEmpty(email))
    {
        return Results.Redirect("/login?error=no-email");
    }

    // Find or create user
    var user = await db.Users.FirstOrDefaultAsync(u => u.Email == email);
    if (user == null)
    {
        user = new BalinoLearn.Web.Models.User
        {
            Name = name,
            Email = email,
            PasswordHash = "ENTRA_ID",
            Role = BalinoLearn.Web.Models.UserRole.Student,
            CreatedAt = DateTime.UtcNow
        };
        db.Users.Add(user);
        await db.SaveChangesAsync();
    }

    // Login the user in our app session
    await authService.LoginAsync(email, "ENTRA_ID_BYPASS");

    return Results.Redirect("/");
});

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
