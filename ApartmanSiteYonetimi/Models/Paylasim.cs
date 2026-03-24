using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ApartmanSiteYonetimi.Models
{
    public class Paylasim
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Ad soyad zorunludur")]
        [Display(Name = "Ad Soyad")]
        [StringLength(100)]
        public string AdSoyad { get; set; } = string.Empty;

        [Display(Name = "Telefon")]
        [StringLength(15)]
        public string? Telefon { get; set; }

        [Display(Name = "E-posta")]
        [EmailAddress(ErrorMessage = "Geçersiz e-posta adresi")]
        [StringLength(100)]
        public string? Email { get; set; }

        [Display(Name = "Giriş Tarihi")]
        [DataType(DataType.Date)]
        public DateTime GirisTarihi { get; set; } = DateTime.Now;

        // Foreign Key
        [Required(ErrorMessage = "Daire seçimi zorunludur")]
        [Display(Name = "Daire")]
        public int DaireId { get; set; }

        [ForeignKey("DaireId")]
        public Daire? Daire { get; set; }
    }
}
