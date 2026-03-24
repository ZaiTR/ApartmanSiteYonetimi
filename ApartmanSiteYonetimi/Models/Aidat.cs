using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ApartmanSiteYonetimi.Models
{
    public class Aidat
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Tutar zorunludur")]
        [Display(Name = "Tutar (₺)")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Tutar { get; set; }

        [Required(ErrorMessage = "Aidat ayı zorunludur")]
        [Display(Name = "Aidat Ayı")]
        [StringLength(20)]
        public string AidatAyi { get; set; } = string.Empty;

        [Display(Name = "Ödeme Tarihi")]
        [DataType(DataType.Date)]
        public DateTime? OdemeTarihi { get; set; }

        [Display(Name = "Ödendi Mi?")]
        public bool OdendiMi { get; set; } = false;

        // Foreign Key
        [Required(ErrorMessage = "Daire seçimi zorunludur")]
        [Display(Name = "Daire")]
        public int DaireId { get; set; }

        [ForeignKey("DaireId")]
        public Daire? Daire { get; set; }
    }
}
