namespace StokTakipFinal.Domain
{
    // Bu sınıf 'abstract' olarak tanımlandı, yani tek başına new'lenemez.
    // Sadece diğer sınıflara (Urun, Musteri vb.) miras vermek için kullanılır.
    public abstract class BaseEntity
    {
        public int Id { get; set; }
    }
}