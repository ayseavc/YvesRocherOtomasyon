namespace StokTakipFinal.Domain
{
    public class Urun : BaseEntity
    {
        public string UrunAdi { get; set; }
        public int Stok { get; set; }
        public decimal AlisFiyati { get; set; }
        public decimal Fiyat { get; set; } 

        public override string ToString()
        {
            return UrunAdi;
        }
    }
}