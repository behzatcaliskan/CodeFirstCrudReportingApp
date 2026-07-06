
using Microsoft.AspNetCore.Mvc;
using project1.Models;

namespace project1.Controllers
{
    public class MusteriController : Controller
    {
        private readonly ApplicationDbContext dbcontext;

        public MusteriController(ApplicationDbContext dbcontext)
        {
            this.dbcontext = dbcontext;
        }

        public IActionResult Index(string arama)
        {
            var musteriler = dbcontext.Musteriler.AsQueryable();

            if (!string.IsNullOrEmpty(arama))
            {
                musteriler = musteriler.Where(x =>
                    x.AdSoyad.Contains(arama) ||
                    x.FirmaAdi.Contains(arama) ||
                    x.Email.Contains(arama) ||
                    x.Telefon.Contains(arama));
            }

            ViewBag.Arama = arama;

            return View(musteriler.ToList());
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Musteri musteri)
        {
            dbcontext.Musteriler.Add(musteri);
            dbcontext.SaveChanges();

            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var musteri = dbcontext.Musteriler.Find(id);

            if (musteri == null)
            {
                return NotFound();
            }

            return View(musteri);
        }

        [HttpPost]
        public IActionResult Edit(Musteri musteri)
        {
            dbcontext.Musteriler.Update(musteri);
            dbcontext.SaveChanges();

            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            var musteri = dbcontext.Musteriler.Find(id);

            if (musteri != null)
            {
                dbcontext.Musteriler.Remove(musteri);
                dbcontext.SaveChanges();
            }

            return RedirectToAction("Index");
        }
    }
}

