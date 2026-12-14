using System;
using System.Linq;
using course01.Caching;
using course01.Collections;
using course01.Constraints;
using course01.Generics;
using course01.InheritanceAndStatic;
using course01.Interfaces;
using course01.Variance;

namespace course01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Theoretical Notes - Generics, Constraints, Variance & Inheritance
            /*
            Q1 - Generic Class & Why Generics:
            - A generic class defines type parameters (e.g., <T>) replaced by concrete types at instantiation.
            - Why use generics:
              1. Type safety: catches invalid types at compile time instead of runtime.
              2. Code reusability: write logic once and reuse it across different types.
              3. Performance: avoids boxing/unboxing on value types and extra casts on reference types.

            Q3 - Multiple Type Parameters:
            - Allows a class, struct, interface, or method to accept more than one type parameter (e.g., <TKey, TValue>).

            Q4 - Generic Method:
            - A method that declares its own type parameters independent of the containing class.

            Q6 - Generic Interface:
            - Defines a type-parameterized contract implemented by concrete classes or structs.

            Q7 - Q12 - Generic Constraints:
            - where T : struct -> Non-nullable value type (excluding Nullable<T>).
            - where T : class -> Reference type.
            - where T : new() -> Must have a public parameterless constructor (placed last in constraint list).
            - where T : IInterface -> Must implement the specified interface.
            - where T : BaseClass -> Must inherit from or be the specified base class.
            - Multiple constraints -> Separate with commas for a single type parameter; repeat 'where' for additional type parameters.

            Q13 - 'default' Keyword:
            - Returns the default value of type T: null for reference/nullable types, 0 for numeric types,
              false for bool, or zero-initialized members for structs.

            Q15 - Covariance ('out'):
            - Allows assigning a more derived type to a less derived type (e.g., Dog -> Animal).
            - 'out' restricts T to output/return positions only.

            Q16 - Contravariance ('in'):
            - Allows assigning a less derived type to a more derived type (e.g., Animal -> Dog).
            - 'in' restricts T to input/parameter positions only.

            Q17 - Covariance vs Contravariance:
            - Covariance ('out'): Derived -> Base, return/output position (e.g., IProducer<out T>).
            - Contravariance ('in'): Base -> Derived, input/parameter position (e.g., IConsumer<in T>).

            Q18 - Static Members in Generic Types:
            - Each closed generic type (e.g., Counter<int>, Counter<string>) gets its own separate static fields and static constructor.

            Q19 - Inheriting from a Generic Class:
            - Can close the type argument (class IntList : BaseList<int>), forward T (class GenericList<T> : BaseList<T>),
              or introduce additional type parameters.
            */
            #endregion

            #region Q2 - Container<T>
            var container = new Container<int>();
            container.Add(10);
            container.Add(20);
            Console.WriteLine(container.Get(0));
            #endregion

            #region Q3 - Pair<TKey, TValue>
            var pair = new Pair<int, string>(1, "ItemOne");
            Console.WriteLine($"{pair.Key}: {pair.Value}");
            #endregion

            #region Q4 & Q5 - Swap<T> & FindMax<T>
            int x = 10, y = 25;
            GenericMethods.Swap(ref x, ref y);
            Console.WriteLine($"x={x}, y={y}");
            Console.WriteLine($"Max={GenericMethods.FindMax(x, y)}");
            #endregion

            #region Q6 - IRepository<T>
            IRepository<Product> repo = new ProductRepository();
            repo.Add(new Product { Id = 1, Name = "Keyboard" });
            Console.WriteLine($"Count={repo.GetAll().Count()}");
            #endregion

            #region Q7 - Q12 - Constraints
            var structBox = new StructContainer<int> { Value = 100 };
            var classBox = new ClassContainer<Animal> { Item = new Animal("Leo") };
            var factory = new Factory<Order>();
            var order = factory.Create();
            var printer = new Printer<Invoice>();
            printer.PrintItem(new Invoice { Code = "INV-01" });
            PrintAnimalName(new Dog("Rex"));
            var service = new Service<Customer>();
            var customer = service.Build();
            Console.WriteLine($"{structBox.Value}, {classBox.Item?.Name}, {order.Id}, {customer.Active}");
            #endregion

            #region Q13 & Q14 - default & SafeList<T>
            var safeList = new SafeList<string>();
            safeList.Add("A");
            Console.WriteLine(safeList.Get(0) ?? "default");
            Console.WriteLine(safeList.Get(99) ?? "default");
            #endregion

            #region Q15 - Q17 - Covariance & Contravariance
            IProducer<Dog> dogProducer = new DogProducer();
            IProducer<Animal> animalProducer = dogProducer;
            Console.WriteLine(animalProducer.Produce().Name);

            IConsumer<Animal> animalConsumer = new AnimalConsumer();
            IConsumer<Dog> dogConsumer = animalConsumer;
            dogConsumer.Consume(new Dog("Max"));
            #endregion

            #region Q18 & Q19 - Static Members & Generic Inheritance
            Counter<int>.Count = 5;
            Counter<string>.Count = 10;
            Console.WriteLine($"int={Counter<int>.Count}, string={Counter<string>.Count}");

            var numbers = new IntList();
            numbers.Add(7);
            Console.WriteLine($"IntList count={numbers.Count}");
            #endregion

            #region Q20 - Cache<TKey, TValue>
            var cache = new Cache<string, string>();
            cache.Add("key1", "value1", TimeSpan.FromSeconds(10));
            Console.WriteLine($"Contains={cache.Contains("key1")}, Get={cache.Get("key1")}");
            cache.Remove("key1");
            #endregion
        }

        static void PrintAnimalName<T>(T animal) where T : Animal
        {
            Console.WriteLine(animal.Name);
        }
    }
}