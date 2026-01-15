using System;
using System.Data;
using MySql.Data.MySqlClient;

namespace StokTakipFinal.DAL
{
    public class RaporDal
    {
        // 1. RAPOR: Kritik Stok Raporu
        // Stok sayısı 10'un altına düşen ürünleri listeler.
        public DataTable KritikStokGetir()
        {
            using (MySqlConnection baglanti = new MySqlConnection(Baglanti.Adres))
            {
                baglanti.Open();
                // Basit bir SELECT sorgusu
                string sorgu = "SELECT urun_adi, stok, fiyat FROM urunler WHERE stok < 10 ORDER BY stok ASC";

                MySqlDataAdapter adaptor = new MySqlDataAdapter(sorgu, baglanti);
                DataTable tablo = new DataTable();
                adaptor.Fill(tablo);
                return tablo;
            }
        }

        // 2. RAPOR: En Çok Satılan Ürünler
        public DataTable EnCokSatilanlariGetir()
        {
            using (MySqlConnection baglanti = new MySqlConnection(Baglanti.Adres))
            {
                baglanti.Open();
                string sorgu = @"SELECT 
                                    u.urun_adi, 
                                    SUM(s.adet) as toplam_satis_adeti, 
                                    SUM(s.toplam_fiyat) as toplam_ciro 
                               FROM satislar s 
                               JOIN urunler u ON s.urun_id = u.id 
                               GROUP BY u.urun_adi 
                               ORDER BY toplam_satis_adeti DESC";

                MySqlDataAdapter adaptor = new MySqlDataAdapter(sorgu, baglanti);
                DataTable tablo = new DataTable();
                adaptor.Fill(tablo);
                return tablo;
            }
        }

        // 3. RAPOR: Müşteri Bazlı Satış
        public DataTable MusteriAlisverisRaporu()
        {
            using (MySqlConnection baglanti = new MySqlConnection(Baglanti.Adres))
            {
                baglanti.Open();
                string sorgu = @"SELECT 
                                    m.ad_soyad, 
                                    COUNT(s.id) as islem_sayisi, 
                                    SUM(s.toplam_fiyat) as harcanan_tutar 
                               FROM satislar s 
                               JOIN musteriler m ON s.musteri_id = m.id 
                               GROUP BY m.ad_soyad 
                               ORDER BY harcanan_tutar DESC";

                MySqlDataAdapter adaptor = new MySqlDataAdapter(sorgu, baglanti);
                DataTable tablo = new DataTable();
                adaptor.Fill(tablo);
                return tablo;
            }
        }

        // 4. RAPOR: Kâr/Zarar Analizi
        public DataTable KarZararGetir()
        {
            using (MySqlConnection baglanti = new MySqlConnection(Baglanti.Adres))
            {
                baglanti.Open();
                // Bu sorguda matematiksel işlem veritabanı tarafında yapılıyor 
                string sorgu = @"SELECT 
                                    u.urun_adi AS UrunAdi,
                                    SUM(s.adet) AS SatilanAdet,
                                    SUM(s.toplam_fiyat) AS ToplamCiro,
                                    (SUM(s.adet) * u.alis_fiyati) AS ToplamMaliyet,
                                    (SUM(s.toplam_fiyat) - (SUM(s.adet) * u.alis_fiyati)) AS NetKar
                                FROM satislar s
                                JOIN urunler u ON s.urun_id = u.id
                                GROUP BY u.urun_adi, u.alis_fiyati
                                ORDER BY NetKar DESC";

                MySqlDataAdapter adaptor = new MySqlDataAdapter(sorgu, baglanti);
                DataTable tablo = new DataTable();
                adaptor.Fill(tablo);
                return tablo;
            }
        }
        public DataTable ExecuteQuery(string query, MySqlParameter[] parameters)
        {
            // Veritabanı bağlantı sınıfını kullanarak sorguyu çalıştırır
            return Baglanti.ExecuteQuery(query, parameters);
        }
    }
}