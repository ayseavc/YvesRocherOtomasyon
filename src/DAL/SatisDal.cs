using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using StokTakipFinal.Domain;

namespace StokTakipFinal.DAL
{
    public class SatisDal
    {
        public List<Satis> HepsiniGetir()
        {
            List<Satis> satislar = new List<Satis>();

            using (MySqlConnection baglanti = new MySqlConnection(Baglanti.Adres))
            {
                baglanti.Open();
                string sorgu = "SELECT * FROM satislar ORDER BY tarih DESC";
                MySqlCommand komut = new MySqlCommand(sorgu, baglanti);
                MySqlDataReader okuyucu = komut.ExecuteReader();

                while (okuyucu.Read())
                {
                    Satis s = new Satis();
                    s.Id = Convert.ToInt32(okuyucu["id"]);
                    s.MusteriId = Convert.ToInt32(okuyucu["musteri_id"]);
                    s.UrunId = Convert.ToInt32(okuyucu["urun_id"]);
                    s.Adet = Convert.ToInt32(okuyucu["adet"]);
                    s.ToplamFiyat = Convert.ToDecimal(okuyucu["toplam_fiyat"]);

                    if (okuyucu["tarih"] != DBNull.Value)
                        s.Tarih = Convert.ToDateTime(okuyucu["tarih"]);
                    else
                        s.Tarih = DateTime.Now; 

                    satislar.Add(s);
                }
            }
            return satislar;
        }

        public void Ekle(Satis entity)
        {
            using (MySqlConnection baglanti = new MySqlConnection(Baglanti.Adres))
            {
                baglanti.Open();

                string sorgu = "INSERT INTO satislar (musteri_id, urun_id, adet, toplam_fiyat, tarih) VALUES (@mid, @uid, @adt, @tf, @trh)";
                MySqlCommand komut = new MySqlCommand(sorgu, baglanti);

                komut.Parameters.AddWithValue("@mid", entity.MusteriId);
                komut.Parameters.AddWithValue("@uid", entity.UrunId);
                komut.Parameters.AddWithValue("@adt", entity.Adet);
                komut.Parameters.AddWithValue("@tf", entity.ToplamFiyat);
                komut.Parameters.AddWithValue("@trh", entity.Tarih);

                komut.ExecuteNonQuery();
            }
        }
    }
}