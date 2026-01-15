using System;

namespace StokTakipFinal.Domain
{
    public class Satis : BaseEntity
    {
        public int MusteriId { get; set; }
        public int UrunId { get; set; }

        public int Adet { get; set; }
        public decimal ToplamFiyat { get; set; }
        public DateTime Tarih { get; set; }
    }
}