using System.Globalization;
using System.Net;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MassVis.Business.Interfaces;
using MassVis.Business.Services;
using MassVis.Data.Interfaces;
using MassVis.Data.Repositories;
using MassVis.Web.Security;
using MassVis.Web.Localization;

var builder = WebApplication.CreateBuilder(args);

// This baseline intentionally has no real identity provider, database or production host.
if (!builder.Environment.IsDevelopment())
    throw new InvalidOperationException("MassVis is a local development preview only.");

CultureInfo.DefaultThreadCurrentCulture = CultureInfo.GetCultureInfo("sv-SE");
CultureInfo.DefaultThreadCurrentUICulture = CultureInfo.GetCultureInfo("sv-SE");

builder.Services.AddSingleton<IAuditRepository, PreviewAuditRepository>();
builder.Services.AddSingleton<IConfigurationRepository, PreviewConfigurationRepository>();
builder.Services.AddSingleton<IAuditService, AuditService>();
builder.Services.AddSingleton<IConfigurationService, ConfigurationService>();
builder.Services.AddScoped<ViewAuditFilter>();
builder.Services.AddSingleton<UserPreferencesService>();
builder.Services.AddLocalization(options => options.ResourcesPath = "Resources");

builder.Services.AddControllersWithViews(options =>
{
    options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());
    options.Filters.AddService<ViewAuditFilter>();
});

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie(options =>
{
    options.LoginPath = "/Preview";
    options.AccessDeniedPath = "/Preview/Denied";
    options.Cookie.Name = "MassVis.Preview";
    options.Cookie.HttpOnly = true;
    options.Cookie.SameSite = SameSiteMode.Strict;
    options.ExpireTimeSpan = TimeSpan.FromHours(4);
});
builder.Services.AddAuthorization(options =>
{
    options.FallbackPolicy = new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build();
});

var app = builder.Build();

// Never expose the development role switch to a remote client.
app.Use(async (context, next) =>
{
    var address = context.Connection.RemoteIpAddress;
    if (address is null || !IPAddress.IsLoopback(address.IsIPv4MappedToIPv6 ? address.MapToIPv4() : address))
    {
        context.Response.StatusCode = StatusCodes.Status403Forbidden;
        return;
    }
    context.Response.Headers["Cache-Control"] = "no-store";
    await next();
});

app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
// Keep operational number/unit formatting Swedish for this development iteration.
// Localize the interface per authenticated actor without changing domain data.
app.Use(async (context, next) =>
{
    var preferences = context.RequestServices.GetRequiredService<UserPreferencesService>();
    CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo(preferences.Get(context.User.GetActor()?.UserId).Language);
    await next();
});
app.UseAuthorization();
app.MapControllerRoute(name: "default", pattern: "{controller=Home}/{action=Index}/{id?}");
app.Run();
