using Microsoft.AspNetCore.Mvc;
using project1.Models;

namespace project1.Controllers
{
    public class HizmetController : Controller
    {
        private readonly ApplicationDbContext dbcontext;

        public HizmetController(ApplicationDbContext dbcontext)
        {
            this.dbcontext = dbcontext;
        }

        public IActionResult Index(string arama)
        {
            var hizmetler = dbcontext.Hizmetler.AsQueryable();

            if (!string.IsNullOrEmpty(arama))
            {
                hizmetler = hizmetler.Where(x =>
                    x.HizmetAdi.Contains(arama) ||
                    x.Aciklama.Contains(arama));
            }

            ViewBag.Arama = arama;

            return View(hizmetler.ToList());
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Hizmet hizmet)
        {
            dbcontext.Hizmetler.Add(hizmet);
            dbcontext.SaveChanges();

            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var hizmet = dbcontext.Hizmetler.Find(id);

            if (hizmet == null)
            {
                return NotFound();
            }

            return View(hizmet);
        }

        [HttpPost]
        public IActionResult Edit(Hizmet hizmet)
        {
            dbcontext.Hizmetler.Update(hizmet);
            dbcontext.SaveChanges();

            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            var hizmet = dbcontext.Hizmetler.Find(id);

            if (hizmet != null)
            {
                dbcontext.Hizmetler.Remove(hizmet);
                dbcontext.SaveChanges();
            }

            return RedirectToAction("Index");
        }
    }
}