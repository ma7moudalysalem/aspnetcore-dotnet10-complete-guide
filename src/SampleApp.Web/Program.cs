using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using DotNet10.SampleApp.Web.Data;
using DotNet10.SampleApp.Web.Middleware;
using DotNet10.SampleApp.Web.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddMemoryCache();
builder.Services.AddHealthChecks();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var useRedis = builder.Configuration.GetValue("Cache:UseRedis", false);
if (useRedis)
{
    var redisConnection = builder.Configuration.GetConnectionString("Redis") ?? "localhost:6379";
    builder.Services.AddStackExchangeRedisCache(options => options.Configuration = redisConnection);
}
else
{
    builder.Services.AddDistributedMemoryCache();
}

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/account/login";
        options.AccessDeniedPath = "/account/access-denied";
    });

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("CanManageJobs", policy => policy.RequireRole("Admin"));
});

var useSqlite = builder.Configuration.GetValue("Data:UseSqlite", true);
if (useSqlite)
{
    var connectionString = builder.Configuration.GetConnectionString("CatalogDb")
        ?? "Data Source=mvcbook-sample.db";
    builder.Services.AddDbContext<CatalogDbContext>(options => options.UseSqlite(connectionString));
    builder.Services.AddScoped<ICatalogRepository, EfCatalogRepository>();
}
else
{
    builder.Services.AddSingleton<ICatalogRepository, InMemoryCatalogRepository>();
}

builder.Services.AddSingleton<IDemoUserStore, DemoUserStore>();
builder.Services.AddSingleton<IBackgroundTaskQueue, BackgroundTaskQueue>();
builder.Services.AddSingleton<JobHistoryStore>();
builder.Services.AddSingleton<DiagnosticsStore>();
builder.Services.AddHostedService<QueuedReportWorker>();
builder.Services.AddScoped<CatalogService>();
builder.Services.AddScoped<DashboardCacheService>();

var app = builder.Build();

if (useSqlite)
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<CatalogDbContext>();
    db.Database.EnsureCreated();
    CatalogSeedData.Initialize(db);
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "MvcBook Sample API v1");
        options.RoutePrefix = "swagger";
    });
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthentication();
app.UseMiddleware<RequestDiagnosticsMiddleware>();
app.UseMiddleware<RequestTimingMiddleware>();
app.UseAuthorization();

app.MapStaticAssets();
app.MapHealthChecks("/health");
app.MapGet("/api/meta", () => Results.Ok(new
{
    Application = "DotNet10.SampleApp",
    Features = new[]
    {
        "MVC", "API", "DI", "Validation", "Middleware", "EF Core", "Swagger",
        "CookieAuth", "DistributedCache", "BackgroundJobs", "Tests"
    }
}));
app.MapGet("/metrics", (JobHistoryStore jobs, DiagnosticsStore diagnostics) => Results.Ok(new
{
    processedJobs = jobs.TotalProcessed,
    queuedJobs = jobs.RecentJobs.Count,
    recentDiagnostics = diagnostics.RecentEvents.Count,
    generatedAt = DateTimeOffset.UtcNow
}));
app.MapGet("/api/diagnostics", (DiagnosticsStore diagnostics) => Results.Ok(diagnostics.RecentEvents));

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();

public partial class Program;
