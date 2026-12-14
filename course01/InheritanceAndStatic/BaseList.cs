using System.Collections.Generic;

namespace course01.InheritanceAndStatic
{
    public class BaseList<T>
    {
        protected readonly List<T> Items = new();

        public int Count => Items.Count;

        public void Add(T item) => Items.Add(item);
    }
}