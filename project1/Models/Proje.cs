namespace project1.Models
{
    public class Proje
    {
        public int Id { get; set; }

        public string ProjeAdi { get; set; } = string.Empty;

        public string Durum { get; set; } = string.Empty;

        public DateTime BaslangicTarihi { get; set; }

        public decimal Butce { get; set; }

        public int HizmetId { get; set; }

        public Hizmet Hizmet { get; set; } = null!;

        public int MusteriId { get; set; }

        public Musteri Musteri { get; set; } = null!;
    }
}