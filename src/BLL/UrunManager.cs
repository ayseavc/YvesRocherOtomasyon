using System;
using System.Collections.Generic;
using StokTakipFinal.DAL;
using StokTakipFinal.Domain;

namespace StokTakipFinal.BLL
{
    public class UrunManager
    {
        UrunDal _urunDal = new UrunDal();

        public List<Urun> Listele()
        {
            return _urunDal.HepsiniGetir();
        }

        public void Ekle(Urun u)
        {
            if (string.IsNullOrEmpty(u.UrunAdi))
            {
                throw new Exception("Ürün adı boş bırakılamaz!");
            }

            if (u.Fiyat < 0)
            {
                throw new Exception("Satış fiyatı 0'dan küçük olamaz!");
            }

            if (u.Stok < 0)
            {
                throw new Exception("Stok adedi 0'dan küçük olamaz!");
            }

            _urunDal.Ekle(u);
        }

        public void Guncelle(Urun u)
        {
            if (string.IsNullOrEmpty(u.UrunAdi))
            {
                throw new Exception("Ürün adı boş bırakılamaz!");
            }

            if (u.Fiyat < 0)
            {
                throw new Exception("Fiyat 0'dan küçük olamaz!");
            }

            _urunDal.Guncelle(u);
        }

        public void Sil(int id)
        {
            _urunDal.Sil(id);
        }

        public void StokDus(int id, int adet)
        {
            _urunDal.StokDus(id, adet);
        }
    }
}