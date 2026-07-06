
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using project1.Models;

namespace project1.Controllers
{
    public class TalepController : Controller
    {
        private readonly ApplicationDbContext dbcontext;

        public TalepController(ApplicationDbContext dbcontext)
        {
            this.dbcontext = dbcontext;
        }

        public IActionResult Index(string arama)
        {
            var talepler = dbcontext.Talepler
                .Include(x => x.Hizmet)
                .Include(x => x.Musteri)
                .AsQueryable();

            if (!string.IsNullOrEmpty(arama))
            {
                talepler = talepler.Where(x =>
                    x.TalepBaslik.Contains(arama) ||
                    x.TalepDetay.Contains(arama) ||
                    x.Durum.Contains(arama) ||
                    x.Hizmet.HizmetAdi.Contains(arama) ||
                    x.Musteri.AdSoyad.Contains(arama));
            }

            ViewBag.Arama = arama;

            return View(talepler.ToList());
        }

        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.Hizmetler = new SelectList(dbcontext.Hizmetler.ToList(), "Id", "HizmetAdi");
            ViewBag.Musteriler = new SelectList(dbcontext.Musteriler.ToList(), "Id", "AdSoyad");

            return View();
        }

        [HttpPost]
        public IActionResult Create(Talep talep)
        {
            dbcontext.Talepler.Add(talep);
            dbcontext.SaveChanges();

            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var talep = dbcontext.Talepler.Find(id);

            if (talep == null)
            {
                return NotFound();
            }

            ViewBag.Hizmetler = new SelectList(dbcontext.Hizmetler.ToList(), "Id", "HizmetAdi", talep.HizmetId);
            ViewBag.Musteriler = new SelectList(dbcontext.Musteriler.ToList(), "Id", "AdSoyad", talep.MusteriId);

            return View(talep);
        }

        [HttpPost]
        public IActionResult Edit(Talep talep)
        {
            dbcontext.Talepler.Update(talep);
            dbcontext.SaveChanges();

            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            var talep = dbcontext.Talepler.Find(id);

            if (talep != null)
            {
                dbcontext.Talepler.Remove(talep);
                dbcontext.SaveChanges();
            }

            return RedirectToAction("Index");
        }
    }
}

