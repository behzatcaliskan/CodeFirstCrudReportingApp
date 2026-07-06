using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace project1.Models
{
    public class Musteri
    {
        public int Id { get; set; }

        public string AdSoyad { get; set; } = string.Empty;

        public string Telefon { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string FirmaAdi { get; set; } = string.Empty;

        public List<Proje> Projeler { get; set; } = new List<Proje>();

        public List<Talep> Talepler { get; set; } = new List<Talep>();
    }
}