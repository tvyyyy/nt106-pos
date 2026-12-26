using BobaShop.Infrastructure.AI;
using BobaShop.Persistence;
using BobaShop.Persistence.Context;
using BobaShop.Persistence.Seed;
using BobaShop.Persistence.Seeding;
using BobaShop.Infrastructure;
using BobaShop.Application.Auth;
using BobaShop.Application.Recommendations;
using BobaShop.WebAPI.Endpoints;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using FirebaseAdmin;
using Google.Apis.Auth.OAuth2;
using Google.Cloud.Firestore;
using Microsoft.EntityFrameworkCore;

// Tham số riêng của dữ liệu demo hệ khuyến nghị: dotnet run -- --seed hoặc --clear-seed (chỉ ở Development).
// Tách ra trước khi đưa args cho builder để cấu hình command line không hiểu nhầm.
const string SeedArgument = "--seed";
const string ClearSeedArgument = "--clear-seed";
const string SyncCatalogArgument = "--sync-catalog";
const string DryRunArgument = "--dry-run";
var runSeed = args.Contains(SeedArgument);
var runClearSeed = args.Contains(ClearSeedArgument);
var runSyncCatalog = args.Contains(SyncCatalogArgument);
var isDryRun = args.Contains(DryRunArgument);
if ((isDryRun && !runSyncCatalog) || (runSyncCatalog && (runSeed || runClearSeed)))
    throw new ArgumentException("Dùng --sync-catalog [--dry-run] riêng với các lệnh seed.");
var builder = WebApplication.CreateBuilder(args
    .Where(a => a is not SeedArgument and not ClearSeedArgument and not SyncCatalogArgument and not DryRunArgument)
    .ToArray());
builder.Logging.ClearProviders();
builder.Logging.AddSimpleConsole();

// 1. PostgreSQL (nguồn dữ liệu chính). Mật khẩu nằm trong User Secrets
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Thiếu ConnectionStrings:DefaultConnection.");
var recommendationOptions = builder.Configuration.GetSection(RecommendationOptions.SectionName).Get<RecommendationOptions>()
    ?? new RecommendationOptions();
recommendationOptions.Validate();
builder.Services.AddSingleton(recommendationOptions);
builder.Services.AddPersistence(connectionString);
builder.Services.AddInfrastructure(builder.Configuration);
var jwtSection = builder.Configuration.GetSection("Jwt");
var jwtSettings = new AuthOptions
{
    Issuer = jwtSection["Issuer"] ?? "BobaShop",
    Audience = jwtSection["Audience"] ?? "BobaShop.Clients",
    Key = jwtSection["Secret"] ?? jwtSection["Key"] ?? string.Empty,
    ExpiryMinutes = int.TryParse(jwtSection["ExpiryMinutes"], out var expiryMinutes) ? expiryMinutes : 60
};
if (string.IsNullOrWhiteSpace(jwtSettings.Key) || Encoding.UTF8.GetByteCount(jwtSettings.Key) < 32)
    throw new InvalidOperationException("Jwt:Key cần được thiết lập qua User Secrets (ít nhất 32 byte).");
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true, ValidIssuer = jwtSettings.Issuer,
        ValidateAudience = true, ValidAudience = jwtSettings.Audience,
        ValidateIssuerSigningKey = true, IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.Key)),
        ValidateLifetime = true, ClockSkew = TimeSpan.FromSeconds(30), RoleClaimType = "role"
    };
    options.MapInboundClaims = false;
    options.Events = new JwtBearerEvents
    {
        OnMessageReceived = context =>
        {
            var path = context.Request.Path;
            if ((path.StartsWithSegments(BobaShop.Application.Common.Constants.ApiRoutes.Hubs.Orders)
                || path.StartsWithSegments(BobaShop.Application.Common.Constants.ApiRoutes.Hubs.Notifications))
                && context.Request.Query.TryGetValue("access_token", out var token))
                context.Token = token;
            return Task.CompletedTask;
        }
    };
});
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminOnly", policy => policy.RequireRole("Admin"));
    options.AddPolicy("Customer", policy => policy.RequireRole("Customer"));
    options.AddPolicy("Admin", policy => policy.RequireRole("Admin"));
});

// 2. Firebase (vai trò phụ): bỏ qua nếu thiếu serviceAccountKey.json
var firebaseKeyPath = Path.Combine(builder.Environment.ContentRootPath, "serviceAccountKey.json");
var firebaseEnabled = File.Exists(firebaseKeyPath);
if (firebaseEnabled)
{
#pragma warning disable CS0618
    var credential = GoogleCredential.FromFile(firebaseKeyPath);
#pragma warning restore CS0618

    if (FirebaseApp.DefaultInstance == null)
    {
        FirebaseApp.Create(new AppOptions { Credential = credential });
    }

    builder.Services.AddSingleton(new FirestoreDbBuilder
    {
        ProjectId = "bobashopfirebase",
        Credential = credential
    }.Build());
}

// 3. Controllers & Swagger
builder.Services.AddScoped<IAuthService, BobaShop.Application.Services.AuthService>();
builder.Services.AddControllers().AddJsonOptions(options => BobaShop.Application.Common.ApiJson.Configure(options.JsonSerializerOptions));
builder.Services.AddScoped<BobaShop.Application.Interfaces.IMenuService, BobaShop.Application.Services.MenuService>();
builder.Services.AddSingleton(builder.Configuration.GetRequiredSection("Pricing:SizeSurcharge").Get<BobaShop.Application.Services.SizePricingOptions>()!);
builder.Services.AddSingleton<BobaShop.Application.Services.OrderPriceCalculator>();
builder.Services.AddSingleton(new BobaShop.Application.Services.DemoCheckout(builder.Environment.IsDevelopment()));
builder.Services.AddScoped<BobaShop.Application.Interfaces.IOrderService, BobaShop.Application.Services.OrderService>();
builder.Services.AddSingleton<BobaShop.Application.Interfaces.IOrderNotifier, BobaShop.WebAPI.Services.SignalROrderNotifier>();
builder.Services.AddSignalR().AddJsonProtocol(options => BobaShop.Application.Common.ApiJson.Configure(options.PayloadSerializerOptions));
builder.Services.AddProblemDetails();
builder.Services.AddOpenApi();
builder.Services.AddCors(options => options.AddDefaultPolicy(policy =>
    policy.SetIsOriginAllowed(origin => Uri.TryCreate(origin, UriKind.Absolute, out var uri) && uri.IsLoopback)
        .AllowAnyHeader().AllowAnyMethod()));
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddChatProvider(builder.Configuration);
builder.Services.AddScoped<BobaShop.Application.Manager.ManagerService>();
builder.Services.AddChatLimit();
builder.Services.AddRateLimiter(options =>
    options.AddPolicy("auth", context =>
        System.Threading.RateLimiting.RateLimitPartition.GetFixedWindowLimiter(
            (context.Connection.RemoteIpAddress, context.GetEndpoint()?.DisplayName),
            _ => new System.Threading.RateLimiting.FixedWindowRateLimiterOptions
            {
                PermitLimit = 10,
                Window = TimeSpan.FromMinutes(1)
            })));
var app = builder.Build();

if (!firebaseEnabled)
    Console.WriteLine("Không tìm thấy serviceAccountKey.json: bỏ qua Firebase, api/firebase/* trả 503.");

// 4. Development: tự Migrate + seed
if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    if (runSyncCatalog)
    {
        var syncResult = await DataSeeder.SyncCatalogAsync(db, dryRun: isDryRun);
        app.Logger.LogInformation("Đồng bộ catalog: {Result}", syncResult);
        return;
    }
    await db.Database.MigrateAsync();
    await DbSeeder.SeedAsync(db, app.Configuration, scope.ServiceProvider.GetRequiredService<IPasswordHasher>());
    if (runClearSeed)
        app.Logger.LogInformation("Đã xóa dữ liệu seed. {Summary}", await DataSeeder.ClearSeedAsync(db));
    if (runSeed)
    {
        // Mật khẩu chung của tài khoản seed đặt trong User Secrets, giống AdminSeed: không commit vào repo.
        var seedPassword = app.Configuration["SeedData:Password"];
        if (string.IsNullOrWhiteSpace(seedPassword))
            throw new InvalidOperationException("--seed cần SeedData:Password trong User Secrets.");
        app.Logger.LogInformation("Dữ liệu seed: {Summary}",
            await DataSeeder.SeedAsync(db, scope.ServiceProvider.GetRequiredService<IPasswordHasher>(), seedPassword));
    }
}
else if (runSeed || runClearSeed || runSyncCatalog)
{
    app.Logger.LogWarning("Bỏ qua --seed/--clear-seed/--sync-catalog: chỉ chạy được ở môi trường Development.");
    if (runSyncCatalog) return;
}

// 5. Middleware pipeline
app.UseMiddleware<BobaShop.WebAPI.Middleware.ExceptionHandlingMiddleware>();
app.UseStatusCodePages();
if (app.Environment.IsDevelopment()) app.MapOpenApi();
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "BobaShop API v1");
    c.RoutePrefix = "swagger";
});

app.UseHttpsRedirection();

app.UseDefaultFiles();
app.UseStaticFiles();

if (app.Environment.IsDevelopment()) app.UseCors();
app.UseAuthentication();
app.UseAuthorization();
app.UseRateLimiter();
app.MapControllers();
app.MapRecommendationEndpoints();
app.MapChat();
app.MapHub<BobaShop.WebAPI.Hubs.OrderHub>(BobaShop.Application.Common.Constants.ApiRoutes.Hubs.Orders);
app.MapHub<BobaShop.WebAPI.Hubs.NotificationHub>(BobaShop.Application.Common.Constants.ApiRoutes.Hubs.Notifications);

app.Run();
