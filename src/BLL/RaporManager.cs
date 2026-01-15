using System;
using System.Data;
using StokTakipFinal.DAL;
using MySql.Data.MySqlClient;

namespace StokTakipFinal.BLL
{
    public class RaporManager
    {
        RaporDal _raporDal = new RaporDal();

        // 1. Kritik Stok (Stok < 10)
        public DataTable KritikStokListesi()
        {
            return _raporDal.KritikStokGetir();
        }

        // 2. En Çok Satılan Ürünler
        public DataTable CokSatilanlarListesi()
        {
            return _raporDal.EnCokSatilanlariGetir();
        }

        // 3. Müşteri Ciroları
        public DataTable MusteriRaporu()
        {
            return _raporDal.MusteriAlisverisRaporu();
        }

        // 4. Kâr / Zarar Tablosu
        public DataTable KarZararRaporu()
        {
            return _raporDal.KarZararGetir();
        }

        public DataTable TarihliKarZararRaporu(DateTime baslangic, DateTime bitis)
        {
            string query = @"SELECT u.urun_adi, 
                     SUM(s.adet) as SatilanAdet, 
                     SUM(s.toplam_fiyat) as ToplamCiro,
                     SUM(s.toplam_fiyat - (u.alis_fiyati * s.adet)) as NetKar
                     FROM satislar s 
                     INNER JOIN urunler u ON s.urun_id = u.id
                     WHERE s.tarih BETWEEN @p1 AND @p2
                     GROUP BY u.urun_adi";

            MySqlParameter[] parameters = {
        new MySqlParameter("@p1", baslangic),
        new MySqlParameter("@p2", bitis)
    };

            return _raporDal.ExecuteQuery(query, parameters);
        }
        public DataTable AylikSatisRaporu()
        {
            using (MySqlConnection baglanti = new MySqlConnection(Baglanti.Adres))
            {
                baglanti.Open();

                string sorgu = @"
            SELECT 
                DATE_FORMAT(tarih, '%Y-%m') as 'Dönem', 
                COUNT(*) as 'Toplam Satış Sayısı', 
                SUM(toplam_fiyat) as 'Toplam Ciro',
                SUM(indirim_tutari) as 'Toplam İndirim'
            FROM satislar 
            GROUP BY DATE_FORMAT(tarih, '%Y-%m') 
            ORDER BY Dönem DESC";

                MySqlCommand komut = new MySqlCommand(sorgu, baglanti);
                MySqlDataAdapter adaptor = new MySqlDataAdapter(komut);
                DataTable tablo = new DataTable();
                adaptor.Fill(tablo);

                return tablo;
            }
        }

        public decimal BugunkuCiroyuGetir()
        {
            decimal ciro = 0;
            using (MySqlConnection baglanti = new MySqlConnection(Baglanti.Adres))
            {
                baglanti.Open();

                string sorgu = "SELECT SUM(toplam_fiyat) FROM satislar WHERE DATE(tarih) = CURDATE()";

                MySqlCommand komut = new MySqlCommand(sorgu, baglanti);

                object sonuc = komut.ExecuteScalar();

                if (sonuc != DBNull.Value && sonuc != null)
                {
                    ciro = Convert.ToDecimal(sonuc);
                }
            }
            return ciro;
        }

        public int ToplamUrunSayisi()
        {
            using (MySqlConnection baglanti = new MySqlConnection(Baglanti.Adres))
            {
                baglanti.Open();
                MySqlCommand komut = new MySqlCommand("SELECT COUNT(*) FROM urunler", baglanti);
                return Convert.ToInt32(komut.ExecuteScalar());
            }
        }
    }
}