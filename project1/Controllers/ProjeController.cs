
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using project1.Models;

namespace project1.Controllers
{
    public class ProjeController : Controller
    {
        private readonly ApplicationDbContext dbcontext;

        public ProjeController(ApplicationDbContext dbcontext)
        {
            this.dbcontext = dbcontext;
        }

        public IActionResult Index(string arama)
        {
            var projeler = dbcontext.Projeler
                .Include(x => x.Hizmet)
                .Include(x => x.Musteri)
                .AsQueryable();

            if (!string.IsNullOrEmpty(arama))
            {
                projeler = projeler.Where(x =>
                    x.ProjeAdi.Contains(arama) ||
                    x.Durum.Contains(arama) ||
                    x.Hizmet.HizmetAdi.Contains(arama) ||
                    x.Musteri.AdSoyad.Contains(arama));
            }

            ViewBag.Arama = arama;

            return View(projeler.ToList());
        }

        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.Hizmetler = new SelectList(dbcontext.Hizmetler.ToList(), "Id", "HizmetAdi");
            ViewBag.Musteriler = new SelectList(dbcontext.Musteriler.ToList(), "Id", "AdSoyad");

            return View();
        }

        [HttpPost]
        public IActionResult Create(Proje proje)
        {
            dbcontext.Projeler.Add(proje);
            dbcontext.SaveChanges();

            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var proje = dbcontext.Projeler.Find(id);

            if (proje == null)
            {
                return NotFound();
            }

            ViewBag.Hizmetler = new SelectList(dbcontext.Hizmetler.ToList(), "Id", "HizmetAdi", proje.HizmetId);
            ViewBag.Musteriler = new SelectList(dbcontext.Musteriler.ToList(), "Id", "AdSoyad", proje.MusteriId);

            return View(proje);
        }

        [HttpPost]
        public IActionResult Edit(Proje proje)
        {
            dbcontext.Projeler.Update(proje);
            dbcontext.SaveChanges();

            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            var proje = dbcontext.Projeler.Find(id);

            if (proje != null)
            {
                dbcontext.Projeler.Remove(proje);
                dbcontext.SaveChanges();
            }

            return RedirectToAction("Index");
        }
    }
}

