using ClosedXML.Excel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PdfSharpCore.Drawing;
using PdfSharpCore.Pdf;
using project1.Models;

namespace project1.Controllers
{
    public class RaporController : Controller
    {
        private readonly ApplicationDbContext dbcontext;

        public RaporController(ApplicationDbContext dbcontext)
        {
            this.dbcontext = dbcontext;
        }

        public IActionResult Index()
        {
            ViewBag.ToplamHizmet = dbcontext.Hizmetler.Count();
            ViewBag.ToplamMusteri = dbcontext.Musteriler.Count();
            ViewBag.ToplamProje = dbcontext.Projeler.Count();
            ViewBag.ToplamTalep = dbcontext.Talepler.Count();

            ViewBag.ToplamButce = dbcontext.Projeler.Sum(x => (decimal?)x.Butce) ?? 0;

            ViewBag.TamamlananProje = dbcontext.Projeler.Count(x => x.Durum == "Tamamlandı");
            ViewBag.DevamEdenProje = dbcontext.Projeler.Count(x => x.Durum == "Devam Ediyor");
            ViewBag.BekleyenTalep = dbcontext.Talepler.Count(x => x.Durum == "Bekliyor");

            ViewBag.HizmeteGoreProjeler = dbcontext.Projeler
                .Include(x => x.Hizmet)
                .GroupBy(x => x.Hizmet.HizmetAdi)
                .Select(x => new
                {
                    HizmetAdi = x.Key,
                    ProjeSayisi = x.Count()
                })
                .ToList();

            ViewBag.MusteriyeGoreTalepler = dbcontext.Talepler
                .Include(x => x.Musteri)
                .GroupBy(x => x.Musteri.AdSoyad)
                .Select(x => new
                {
                    MusteriAdi = x.Key,
                    TalepSayisi = x.Count()
                })
                .ToList();

            return View();
        }

        public IActionResult ExportToExcel()
        {
            using (var workbook = new XLWorkbook())
            {
                var genelSheet = workbook.Worksheets.Add("Genel Rapor");

                genelSheet.Cell(1, 1).Value = "Rapor Başlığı";
                genelSheet.Cell(1, 2).Value = "Değer";

                genelSheet.Cell(2, 1).Value = "Toplam Hizmet Sayısı";
                genelSheet.Cell(2, 2).Value = dbcontext.Hizmetler.Count();

                genelSheet.Cell(3, 1).Value = "Toplam Müşteri Sayısı";
                genelSheet.Cell(3, 2).Value = dbcontext.Musteriler.Count();

                genelSheet.Cell(4, 1).Value = "Toplam Proje Sayısı";
                genelSheet.Cell(4, 2).Value = dbcontext.Projeler.Count();

                genelSheet.Cell(5, 1).Value = "Toplam Talep Sayısı";
                genelSheet.Cell(5, 2).Value = dbcontext.Talepler.Count();

                genelSheet.Cell(6, 1).Value = "Toplam Proje Bütçesi";
                genelSheet.Cell(6, 2).Value = dbcontext.Projeler.Sum(x => (decimal?)x.Butce) ?? 0;

                genelSheet.Cell(7, 1).Value = "Tamamlanan Proje Sayısı";
                genelSheet.Cell(7, 2).Value = dbcontext.Projeler.Count(x => x.Durum == "Tamamlandı");

                genelSheet.Cell(8, 1).Value = "Devam Eden Proje Sayısı";
                genelSheet.Cell(8, 2).Value = dbcontext.Projeler.Count(x => x.Durum == "Devam Ediyor");

                genelSheet.Cell(9, 1).Value = "Bekleyen Talep Sayısı";
                genelSheet.Cell(9, 2).Value = dbcontext.Talepler.Count(x => x.Durum == "Bekliyor");

                genelSheet.Range("A1:B1").Style.Font.Bold = true;
                genelSheet.Columns().AdjustToContents();

                var hizmetSheet = workbook.Worksheets.Add("Hizmete Göre Projeler");

                hizmetSheet.Cell(1, 1).Value = "Hizmet Adı";
                hizmetSheet.Cell(1, 2).Value = "Proje Sayısı";

                var hizmeteGoreProjeler = dbcontext.Projeler
                    .Include(x => x.Hizmet)
                    .GroupBy(x => x.Hizmet.HizmetAdi)
                    .Select(x => new
                    {
                        HizmetAdi = x.Key,
                        ProjeSayisi = x.Count()
                    })
                    .ToList();

                int hizmetRow = 2;

                foreach (var item in hizmeteGoreProjeler)
                {
                    hizmetSheet.Cell(hizmetRow, 1).Value = item.HizmetAdi;
                    hizmetSheet.Cell(hizmetRow, 2).Value = item.ProjeSayisi;
                    hizmetRow++;
                }

                hizmetSheet.Range("A1:B1").Style.Font.Bold = true;
                hizmetSheet.Columns().AdjustToContents();

                var musteriSheet = workbook.Worksheets.Add("Müşteriye Göre Talepler");

                musteriSheet.Cell(1, 1).Value = "Müşteri Adı";
                musteriSheet.Cell(1, 2).Value = "Talep Sayısı";

                var musteriyeGoreTalepler = dbcontext.Talepler
                    .Include(x => x.Musteri)
                    .GroupBy(x => x.Musteri.AdSoyad)
                    .Select(x => new
                    {
                        MusteriAdi = x.Key,
                        TalepSayisi = x.Count()
                    })
                    .ToList();

                int musteriRow = 2;

                foreach (var item in musteriyeGoreTalepler)
                {
                    musteriSheet.Cell(musteriRow, 1).Value = item.MusteriAdi;
                    musteriSheet.Cell(musteriRow, 2).Value = item.TalepSayisi;
                    musteriRow++;
                }

                musteriSheet.Range("A1:B1").Style.Font.Bold = true;
                musteriSheet.Columns().AdjustToContents();

                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    var content = stream.ToArray();

                    return File(
                        content,
                        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                        "CodeFirstRapor.xlsx"
                    );
                }
            }
        }

        public IActionResult ExportToPdf()
        {
            var document = new PdfDocument();
            document.Info.Title = "Code First Proje Raporu";

            var page = document.AddPage();
            page.Size = PdfSharpCore.PageSize.A4;

            var gfx = XGraphics.FromPdfPage(page);

            var titleFont = new XFont("Arial", 18, XFontStyle.Bold);
            var headerFont = new XFont("Arial", 12, XFontStyle.Bold);
            var textFont = new XFont("Arial", 10, XFontStyle.Regular);

            int y = 40;

            gfx.DrawString("Code First Proje Raporu", titleFont, XBrushes.Black,
                new XRect(0, y, page.Width, 30), XStringFormats.TopCenter);

            y += 50;

            gfx.DrawString("Genel Özet", headerFont, XBrushes.Black, 40, y);
            y += 25;

            gfx.DrawString($"Toplam Hizmet Sayısı: {dbcontext.Hizmetler.Count()}", textFont, XBrushes.Black, 40, y);
            y += 20;

            gfx.DrawString($"Toplam Müşteri Sayısı: {dbcontext.Musteriler.Count()}", textFont, XBrushes.Black, 40, y);
            y += 20;

            gfx.DrawString($"Toplam Proje Sayısı: {dbcontext.Projeler.Count()}", textFont, XBrushes.Black, 40, y);
            y += 20;

            gfx.DrawString($"Toplam Talep Sayısı: {dbcontext.Talepler.Count()}", textFont, XBrushes.Black, 40, y);
            y += 20;

            var toplamButce = dbcontext.Projeler.Sum(x => (decimal?)x.Butce) ?? 0;
            gfx.DrawString($"Toplam Proje Bütçesi: {toplamButce}", textFont, XBrushes.Black, 40, y);
            y += 20;

            gfx.DrawString($"Tamamlanan Proje Sayısı: {dbcontext.Projeler.Count(x => x.Durum == "Tamamlandı")}", textFont, XBrushes.Black, 40, y);
            y += 20;

            gfx.DrawString($"Devam Eden Proje Sayısı: {dbcontext.Projeler.Count(x => x.Durum == "Devam Ediyor")}", textFont, XBrushes.Black, 40, y);
            y += 20;

            gfx.DrawString($"Bekleyen Talep Sayısı: {dbcontext.Talepler.Count(x => x.Durum == "Bekliyor")}", textFont, XBrushes.Black, 40, y);
            y += 40;

            gfx.DrawString("Hizmete Göre Proje Sayıları", headerFont, XBrushes.Black, 40, y);
            y += 25;

            var hizmeteGoreProjeler = dbcontext.Projeler
                .Include(x => x.Hizmet)
                .GroupBy(x => x.Hizmet.HizmetAdi)
                .Select(x => new
                {
                    HizmetAdi = x.Key,
                    ProjeSayisi = x.Count()
                })
                .ToList();

            foreach (var item in hizmeteGoreProjeler)
            {
                gfx.DrawString($"{item.HizmetAdi}: {item.ProjeSayisi} proje", textFont, XBrushes.Black, 40, y);
                y += 20;

                if (y > 780)
                {
                    page = document.AddPage();
                    page.Size = PdfSharpCore.PageSize.A4;
                    gfx = XGraphics.FromPdfPage(page);
                    y = 40;
                }
            }

            y += 20;

            gfx.DrawString("Müşteriye Göre Talep Sayıları", headerFont, XBrushes.Black, 40, y);
            y += 25;

            var musteriyeGoreTalepler = dbcontext.Talepler
                .Include(x => x.Musteri)
                .GroupBy(x => x.Musteri.AdSoyad)
                .Select(x => new
                {
                    MusteriAdi = x.Key,
                    TalepSayisi = x.Count()
                })
                .ToList();

            foreach (var item in musteriyeGoreTalepler)
            {
                gfx.DrawString($"{item.MusteriAdi}: {item.TalepSayisi} talep", textFont, XBrushes.Black, 40, y);
                y += 20;

                if (y > 780)
                {
                    page = document.AddPage();
                    page.Size = PdfSharpCore.PageSize.A4;
                    gfx = XGraphics.FromPdfPage(page);
                    y = 40;
                }
            }

            using (var stream = new MemoryStream())
            {
                document.Save(stream, false);
                var content = stream.ToArray();

                return File(content, "application/pdf", "CodeFirstRapor.pdf");
            }
        }
    }
}