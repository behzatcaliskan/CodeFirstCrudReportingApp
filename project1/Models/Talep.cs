namespace project1.Models
{
    public class Talep
    {
        public int Id { get; set; }

        public string TalepBaslik { get; set; } = string.Empty;

        public string TalepDetay { get; set; } = string.Empty;

        public DateTime TalepTarihi { get; set; }

        public string Durum { get; set; } = string.Empty;

        public int HizmetId { get; set; }

        public Hizmet Hizmet { get; set; } = null!;

        public int MusteriId { get; set; }

        public Musteri Musteri { get; set; } = null!;
    }
}