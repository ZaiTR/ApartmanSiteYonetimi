using ApartmanSiteYonetimi.Data;
using ApartmanSiteYonetimi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ApartmanSiteYonetimi.Controllers
{
    public class AdminController : Controller
    {
        private readonly SiteDbContext _context;

        public AdminController(SiteDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var toplamDaire = await _context.Daireler.CountAsync();
            var doluDaire = await _context.Daireler.CountAsync(d => d.Sakinler.Any());
            var tahsilEdilen = await _context.Aidatlar.Where(a => a.OdendiMi).SumAsync(a => (decimal?)a.Tutar) ?? 0;
            var bekleyenAidatTutari = await _context.Aidatlar.Where(a => !a.OdendiMi).SumAsync(a => (decimal?)a.Tutar) ?? 0;
            var toplamGider = await _context.Giderler.SumAsync(g => (decimal?)g.Tutar) ?? 0;

            ViewBag.BlokSayisi = await _context.Bloklar.CountAsync();
            ViewBag.DaireSayisi = toplamDaire;
            ViewBag.SakinSayisi = await _context.Sakinler.CountAsync();
            ViewBag.DuyuruSayisi = await _context.Duyurular.CountAsync();
            ViewBag.ArizaSayisi = await _context.ArizaKayitlari.CountAsync();
            ViewBag.OdenmemisAidat = await _context.Aidatlar.CountAsync(a => !a.OdendiMi);
            ViewBag.ToplamGider = toplamGider;
            ViewBag.DoluDaire = doluDaire;
            ViewBag.BosDaire = toplamDaire - doluDaire;
            ViewBag.DolulukOrani = toplamDaire > 0 ? Math.Round((decimal)doluDaire / toplamDaire * 100, 1) : 0;
            ViewBag.TahsilEdilen = tahsilEdilen;
            ViewBag.BekleyenAidatTutari = bekleyenAidatTutari;
            ViewBag.NetDurum = tahsilEdilen - toplamGider;
            
            ViewBag.SonDuyurular = await _context.Duyurular.OrderByDescending(d => d.Tarih).Take(5).ToListAsync();
            ViewBag.SonArizalar = await _context.ArizaKayitlari
                .Include(a => a.Daire)
                .ThenInclude(d => d.Blok)
                .OrderByDescending(a => a.KayitTarihi)
                .Take(5)
                .ToListAsync();

            ViewBag.BekleyenAidatlar = await _context.Aidatlar
                .Where(a => !a.OdendiMi)
                .Include(a => a.Daire)
                .ThenInclude(d => d!.Blok)
                .OrderByDescending(a => a.AidatAyi)
                .Take(5)
                .ToListAsync();

            return View();
        }
    }
}
