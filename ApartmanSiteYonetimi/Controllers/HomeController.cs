using ApartmanSiteYonetimi.Data;
using ApartmanSiteYonetimi.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ApartmanSiteYonetimi.Controllers
{
    public class HomeController : Controller
    {
        private readonly SiteDbContext _context;

        public HomeController(SiteDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var toplamDaire = await _context.Daireler.CountAsync();
            var doluDaire = await _context.Daireler.CountAsync(d => d.Sakinler.Any());

            var model = new HomeIndexViewModel
            {
                BlokSayisi = await _context.Bloklar.CountAsync(),
                DaireSayisi = toplamDaire,
                SakinSayisi = await _context.Sakinler.CountAsync(),
                DuyuruSayisi = await _context.Duyurular.CountAsync(),
                DoluDaireSayisi = doluDaire,
                BosDaireSayisi = toplamDaire - doluDaire,
                BekleyenArizaSayisi = await _context.ArizaKayitlari.CountAsync(a => a.Durum != "Çözüldü"),
                OdenmemisAidatSayisi = await _context.Aidatlar.CountAsync(a => !a.OdendiMi),
                ToplamGider = await _context.Giderler.SumAsync(g => (decimal?)g.Tutar) ?? 0,
                SonDuyurular = await _context.Duyurular
                    .OrderByDescending(d => d.Onemli)
                    .ThenByDescending(d => d.Tarih)
                    .Take(6)
                    .ToListAsync(),
                OnemliDuyurular = await _context.Duyurular
                    .Where(d => d.Onemli)
                    .OrderByDescending(d => d.Tarih)
                    .Take(3)
                    .ToListAsync()
            };

            return View(model);
        }

        public async Task<IActionResult> Duyurular()
        {
            var duyurular = await _context.Duyurular
                .OrderByDescending(d => d.Onemli)
                .ThenByDescending(d => d.Tarih)
                .ToListAsync();

            return View(duyurular);
        }
    }
}
