using System;
using System.ComponentModel.DataAnnotations;
using ImarRuhsatTakip.Api.Enums;

namespace ImarRuhsatTakip.Api.Models
{
    public class Basvuru
    {
        public int BasvuruId { get; set; }
        public int? VatandasId { get; set; }
        public Vatandas? Vatandas { get; set; }
        [MaxLength(100)] public string ParselNo { get; set; } = string.Empty;
        public DateTime BasvuruTarihi { get; set; } = DateTime.UtcNow;
        public BasvuruDurum Durum { get; set; } = BasvuruDurum.Beklemede;
        [MaxLength(100)] public string? RuhsatTuru { get; set; }
    }
}