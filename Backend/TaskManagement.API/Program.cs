using System.Security.Claims;
using System.Text;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using Serilog;
using TaskManagement.API.Middleware;
using TaskManagement.API.Security;
using TaskManagement.Core.Interfaces;
using TaskManagement.Core.Services;
using TaskManagement.Infrastructure;
using TaskManagement.Infrastructure.Data;

// Serilog ka "bootstrap" logger: app start hone se pehle ke errors bhi log hon
Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateBootstrapLogger();

try
{
    Log.Information("Starting Task Management API");

    var builder = WebApplication.CreateBuilder(args);

    // ---------- 1. Logging (Serilog) ----------
    // Settings appsettings.json ke "Serilog" section se: console + roz ki alag log file (Logs/ folder)
    builder.Services.AddSerilog((services, loggerConfiguration) => loggerConfiguration
        .ReadFrom.Configuration(builder.Configuration)
        .ReadFrom.Services(services)
        .Enrich.FromLogContext());

    // ---------- 2. Database + repositories ----------
    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
        ?? throw new InvalidOperationException("Connection string 'DefaultConnection' is missing in appsettings.json.");
    builder.Services.AddInfrastructure(connectionString);

    // ---------- 3. Business logic services ----------
    builder.Services.AddScoped<ITaskService, TaskService>();
    builder.Services.AddScoped<IAuthService, AuthService>();
    builder.Services.AddScoped<IUserService, UserService>();
    builder.Services.AddSingleton<ITokenService, JwtTokenService>();

    // ---------- 4. JWT Authentication + role-based Authorization ----------
    var jwtSection = builder.Configuration.GetSection(JwtSettings.SectionName);
    builder.Services.Configure<JwtSettings>(jwtSection);
    var jwtSettings = jwtSection.Get<JwtSettings>()
        ?? throw new InvalidOperationException("'Jwt' section is missing in appsettings.json.");
    // Signing key kabhi source control mein nahi hoti:
    //   Development -> dotnet user-secrets set "Jwt:Key" "<random value>" --project TaskManagement.API
    //   Production  -> environment variable Jwt__Key (ya koi secret store)
    if (string.IsNullOrWhiteSpace(jwtSettings.Key))
    {
        throw new InvalidOperationException(
            "Jwt:Key is not configured. Development: run 'dotnet user-secrets set \"Jwt:Key\" \"<random value of 32+ characters>\" --project TaskManagement.API'. Production: set the Jwt__Key environment variable.");
    }
    if (jwtSettings.Key.StartsWith("DEV-ONLY-", StringComparison.OrdinalIgnoreCase))
    {
        throw new InvalidOperationException("Jwt:Key still uses the old public default value. Configure a new secret key.");
    }
    if (Encoding.UTF8.GetByteCount(jwtSettings.Key) < 32)
    {
        throw new InvalidOperationException("Jwt:Key must be at least 32 bytes (256 bits) long.");
    }

    builder.Services
        .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
        .AddJwtBearer(options =>
        {
            options.MapInboundClaims = false; // claims ke naam waise hi rahen jaise token mein likhe
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidIssuer = jwtSettings.Issuer,
                ValidateAudience = true,
                ValidAudience = jwtSettings.Audience,
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.Key)),
                ValidateLifetime = true,
                ClockSkew = TimeSpan.FromMinutes(1),
                NameClaimType = ClaimTypes.Name,
                RoleClaimType = ClaimTypes.Role // [Authorize(Roles = "Admin")] isi claim ko dekhta hai
            };
        });
    builder.Services.AddAuthorization();

    // ---------- 5. Global exception handling ----------
    builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
    builder.Services.AddProblemDetails();

    // ---------- 6. CORS: React app (Month 2) ko API call karne ki ijazat ----------
    var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];
    builder.Services.AddCors(options =>
    {
        options.AddPolicy("Frontend", policy => policy
            .WithOrigins(allowedOrigins)
            .AllowAnyHeader()
            .AllowAnyMethod());
    });

    // ---------- 7. Controllers + JSON ----------
    builder.Services.AddControllers()
        .AddJsonOptions(options =>
        {
            // Enums JSON mein text: "Pending" (0 ke bajaye)
            options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
        });
    builder.Services.ConfigureHttpJsonOptions(options =>
    {
        options.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

    // ---------- 8. OpenAPI + Swagger "Authorize" button ----------
    builder.Services.AddOpenApi(options =>
    {
        options.AddDocumentTransformer((document, context, cancellationToken) =>
        {
            // Swagger mein "Authorize" button: login ke baad token yahan paste karte hain
            document.Components ??= new OpenApiComponents();
            document.Components.SecuritySchemes ??= new Dictionary<string, IOpenApiSecurityScheme>();
            document.Components.SecuritySchemes["Bearer"] = new OpenApiSecurityScheme
            {
                Type = SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT",
                Description = "Paste only the JWT token (without the word Bearer)."
            };

            document.Security ??= new List<OpenApiSecurityRequirement>();
            document.Security.Add(new OpenApiSecurityRequirement
            {
                [new OpenApiSecuritySchemeReference("Bearer", document)] = new List<string>()
            });

            return Task.CompletedTask;
        });
    });

    var app = builder.Build();

    // Demo accounts + sample tasks SIRF Development mein. Passwords user-secrets (DemoData:*) se aate hain,
    // code mein nahi. Production wale database par kabhi Development run na chalayein.
    if (app.Environment.IsDevelopment())
    {
        using var scope = app.Services.CreateScope();
        var seedLogger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
        try
        {
            var demoOptions = app.Configuration.GetSection(DemoAccountOptions.SectionName).Get<DemoAccountOptions>()
                ?? new DemoAccountOptions();
            await DevelopmentDataSeeder.SeedAsync(
                scope.ServiceProvider.GetRequiredService<AppDbContext>(),
                scope.ServiceProvider.GetRequiredService<IPasswordHasher>(),
                demoOptions,
                seedLogger);
        }
        catch (Exception ex)
        {
            // Database abhi bana nahi (migration nahi chali) to app phir bhi start ho
            seedLogger.LogWarning(ex, "Development seeding skipped. Run 'dotnet ef database update' first.");
        }
    }

    // ---------- Middleware pipeline (har request in steps se guzarti hai, isi tarteeb mein) ----------
    app.UseExceptionHandler();        // sab se pehle: neeche kahin bhi error aaye to yahan pakda jaye
    app.UseSerilogRequestLogging();   // har request ki ek line: "HTTP GET /api/tasks responded 200 in 12 ms"

    if (app.Environment.IsDevelopment())
    {
        app.MapOpenApi(); // /openapi/v1.json
        app.UseSwaggerUI(options =>
        {
            options.SwaggerEndpoint("/openapi/v1.json", "Task Management API v1");
            options.DocumentTitle = "Task Management API";
            options.EnablePersistAuthorization(); // page refresh par token yaad rahe
        });
    }

    app.UseHttpsRedirection();
    app.UseCors("Frontend");
    app.UseAuthentication();          // "Tum kaun ho?" (token check)
    app.UseAuthorization();           // "Kya tumhe ijazat hai?" (role check)
    app.MapControllers();

    app.Run();
}
catch (Exception ex) when (ex is not HostAbortedException)
{
    // HostAbortedException 'dotnet ef' tools ke waqt normal hai, use ignore karte hain
    Log.Fatal(ex, "Task Management API terminated unexpectedly");
}
finally
{
    Log.CloseAndFlush();
}
