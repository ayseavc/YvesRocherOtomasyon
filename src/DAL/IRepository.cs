using System.Collections.Generic;

namespace StokTakipFinal.DAL
{
    public interface IRepository<T>
    {
        List<T> HepsiniGetir();
        void Ekle(T entity);
        void Guncelle(T entity);
        void Sil(int id);
    }
}