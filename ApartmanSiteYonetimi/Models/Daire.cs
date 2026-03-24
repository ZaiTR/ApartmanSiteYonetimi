using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ApartmanSiteYonetimi.Models
{
    public class Daire
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Daire numarası zorunludur")]
        [Display(Name = "Daire No")]
        [StringLength(10)]
        public string DaireNo { get; set; } = string.Empty;

        [Required(ErrorMessage = "Kat bilgisi zorunludur")]
        [Display(Name = "Kat")]
        public int Kat { get; set; }

        [Display(Name = "Metrekare")]
        [Range(10, 1000)]
        public int? MetreKare { get; set; }

        [Display(Name = "Aktif Mi?")]
        public bool DurumAktifMi { get; set; } = true;

        // Foreign Key
        [Required(ErrorMessage = "Blok seçimi zorunludur")]
        [Display(Name = "Blok")]
        public int BlokId { get; set; }

        [ForeignKey("BlokId")]
        public Blok? Blok { get; set; }

        // Navigation
        public ICollection<Sakin> Sakinler { get; set; } = new List<Sakin>();
        public ICollection<Aidat> Aidatlar { get; set; } = new List<Aidat>();
        public ICollection<ArizaKaydi> ArizaKayitlari { get; set; } = new List<ArizaKaydi>();
        public ICollection<Abonelik> Abonelikler { get; set; } = new List<Abonelik>();
    }
}
