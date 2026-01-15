using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using StokTakipFinal.Domain;

namespace StokTakipFinal.DAL
{
    public class UrunDal : IRepository<Urun>
    {
        public List<Urun> HepsiniGetir()
        {
            List<Urun> urunler = new List<Urun>();
            using (MySqlConnection baglanti = new MySqlConnection(Baglanti.Adres))
            {
                baglanti.Open();
                string sorgu = "SELECT * FROM urunler";
                MySqlCommand komut = new MySqlCommand(sorgu, baglanti);
                MySqlDataReader okuyucu = komut.ExecuteReader();

                while (okuyucu.Read())
                {
                    Urun u = new Urun();
                    u.Id = Convert.ToInt32(okuyucu["id"]);
                    u.UrunAdi = okuyucu["urun_adi"].ToString();
                    u.Fiyat = Convert.ToDecimal(okuyucu["fiyat"]);
                    u.Stok = Convert.ToInt32(okuyucu["stok"]);

                    if (okuyucu["alis_fiyati"] != DBNull.Value)
                    {
                        u.AlisFiyati = Convert.ToDecimal(okuyucu["alis_fiyati"]);
                    }

                    urunler.Add(u);
                }
            }
            return urunler;
        }

        public void Ekle(Urun entity)
        {
            using (MySqlConnection baglanti = new MySqlConnection(Baglanti.Adres))
            {
                baglanti.Open();
                string sorgu = "INSERT INTO urunler (urun_adi, fiyat, stok, alis_fiyati) VALUES (@ad, @fiyat, @stok, @alis)";
                MySqlCommand komut = new MySqlCommand(sorgu, baglanti);

                komut.Parameters.AddWithValue("@ad", entity.UrunAdi);
                komut.Parameters.AddWithValue("@fiyat", entity.Fiyat);
                komut.Parameters.AddWithValue("@stok", entity.Stok);
                komut.Parameters.AddWithValue("@alis", entity.AlisFiyati);

                komut.ExecuteNonQuery();
            }
        }

        public void Guncelle(Urun entity)
        {
            using (MySqlConnection baglanti = new MySqlConnection(Baglanti.Adres))
            {
                baglanti.Open();
                string sorgu = "UPDATE urunler SET urun_adi=@ad, fiyat=@fiyat, stok=@stok, alis_fiyati=@alis WHERE id=@id";
                MySqlCommand komut = new MySqlCommand(sorgu, baglanti);

                komut.Parameters.AddWithValue("@ad", entity.UrunAdi);
                komut.Parameters.AddWithValue("@fiyat", entity.Fiyat);
                komut.Parameters.AddWithValue("@stok", entity.Stok);
                komut.Parameters.AddWithValue("@alis", entity.AlisFiyati);
                komut.Parameters.AddWithValue("@id", entity.Id);

                komut.ExecuteNonQuery();
            }
        }

        public void Sil(int id)
        {
            using (MySqlConnection baglanti = new MySqlConnection(Baglanti.Adres))
            {
                baglanti.Open();
                MySqlCommand komut = new MySqlCommand("DELETE FROM urunler WHERE id=@id", baglanti);
                komut.Parameters.AddWithValue("@id", id);
                komut.ExecuteNonQuery();
            }
        }

        public void StokDus(int urunId, int satilanAdet)
        {
            using (MySqlConnection baglanti = new MySqlConnection(Baglanti.Adres))
            {
                baglanti.Open();
                string sorgu = "UPDATE urunler SET stok = stok - @adet WHERE id = @id";
                MySqlCommand komut = new MySqlCommand(sorgu, baglanti);

                komut.Parameters.AddWithValue("@adet", satilanAdet);
                komut.Parameters.AddWithValue("@id", urunId);

                komut.ExecuteNonQuery();
            }
        }
    }
}