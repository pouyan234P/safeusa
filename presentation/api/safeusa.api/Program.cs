using safeusa.api.BackgroundJobs;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Authorization;
using Microsoft.IdentityModel.Tokens;
using safeusa.api.Middleware;
using safeusa.application;
using safeusa.Persistence;
using safeusa.Persistence.Auth;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.RateLimiting;
using System.Text;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);
builder.Services.configurePersistenceServices(builder.Configuration);
builder.Services.ConfigureApplicationService();

// Nightly recall sync (settings in appsettings.json → "RecallSync")
builder.Services.Configure<recallSyncOptions>(builder.Configuration.GetSection(recallSyncOptions.Section));
builder.Services.AddHostedService<recallSyncJob>();

// Recall alert and reminder emails (settings → "Notifications", SMTP server → "Email")
builder.Services.Configure<notificationOptions>(builder.Configuration.GetSection(notificationOptions.Section));
builder.Services.AddHostedService<notificationJob>();

// The JWT signing key comes from User Secrets (development) or an environment variable (server).
var jwtKey = builder.Configuration["appSetting:Token"];
if (string.IsNullOrWhiteSpace(jwtKey) || jwtKey.Length < 32)
    throw new InvalidOperationException(
        "appSetting:Token is missing or shorter than 32 characters. Set it in User Secrets: " +
        "dotnet user-secrets set \"appSetting:Token\" \"<a long random key>\" --project presentation/api/safeusa.api");

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(opt =>
    {
        opt.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(jwtKey)),
            ValidateIssuer = false,
            ValidateAudience = false
        };
    });

// 3. Configure Authorization Policies
builder.Services.AddAuthorization(opt =>
{
    opt.AddPolicy("RequireAdminRole", policy => policy.RequireRole("Admin"));
    opt.AddPolicy("RequireCutomerRole", policy => policy.RequireRole("Customer"));
});

// 4. Configure Controllers & Filters
builder.Services.AddControllers(opt =>
{
    // Global Authorization Filter
    var policy = new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build();
    opt.Filters.Add(new AuthorizeFilter(policy));
})
.AddNewtonsoftJson(opt =>
{
    opt.SerializerSettings.ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore;
});
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    // Adds the "Authorize" button: paste the token from api/auth/login (without the word "Bearer").
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        Description = "Paste the token from POST api/auth/login"
    });
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme { Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" } },
            Array.Empty<string>()
        }
    });
});

// Login / register: at most N tries per minute from one IP address (stops password guessing).
var authPerMinute = builder.Configuration.GetValue("RateLimit:AuthPerMinute", 10);
builder.Services.AddRateLimiter(opt =>
{
    opt.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    opt.AddPolicy("auth", http => RateLimitPartition.GetFixedWindowLimiter(
        http.Connection.RemoteIpAddress?.ToString() ?? "unknown",
        _ => new FixedWindowRateLimiterOptions { PermitLimit = authPerMinute, Window = TimeSpan.FromMinutes(1) }));
});

var app = builder.Build();

// Create the "Admin" and "Customer" roles, and the first admin from SeedAdmin (User Secrets).
await app.Services.SeedIdentityAsync(app.Configuration);

// Must be first: turns validation / business / not-found errors into 400 / 404 answers.
app.UseMiddleware<exceptionMiddleware>();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseRateLimiter();
app.UseAuthentication();   // reads the JWT token; without it every request is 401
app.UseAuthorization();

app.MapControllers();

app.Run();
