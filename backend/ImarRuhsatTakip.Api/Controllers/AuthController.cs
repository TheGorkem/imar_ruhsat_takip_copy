using ImarRuhsatTakip.Api.Data;
using ImarRuhsatTakip.Api.Models;
using ImarRuhsatTakip.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace ImarRuhsatTakip.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly ApplicationDbContext _db;
        private readonly IConfiguration _config;
        private readonly LogService _log;

        public AuthController(ApplicationDbContext db, IConfiguration config, LogService log)
        {
            _db = db;
            _config = config;
            _log = log;
        }

        [HttpPost("register")]
        [AllowAnonymous]
        public async Task<IActionResult> Register(string kullaniciAdi, string sifre, string rol = "Vatandas")
        {
            if (await _db.Kullanicilar.AnyAsync(u => u.KullaniciAdi == kullaniciAdi))
                return BadRequest("Kullanıcı adı zaten mevcut");

            var user = new Kullanici
            {
                KullaniciAdi = kullaniciAdi,
                Sifre = sifre, // ⚠️ Demo amaçlı düz metin — istersen sonra hash ekleriz
                Rol = rol
            };

            _db.Kullanicilar.Add(user);
            await _db.SaveChangesAsync();

            _log.Kaydet("Kullanıcı Kaydı", $"Kullanıcı={kullaniciAdi}, Rol={rol}");

            return Ok(new { message = "Kullanıcı oluşturuldu" });
        }

        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login(string kullaniciAdi, string sifre)
        {
            var user = await _db.Kullanicilar
                .FirstOrDefaultAsync(u => u.KullaniciAdi == kullaniciAdi && u.Sifre == sifre);

            if (user == null)
                return Unauthorized("Geçersiz kullanıcı adı veya şifre");

            var claims = new[]
            {
                new Claim(ClaimTypes.Name, user.KullaniciAdi),
                new Claim(ClaimTypes.Role, user.Rol)
            };

            var jwtKey = _config["Jwt:Key"] ?? throw new ArgumentNullException("Jwt:Key ayarı bulunamadı!");
            var jwtIssuer = _config["Jwt:Issuer"] ?? "DefaultIssuer";
            var jwtAudience = _config["Jwt:Audience"] ?? "DefaultAudience";
            var jwtExpire = _config["Jwt:ExpireMinutes"] ?? "60";

            if (!int.TryParse(jwtExpire, out var expireMinutes))
            {
               expireMinutes = 60; // varsayılan 60 dakika
            }

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
               issuer: jwtIssuer,
               audience: jwtAudience,
               claims: claims,
               expires: DateTime.Now.AddMinutes(expireMinutes),
                signingCredentials: creds
        );

            var tokenStr = new JwtSecurityTokenHandler().WriteToken(token);

            _log.Kaydet("Kullanıcı Girişi", $"Kullanıcı={user.KullaniciAdi}");

            return Ok(new { token = tokenStr });
        }
    }
}