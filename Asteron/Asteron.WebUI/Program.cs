
using Asteron.Shared.DTOs.AuthDTOs;
using Asteron.WebUI.Auth;
using Asteron.WebUI.Components;
using Asteron.WebUI.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Components.Server.Circuits;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddHttpContextAccessor();
builder.Services.AddTransient<BearerTokenHandler>();

builder.Services.AddSingleton<TabSessionTracker>();
builder.Services.AddScoped<CircuitHandler>(sp => sp.GetRequiredService<TabSessionTracker>());

// Antiforgery
builder.Services.AddAntiforgery();

// API bağlantısı + otomatik Bearer token ekleyici
builder.Services.AddHttpClient("AsteronAPI", client =>
{
    client.BaseAddress = new Uri(
        builder.Configuration["ApiSettings:BaseUrl"]!
    );
})
.AddHttpMessageHandler<BearerTokenHandler>();

// Servis kayıtları
builder.Services.AddScoped<AuthService>();

builder.Services.AddScoped<UserApiService>();

builder.Services.AddScoped<WorkspaceApiService>();
builder.Services.AddScoped<WorkspaceMemberApiService>();
builder.Services.AddScoped<WorkspaceTagApiService>();

builder.Services.AddScoped<BoardApiService>();
builder.Services.AddScoped<BoardMemberApiService>();
builder.Services.AddScoped<BoardTagApiService>();

builder.Services.AddScoped<ListApiService>();

builder.Services.AddScoped<TaskCardApiService>();
builder.Services.AddScoped<TaskCardMemberApiService>();
builder.Services.AddScoped<TaskCardTagApiService>();
builder.Services.AddScoped<TaskCardAttachmentApiService>();

builder.Services.AddScoped<NavigationService>();

// Cookie Authentication
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.Cookie.Name = "auth_token";
        options.LoginPath = "/login";
        options.AccessDeniedPath = "/access-denied";
        options.ExpireTimeSpan = TimeSpan.FromMinutes(30);
        options.SlidingExpiration = true;
    });

builder.Services.AddAuthorization();
builder.Services.AddCascadingAuthenticationState();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseAuthentication();
app.UseAuthorization();

app.UseAntiforgery();

// LOGIN ENDPOINT
app.MapPost("/auth/login", async (
    HttpContext context,
    IAntiforgery antiforgery,
    AuthService authService) =>
{
    // Antiforgery kontrolü
    await antiforgery.ValidateRequestAsync(context);

    var form = await context.Request.ReadFormAsync();

    var request = new LoginRequest
    {
        Email = form["Email"].ToString(),
        Password = form["Password"].ToString()
    };

    // WebAPI üzerinden JWT al
    var result = await authService.LoginAsync(request);

    if (!result.IsSuccess ||
        result.Data is null ||
        string.IsNullOrWhiteSpace(result.Data.AccessToken))
    {
        return Results.Redirect("/login?error=invalid");
    }

    // Cookie içerisine kullanıcı bilgilerini ve JWT'yi ekle
    var claims = new List<Claim>
    {
        new(ClaimTypes.NameIdentifier, result.Data.UserId.ToString()),
        new(ClaimTypes.Name, result.Data.FullName),
        new(ClaimTypes.Email, result.Data.Email),
        new("access_token", result.Data.AccessToken)
    };

    var identity = new ClaimsIdentity(
        claims,
        CookieAuthenticationDefaults.AuthenticationScheme);

    var principal = new ClaimsPrincipal(identity);

    await context.SignInAsync(
        CookieAuthenticationDefaults.AuthenticationScheme,
        principal,
        new AuthenticationProperties
        {
            IsPersistent = true,
            AllowRefresh = true
        });

    return Results.Redirect("/dashboard");
});

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
