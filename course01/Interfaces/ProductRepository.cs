using System.Collections.Generic;
using System.Linq;

namespace course01.Interfaces
{
    public class ProductRepository : IRepository<Product>
    {
        private readonly List<Product> _items = new();

        public void Add(Product entity) => _items.Add(entity);

        public void Update(Product entity)
        {
            var existing = GetById(entity.Id);
            if (existing is not null)
                existing.Name = entity.Name;
        }

        public void Delete(Product entity) => _items.Remove(entity);

        public Product? GetById(int id) => _items.FirstOrDefault(x => x.Id == id);

        public IEnumerable<Product> GetAll() => _items;
    }
}