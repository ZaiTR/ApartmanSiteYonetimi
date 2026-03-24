using ApartmanSiteYonetimi.Models;

namespace ApartmanSiteYonetimi.Models.ViewModels
{
    public class HomeIndexViewModel
    {
        public int BlokSayisi { get; set; }
        public int DaireSayisi { get; set; }
        public int SakinSayisi { get; set; }
        public int DuyuruSayisi { get; set; }
        public int BosDaireSayisi { get; set; }
        public int DoluDaireSayisi { get; set; }
        public int BekleyenArizaSayisi { get; set; }
        public int OdenmemisAidatSayisi { get; set; }
        public decimal ToplamGider { get; set; }
        public List<Duyuru> SonDuyurular { get; set; } = new();
        public List<Duyuru> OnemliDuyurular { get; set; } = new();
    }
}
