using FirebaseAdmin;
using G_P2026.API.Extensions;
using G_P2026.API.Hubs;
using G_P2026.Core;
using G_P2026.Infastructure;
using G_P2026.Infastructure.Context;
using G_P2026.Services;
using G_P2026.Services.Interfaces;
using G_P2026.Services.Implementations;
using Google.Apis.Auth.OAuth2;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

// Add CORS policy — AllowCredentials required for SignalR WebSockets
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", builder =>
    {
        builder.WithOrigins(
                   "http://localhost:3000",
                   "http://localhost:5173",
                   "http://127.0.0.1:5500",
                   "http://localhost:5500",
                   "http://localhost:5000",
                   "https://mentorly.runasp.net",
                   "http://mentorly01.runasp.net",
                   "https://mentorly01.runasp.net"
               )
               .AllowAnyMethod()
               .AllowAnyHeader()
               .AllowCredentials();
    });
});

// Add Swagger documentation
builder.Services.AddEndpointsApiExplorer();


#region SQL Configuration
builder.Services.AddDbContext<APP_Identity>(options =>
   options.UseSqlServer(
       builder.Configuration.GetConnectionString("IdentityConnection"),
       sqlOptions => sqlOptions.EnableRetryOnFailure(
           maxRetryCount: 5,
           maxRetryDelay: TimeSpan.FromSeconds(10),
           errorNumbersToAdd: null)
   ));

#endregion

#region Dependencies Injection
builder.Services.AddInfastructureDependencies(builder.Configuration).AddServiceDependencies(builder.Configuration).AddCore_DI()
	.AddServiceRegisteration(builder.Configuration);

// SignalR
builder.Services.AddSignalR();

// Online user tracker (singleton — shared across all requests)
builder.Services.AddSingleton<IOnlineUserTracker, OnlineUserTracker>();

// SignalR notifiers (registered in API to access IHubContext without circular reference)
builder.Services.AddScoped<ISignalRChatNotifier, ChatHubNotifier>();
builder.Services.AddScoped<ISignalRNotificationNotifier, NotificationHubNotifier>();
#endregion

// Firebase initialization — once at startup, before any request
var firebaseServiceAccountPath = builder.Configuration["Firebase:ServiceAccountPath"];
if (!string.IsNullOrEmpty(firebaseServiceAccountPath) && File.Exists(firebaseServiceAccountPath))
{
    FirebaseApp.Create(new AppOptions
    {
        Credential = GoogleCredential.FromFile(firebaseServiceAccountPath)
    });
}

var app = builder.Build();

// Trust the X-Forwarded-Proto header from the reverse proxy (runasp.net / Azure).
// This ensures Request.Scheme returns "https" so email links are generated with https://.
app.UseForwardedHeaders(new ForwardedHeadersOptions
{
    ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto
});

// Auto-apply pending EF Core migrations on startup
try
{
    using (var scope = app.Services.CreateScope())
    {
        var db = scope.ServiceProvider.GetRequiredService<APP_Identity>();
        Console.WriteLine("--> Applying pending migrations...");
        db.Database.Migrate();
        Console.WriteLine("--> Migrations applied successfully.");
    }
}
catch (Exception ex)
{
    Console.WriteLine($"--> Error applying migrations: {ex.Message}");
}

// Seed Roles
try
{
    using (var scope = app.Services.CreateScope())
    {
        var services = scope.ServiceProvider;
        Console.WriteLine("--> Seeding Roles...");
        await G_P2026.Infastructure.SeedData.RoleSeeder.SeedRolesAsync(services);
        Console.WriteLine("--> Seeding Completed Successfully.");
    }
}
catch (Exception ex)
{
    Console.WriteLine($"--> Error during seeding: {ex.Message}");
}

// ── Global Exception Handler (DEBUG) — returns full exception details as JSON ─
app.Use(async (context, next) =>
{
    try
    {
        await next();
    }
    catch (Exception ex)
    {
        context.Response.StatusCode = 500;
        context.Response.ContentType = "application/json";
        var error = new
        {
            Status = 500,
            ExceptionType = ex.GetType().FullName,
            Message = ex.Message,
            InnerException = ex.InnerException?.Message,
            InnerInnerException = ex.InnerException?.InnerException?.Message,
            StackTrace = ex.StackTrace
        };
        await context.Response.WriteAsJsonAsync(error);
    }
});

// Configure the HTTP request pipeline.
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Graduate_Project_2026 v1");
    c.RoutePrefix = string.Empty;  // Swagger UI accessible at root: https://mentorly.runasp.net/
});

app.UseHttpsRedirection();

// Enable static files — with explicit support for .well-known/assetlinks.json (Android App Links)
var contentTypeProvider = new Microsoft.AspNetCore.StaticFiles.FileExtensionContentTypeProvider();
contentTypeProvider.Mappings[".json"] = "application/json";

app.UseStaticFiles(new StaticFileOptions
{
    ContentTypeProvider = contentTypeProvider,
    ServeUnknownFileTypes = true, // Required: allows serving files inside dot-directories like .well-known
    DefaultContentType = "application/json"
});

// Serve AuthTestUI files
app.UseDefaultFiles();
var authTestUiPath = Path.Combine(builder.Environment.ContentRootPath, "..", "AuthTestUI");
if (Directory.Exists(authTestUiPath))
{
    app.UseStaticFiles(new StaticFileOptions
    {
        FileProvider = new Microsoft.Extensions.FileProviders.PhysicalFileProvider(authTestUiPath),
        RequestPath = "" // Accessible directly at root
    });
}
app.UseRouting();
// Enable CORS
app.UseCors("AllowAll");

app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

// SignalR Hubs
app.MapHub<ChatHub>("/hubs/chat");
app.MapHub<NotificationHub>("/hubs/notifications");

app.Run();
