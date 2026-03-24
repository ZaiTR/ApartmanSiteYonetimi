using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ApartmanSiteYonetimi.Models
{
    public class Abonelik
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Abonelik türü zorunludur")]
        [Display(Name = "Abonelik Türü")]
        [StringLength(50)]
        public string Tur { get; set; } = string.Empty; // Elektrik, Su, Doğalgaz vb.

        [Required(ErrorMessage = "Abone numarası zorunludur")]
        [Display(Name = "Abone No")]
        [StringLength(50)]
        public string AboneNo { get; set; } = string.Empty;

        [Display(Name = "Açıklama")]
        [StringLength(200)]
        public string? Aciklama { get; set; }

        // Foreign Key
        [Required]
        public int DaireId { get; set; }

        [ForeignKey("DaireId")]
        public Daire? Daire { get; set; }
    }
}
