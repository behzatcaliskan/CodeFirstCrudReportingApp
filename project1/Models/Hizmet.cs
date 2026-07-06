using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace project1.Models
{
    public class Hizmet
    {
        public int Id { get; set; }

        public string HizmetAdi { get; set; } = string.Empty;

        public string Aciklama { get; set; } = string.Empty;

        public decimal Fiyat { get; set; }

        public List<Proje> Projeler { get; set; } = new List<Proje>();

        public List<Talep> Talepler { get; set; } = new List<Talep>();
    }
}