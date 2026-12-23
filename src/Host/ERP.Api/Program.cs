using ERP.Api.OpenApi;
using Identity.Api;
using Identity.Api.Authorization;
using Identity.Infrastructure.Startup;
using MasterData.Api;
using Microsoft.AspNetCore.HttpOverrides;
using Scalar.AspNetCore;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// ---------- Services ----------

// The controllers of every module. Each module adds its own with AddXApi().
builder.Services
    .AddControllers()
    .AddIdentityApi()
    .AddMasterDataApi();

// Everything in the Master Data module. It must come BEFORE Identity: exception handlers run in this
// order, and Identity's handles every exception.
builder.Services.AddMasterDataModule(builder.Configuration);

// Everything in the Identity module: Application, Infrastructure, authentication,
// authorization, error handling, rate limiting
builder.Services.AddIdentityModule(builder.Configuration);

// NEW: the API description that Scalar draws. Enums show as names ("Active") and not numbers.
builder.Services.ConfigureHttpJsonOptions(options =>
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));

builder.Services.AddOpenApi(options =>
    options.AddDocumentTransformer<BearerSecuritySchemeTransformer>());

// CORS: only the origins in the allow-list. AllowCredentials is needed for the refresh cookie.
var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];

builder.Services.AddCors(options => options.AddDefaultPolicy(policy => policy
    .WithOrigins(allowedOrigins)
    .AllowAnyHeader()
    .AllowAnyMethod()
    .AllowCredentials()
    // so browser code can read them: Retry-After on a 429, Content-Disposition for the name of a downloaded file
    .WithExposedHeaders("Retry-After", "Content-Disposition")));

// Behind a reverse proxy, the caller's real IP address is in a header.
// By default only a proxy on the same machine is trusted. In production, add your proxy's address here.
builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
});

var app = builder.Build();

// ---------- Startup work ----------
// Permission catalog, system roles, the first admin (only when there are no users), and the
// in-memory revocation list. Safe to run on every start. Needs the migrations to be applied.
await using (var scope = app.Services.CreateAsyncScope())
{
    await scope.ServiceProvider
        .GetRequiredService<IdentityInitializer>()
        .RunAsync(CancellationToken.None);
}

// ---------- Pipeline. The ORDER matters. ----------
app.UseExceptionHandler();                                // first, so it catches errors from everything below
app.UseForwardedHeaders();                                // before anything reads the caller's IP address

if (!app.Environment.IsDevelopment())
    app.UseHsts();

app.UseHttpsRedirection();
app.UseCors();                                            // before the rate limiter, so a 429 still carries the CORS headers
app.UseRateLimiter();                                     // limits by IP address, so it doesn't need the user

app.UseAuthentication();                                  // 1. read and check the token
app.UseMiddleware<CurrentActorMiddleware>();              // 2. load the caller's permissions
app.UseMiddleware<PasswordChangeRequiredMiddleware>();    // 3. block everything except change-password, logout, GET /me
app.UseAuthorization();                                   // 4. run the [HasPermission] checks

app.MapControllers();

// NEW: the API reference, in Development only.
// AllowAnonymous is needed: our fallback policy would otherwise ask for a token to open the page itself.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi().AllowAnonymous();                    // the description, at /openapi/v1.json

    app.MapScalarApiReference(options =>
    {
        options.Title = "ERP API";
    }).AllowAnonymous();                                  // the page, at /scalar/v1
}

app.Run();

// Lets the integration tests start the application later
public partial class Program;