using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ApartmanSiteYonetimi.Models
{
    public class ArizaKaydi
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Açıklama zorunludur")]
        [Display(Name = "Açıklama")]
        [StringLength(500)]
        public string Aciklama { get; set; } = string.Empty;

        [Display(Name = "Kayıt Tarihi")]
        [DataType(DataType.DateTime)]
        public DateTime KayitTarihi { get; set; } = DateTime.Now;

        [Display(Name = "Durum")]
        [StringLength(50)]
        public string Durum { get; set; } = "Beklemede";

        [Display(Name = "Çözüm Tarihi")]
        [DataType(DataType.Date)]
        public DateTime? CozumTarihi { get; set; }

        // Foreign Key
        [Required(ErrorMessage = "Daire seçimi zorunludur")]
        [Display(Name = "Daire")]
        public int DaireId { get; set; }

        [ForeignKey("DaireId")]
        public Daire? Daire { get; set; }
    }
}
