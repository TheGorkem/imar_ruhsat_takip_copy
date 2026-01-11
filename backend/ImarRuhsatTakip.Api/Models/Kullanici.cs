using System.ComponentModel.DataAnnotations;

namespace ImarRuhsatTakip.Api.Models
{
    public class Kullanici
    {
        public int KullaniciId { get; set; }
        public string KullaniciAdi { get; set; } = string.Empty;
        public string? Sifre { get; set; }
        public string Rol { get; set; } = "Personel";
        public string Ad { get; set; } = "";
        public string Soyad { get; set; } = "";

        public void SetPassword(string password)
        {
            Sifre = BCrypt.Net.BCrypt.HashPassword(password);
        }

        public bool CheckPassword(string password)
        {
            return BCrypt.Net.BCrypt.Verify(password, Sifre);
        }
    }
}