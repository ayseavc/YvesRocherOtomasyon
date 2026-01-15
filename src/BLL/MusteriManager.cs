using System;
using System.Collections.Generic;
using StokTakipFinal.DAL;
using StokTakipFinal.Domain;

namespace StokTakipFinal.BLL
{
    public class MusteriManager
    {
        MusteriDal _musteriDal = new MusteriDal();

        public List<Musteri> Listele()
        {
            return _musteriDal.HepsiniGetir();
        }

        public void Ekle(Musteri m)
        {
            if (string.IsNullOrEmpty(m.AdSoyad))
            {
                throw new Exception("Müşteri adı boş olamaz!");
            }

            if (string.IsNullOrEmpty(m.Telefon))
            {
                throw new Exception("Müşteri telefon numarası girilmelidir.");
            }

            _musteriDal.Ekle(m);
        }

        public void Guncelle(Musteri m)
        {
            if (string.IsNullOrEmpty(m.AdSoyad))
            {
                throw new Exception("Müşteri adı boş olamaz!");
            }

            _musteriDal.Guncelle(m);
        }

        public void Sil(int id)
        {
            _musteriDal.Sil(id);
        }
    }
}