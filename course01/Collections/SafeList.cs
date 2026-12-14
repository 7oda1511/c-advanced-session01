using System.Collections.Generic;

namespace course01.Collections
{
    public class SafeList<T>
    {
        private readonly List<T> _items = new();

        public int Count => _items.Count;

        public void Add(T item) => _items.Add(item);

        public T? Get(int index)
        {
            if (index < 0 || index >= _items.Count)
                return default;

            return _items[index];
        }
    }
}