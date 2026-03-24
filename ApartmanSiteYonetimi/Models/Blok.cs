using System.ComponentModel.DataAnnotations;

namespace ApartmanSiteYonetimi.Models
{
    public class Blok
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Blok adı zorunludur")]
        [Display(Name = "Blok Adı")]
        [StringLength(50)]
        public string BlokAdi { get; set; } = string.Empty;

        [Required(ErrorMessage = "Kat sayısı zorunludur")]
        [Display(Name = "Kat Sayısı")]
        [Range(1, 100)]
        public int KatSayisi { get; set; }

        // Navigation
        public ICollection<Daire> Daireler { get; set; } = new List<Daire>();
    }
}
