using System.ComponentModel.DataAnnotations;

namespace ApartmanSiteYonetimi.Models
{
    public class Reklam
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Reklam başlığı zorunludur.")]
        [Display(Name = "Başlık")]
        public string Baslik { get; set; }

        [Display(Name = "Görsel Yolu")]
        public string? GorselYolu { get; set; }

        [Display(Name = "Yönlendirme Linki")]
        public string? YonlendirmeLinki { get; set; }

        [Required(ErrorMessage = "Konum seçilmelidir.")]
        [Display(Name = "Konum")]
        public string Konum { get; set; } // "Sol", "Sag"

        [Display(Name = "Aktif mi?")]
        public bool AktifMi { get; set; } = true;

        [Display(Name = "Eklenme Tarihi")]
        public DateTime EklenmeTarihi { get; set; } = DateTime.Now;
    }
}
