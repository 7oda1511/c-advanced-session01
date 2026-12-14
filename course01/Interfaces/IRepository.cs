using System.Collections.Generic;

namespace course01.Interfaces
{
    public interface IRepository<T>
    {
        void Add(T entity);
        void Update(T entity);
        void Delete(T entity);
        T? GetById(int id);
        IEnumerable<T> GetAll();
    }
}