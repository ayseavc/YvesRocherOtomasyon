namespace StokTakipFinal.Domain
{
    public class Musteri : BaseEntity
    {
        public string AdSoyad { get; set; }
        public string Telefon { get; set; }
        public string Adres { get; set; }

        public string Tur { get; set; }

        public override string ToString()
        {
            return AdSoyad;
        }
    }
}