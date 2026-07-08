using DotNetEnv;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Npgsql;
using System.Text;
using Tradewyk.Client.Hubs;
using Tradewyk.Infrastructure;
using Tradewyk.Infrastructure.Repositories;

var envDir = Directory.GetCurrentDirectory();
string? envPath = null;
while (envDir != null)
{
    var testPath = Path.Combine(envDir, ".env");
    if (File.Exists(testPath)) { envPath = testPath; break; }
    envDir = Path.GetDirectoryName(envDir);
}
if (envPath != null)
{
    Console.WriteLine($"[STARTUP] Loading .env from {envPath}");
    Env.Load(envPath);
}
else
{
    Console.WriteLine("[STARTUP] .env file not found — relying on system environment variables.");
}

var builder = WebApplication.CreateBuilder(args);

var connectionString = Environment.GetEnvironmentVariable("DB_CONNECTION_STRING")
    ?? builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("DB_CONNECTION_STRING not found in environment or appsettings.json");

var jwtSecret = Environment.GetEnvironmentVariable("JWT_SECRET")
    ?? builder.Configuration["Jwt:Key"]
    ?? throw new InvalidOperationException("JWT_SECRET not found in environment or appsettings.json");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString));

builder.Services.AddScoped<UserRepository>();
builder.Services.AddScoped<UserProfileRepository>();
builder.Services.AddScoped<ProductRepository>();
builder.Services.AddScoped<ProductCategoryRepository>();
builder.Services.AddScoped<ServiceRepository>();
builder.Services.AddScoped<ServiceCategoryRepository>();
builder.Services.AddScoped<ProviderServiceRepository>();
builder.Services.AddScoped<BookingRepository>();
builder.Services.AddScoped<ProductOrderRepository>();
builder.Services.AddScoped<ReviewRepository>();
builder.Services.AddScoped<ChatMessageRepository>();
builder.Services.AddScoped<NotificationRepository>();
builder.Services.AddScoped<FavoriteRepository>();
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"] ?? "Tradewyk",
            ValidAudience = builder.Configuration["Jwt:Audience"] ?? "Tradewyk",
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecret))
        };

        options.Events = new JwtBearerEvents
        {
            OnMessageReceived = context =>
            {
                var accessToken = context.Request.Query["access_token"];
                var path = context.HttpContext.Request.Path;
                if (!string.IsNullOrEmpty(accessToken) && (path.StartsWithSegments("/chatHub") || path.StartsWithSegments("/notificationHub")))
                {
                    context.Token = accessToken;
                }
                return Task.CompletedTask;
            }
        };
    });

builder.Services.AddAuthorization();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader();
    });
});

builder.Services.AddControllers(options =>
{
    options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true;
})
.AddJsonOptions(options =>
{
    options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
    options.JsonSerializerOptions.PropertyNameCaseInsensitive = true;
    options.JsonSerializerOptions.MaxDepth = 64;
});
builder.Services.AddSignalR();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    // Attempt auto-create database (may fail on cloud/Neon pooler — that's ok)
    try
    {
        var connStr = new NpgsqlConnectionStringBuilder(connectionString);
        var dbName = connStr.Database;
        connStr.Database = "postgres";

        NpgsqlConnection.ClearAllPools();

        await using var adminConn = new NpgsqlConnection(connStr.ConnectionString);
        await adminConn.OpenAsync();
        var checkCmd = adminConn.CreateCommand();
        checkCmd.CommandText = $"SELECT 1 FROM pg_database WHERE datname = @db";
        checkCmd.Parameters.AddWithValue("@db", dbName ?? "neondb");
        var exists = await checkCmd.ExecuteScalarAsync();
        if (exists == null)
        {
            var createCmd = adminConn.CreateCommand();
            createCmd.CommandText = $"CREATE DATABASE \"{dbName}\"";
            await createCmd.ExecuteNonQueryAsync();
        }
    }
    catch
    {
        // Database already exists or auto-create not supported (Neon pooler, etc.)
    }

    await context.Database.EnsureCreatedAsync();

    // Apply schema changes for Booking entity (ProductId column, nullable ProviderServiceId)
    try
    {
        await context.Database.ExecuteSqlRawAsync(@"
            DO $$
            BEGIN
                IF NOT EXISTS (
                    SELECT 1 FROM information_schema.columns
                    WHERE table_name='Bookings' AND column_name='ProductId'
                ) THEN
                    ALTER TABLE ""Bookings"" ADD COLUMN ""ProductId"" integer NULL;
                    ALTER TABLE ""Bookings"" ADD CONSTRAINT ""FK_Bookings_Products_ProductId""
                        FOREIGN KEY (""ProductId"") REFERENCES ""Products""(""Id"") ON DELETE RESTRICT;
                END IF;
            END $$;");

        await context.Database.ExecuteSqlRawAsync(@"
            DO $$
            BEGIN
                IF EXISTS (
                    SELECT 1 FROM information_schema.columns
                    WHERE table_name='Bookings' AND column_name='ProviderServiceId'
                    AND is_nullable='NO'
                ) THEN
                    ALTER TABLE ""Bookings"" ALTER COLUMN ""ProviderServiceId"" DROP NOT NULL;
                END IF;
            END $$;");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"[SCHEMA MIGRATION] Warning: {ex.Message}");
    }

    await SeedData.InitializeAsync(context);
}

app.UseCors("AllowAll");
app.UseBlazorFrameworkFiles();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.UseMiddleware<Tradewyk.Client.Middleware.ExceptionMiddleware>();

app.MapControllers();
app.MapHub<ChatHub>("/chatHub");
app.MapHub<NotificationHub>("/notificationHub");
app.MapFallbackToFile("index.html");

app.Run();
