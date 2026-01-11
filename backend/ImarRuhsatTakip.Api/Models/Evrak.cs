using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ImarRuhsatTakip.Api.Models
{
    public class Evrak
    {
        public int EvrakId { get; set; }

        [MaxLength(200)]
        public string DosyaAdi { get; set; } = string.Empty;

        public string? DosyaYolu { get; set; }

        public DateTime YüklemeTarihi { get; set; } = DateTime.UtcNow;

        // İlişki: Evrak bir başvuruya bağlı
        public int BasvuruId { get; set; }
        [ForeignKey("BasvuruId")]
        public Basvuru? Basvuru { get; set; }
    }
}