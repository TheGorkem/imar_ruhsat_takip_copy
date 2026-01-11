using System;

namespace ImarRuhsatTakip.Api.Models
{
    public class LogKaydi
    {
        public int LogKaydiId { get; set; }
        public DateTime Tarih { get; set; } = DateTime.UtcNow;        public string? KullaniciAdi { get; set; }
        public string Islem { get; set; } = string.Empty;
        public string? Detay { get; set; }
        public string? IpAdres { get; set; }
    }
}