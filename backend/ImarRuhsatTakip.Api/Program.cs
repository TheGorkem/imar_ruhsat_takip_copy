using ImarRuhsatTakip.Api.Data;
using ImarRuhsatTakip.Api.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// 1. Servis kayıtları


builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<LogService>();
builder.Services.AddHttpContextAccessor();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

// Swagger + JWT - DÜZELTİLDİ
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "🏛️ Kumluca Belediyesi Ruhsat Takip Sistemi API",
        Version = "v1.0",
        Description = "Kumluca Belediyesi'nin ruhsat işlemlerinin yönetimi için geliştirilmiş RESTful API"
    });

    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Token giriniz: Bearer {token}",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            new string[] {}
        }
    });
});

// JWT kimlik doğrulama
var jwtKey = builder.Configuration["Jwt:Key"] ?? "DefaultSecretKey12345";
var jwtIssuer = builder.Configuration["Jwt:Issuer"] ?? "ImarRuhsatTakip";
var jwtAudience = builder.Configuration["Jwt:Audience"] ?? "ImarRuhsatTakipUsers";

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtIssuer,
            ValidAudience = jwtAudience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
        };
    });

// 2. Uygulama oluşturma

var app = builder.Build();

//  3. Middleware sırası
//  Swagger her zaman aktif (development ve production)

app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Kumluca Belediyesi Ruhsat Takip API v1");
    c.DocumentTitle = "Kumluca Belediyesi Ruhsat Takip Sistemi";
    c.RoutePrefix = "swagger"; // http://localhost:5000/swagger için
    c.EnableDeepLinking();
    c.DisplayRequestDuration();
});

//  Statik dosya servisi
app.UseStaticFiles();

//  CORS ekleyelim (gerekli olabilir)
app.UseCors(policy => policy
    .AllowAnyOrigin()
    .AllowAnyMethod()
    .AllowAnyHeader());

//  Authentication & Authorization
app.UseAuthentication();
app.UseAuthorization();

// Controllers
app.MapControllers();

// URL'ler
app.Urls.Add("http://localhost:5000");
app.Urls.Add("https://localhost:5001");

Console.WriteLine("🔄 Uygulama başlatılıyor...");
Console.WriteLine("📚 Swagger UI: http://localhost:5000/swagger");
Console.WriteLine("🔗 API JSON: http://localhost:5000/swagger/v1/swagger.json");

app.Run();