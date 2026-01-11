using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace ImarRuhsatTakip.Api.Models
{
    public class Vatandas
    {
        public int VatandasId { get; set; }
        [MaxLength(11)] public string? TcNo { get; set; }
        [MaxLength(100)] public string Ad { get; set; } = string.Empty;
        [MaxLength(100)] public string Soyad { get; set; } = string.Empty;
        [MaxLength(20)] public string? Telefon { get; set; }
        [MaxLength(150)] public string? Email { get; set; }

        public ICollection<Basvuru> Basvurular { get; set; } = new List<Basvuru>();
    }
}