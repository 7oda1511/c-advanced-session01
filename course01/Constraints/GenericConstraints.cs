using System;

namespace course01.Constraints
{
    public class StructContainer<T> where T : struct
    {
        public T Value { get; set; }
    }

    public class ClassContainer<T> where T : class
    {
        public T? Item { get; set; }
    }

    public class Order
    {
        public int Id { get; set; } = 1;
    }

    public class Factory<T> where T : new()
    {
        public T Create() => new T();
    }

    public interface IPrintable
    {
        void Print();
    }

    public class Invoice : IPrintable
    {
        public string Code { get; set; } = string.Empty;
        public void Print() => Console.WriteLine(Code);
    }

    public class Printer<T> where T : IPrintable
    {
        public void PrintItem(T item) => item.Print();
    }

    public class Animal
    {
        public string Name { get; set; }
        public Animal(string name) => Name = name;
    }

    public class Dog : Animal
    {
        public Dog(string name) : base(name) { }
    }

    public interface IActivatable
    {
        bool Active { get; set; }
    }

    public class Customer : IActivatable
    {
        public bool Active { get; set; }
    }

    public class Service<T> where T : class, IActivatable, new()
    {
        public T Build()
        {
            var item = new T();
            item.Active = true;
            return item;
        }
    }
}