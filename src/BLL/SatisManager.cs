using System;
using System.Collections.Generic;
using System.Linq; 
using StokTakipFinal.DAL;
using StokTakipFinal.Domain;

namespace StokTakipFinal.BLL
{
    public class SatisManager
    {
        SatisDal _satisDal = new SatisDal();
        UrunManager _urunManager = new UrunManager();

        public List<Satis> Listele()
        {
            return _satisDal.HepsiniGetir();
        }

        public void SatisYap(Satis satis)
        {
            if (satis == null)
            {
                throw new Exception("Satış bilgileri eksik!");
            }

            var tumUrunler = _urunManager.Listele();
            var satilanUrun = tumUrunler.Find(u => u.Id == satis.UrunId);

            if (satilanUrun == null)
            {
                throw new Exception("Satılmaya çalışılan ürün sistemde bulunamadı!");
            }

            if (satilanUrun.Stok < satis.Adet)
            {
                throw new Exception($"Yetersiz Stok! Mevcut stok: {satilanUrun.Stok}, Satılmak istenen: {satis.Adet}");
            }

            _satisDal.Ekle(satis);

            _urunManager.StokDus(satis.UrunId, satis.Adet);
        }
    }
}