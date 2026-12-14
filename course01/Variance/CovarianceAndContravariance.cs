using System;
using course01.Constraints;

namespace course01.Variance
{
    public interface IProducer<out T>
    {
        T Produce();
    }

    public class DogProducer : IProducer<Dog>
    {
        public Dog Produce() => new Dog("Buddy");
    }

    public interface IConsumer<in T>
    {
        void Consume(T item);
    }

    public class AnimalConsumer : IConsumer<Animal>
    {
        public void Consume(Animal item) => Console.WriteLine(item.Name);
    }
}