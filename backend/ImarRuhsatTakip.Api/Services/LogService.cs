using ImarRuhsatTakip.Api.Data;
using ImarRuhsatTakip.Api.Models;
using Microsoft.AspNetCore.Http;

namespace ImarRuhsatTakip.Api.Services
{
    public class LogService
    {
        private readonly ApplicationDbContext _db;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public LogService(ApplicationDbContext db, IHttpContextAccessor httpContextAccessor)
        {
            _db = db;
            _httpContextAccessor = httpContextAccessor;
        }

        public void Kaydet(string islem, string? detay = null)
        {
            var httpContext = _httpContextAccessor.HttpContext;
            var user = httpContext?.User?.Identity?.Name;
            var ip = httpContext?.Connection?.RemoteIpAddress?.ToString();

            var log = new LogKaydi
            {
                KullaniciAdi = user,
                IpAdres = ip,
                Islem = islem,
                Detay = detay
            };

            _db.Loglar.Add(log);
            _db.SaveChanges();
        }
    }
}