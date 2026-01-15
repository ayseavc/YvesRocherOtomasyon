using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using StokTakipFinal.Domain;

namespace StokTakipFinal.DAL
{
    public class MusteriDal : IRepository<Musteri>
    {
        public List<Musteri> HepsiniGetir()
        {
            List<Musteri> liste = new List<Musteri>();
            using (MySqlConnection baglanti = new MySqlConnection(Baglanti.Adres))
            {
                baglanti.Open();
                string sorgu = "SELECT * FROM musteriler";
                MySqlCommand komut = new MySqlCommand(sorgu, baglanti);
                MySqlDataReader okuyucu = komut.ExecuteReader();

                while (okuyucu.Read())
                {
                    Musteri m = new Musteri();
                    m.Id = Convert.ToInt32(okuyucu["id"]);
                    m.AdSoyad = okuyucu["ad_soyad"].ToString();
                    m.Telefon = okuyucu["telefon"].ToString();
                    m.Adres = okuyucu["adres"].ToString();

                    // 'tur' alanı boş (null) gelebilir mi? Kontrolü:
                    if (okuyucu["musteri_turu"] != DBNull.Value)
                    {
                        m.Tur = okuyucu["musteri_turu"].ToString();
                    }

                    liste.Add(m);
                }
            }
            return liste;
        }

        public void Ekle(Musteri entity)
        {
            using (MySqlConnection baglanti = new MySqlConnection(Baglanti.Adres))
            {
                baglanti.Open();
                string sorgu = "INSERT INTO musteriler (ad_soyad, telefon, adres, musteri_turu) VALUES (@p1, @p2, @p3, @p4)";

                MySqlCommand komut = new MySqlCommand(sorgu, baglanti);
                komut.Parameters.AddWithValue("@p1", entity.AdSoyad);
                komut.Parameters.AddWithValue("@p2", entity.Telefon);
                komut.Parameters.AddWithValue("@p3", entity.Adres);
                komut.Parameters.AddWithValue("@p4", string.IsNullOrEmpty(entity.Tur) ? "Perakende" : entity.Tur);

                komut.ExecuteNonQuery();
            }
        }

        public void Guncelle(Musteri entity)
        {
            using (MySqlConnection baglanti = new MySqlConnection(Baglanti.Adres))
            {
                baglanti.Open();
                string sorgu = "UPDATE musteriler SET ad_soyad=@p1, telefon=@p2, adres=@p3, musteri_turu=@p4 WHERE id=@p5";

                MySqlCommand komut = new MySqlCommand(sorgu, baglanti);
                komut.Parameters.AddWithValue("@p1", entity.AdSoyad);
                komut.Parameters.AddWithValue("@p2", entity.Telefon);
                komut.Parameters.AddWithValue("@p3", entity.Adres);
                komut.Parameters.AddWithValue("@p4", string.IsNullOrEmpty(entity.Tur) ? "Perakende" : entity.Tur);
                komut.Parameters.AddWithValue("@p5", entity.Id); 

                komut.ExecuteNonQuery();
            }
        }

        public void Sil(int id)
        {
            using (MySqlConnection baglanti = new MySqlConnection(Baglanti.Adres))
            {
                baglanti.Open();
                MySqlCommand komut = new MySqlCommand("DELETE FROM musteriler WHERE id=@id", baglanti);
                komut.Parameters.AddWithValue("@id", id);
                komut.ExecuteNonQuery();
            }
        }
    }
}