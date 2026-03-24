using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ApartmanSiteYonetimi.Models
{
    public class Gider
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Gider türü zorunludur")]
        [Display(Name = "Gider Türü")]
        [StringLength(100)]
        public string GiderTuru { get; set; } = string.Empty;

        [Required(ErrorMessage = "Tutar zorunludur")]
        [Display(Name = "Tutar (₺)")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Tutar { get; set; }

        [Display(Name = "Tarih")]
        [DataType(DataType.Date)]
        public DateTime Tarih { get; set; } = DateTime.Now;

        [Display(Name = "Açıklama")]
        [StringLength(500)]
        public string? Aciklama { get; set; }
    }
}
