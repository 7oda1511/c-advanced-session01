using System;
using System.Linq;
using course01.Constraints;
using course01.Generics;
using course01.Interfaces;

namespace course01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1 - Generic Class & Why Generics
            /*
            A generic class takes one or more type parameters (like <T>) that get filled in
            when creating an instance instead of locking the class to a single type up front.
            Reasons to use generics:
            - Type safety: catches wrong types at compile time rather than failing at runtime.
            - Code reuse: avoids writing duplicate classes or methods for every data type.
            - Performance: skips boxing/unboxing on value types and avoids extra type casts.
            */
            #endregion

            #region Q2 - Container<T>
            var container = new Container<int>();
            container.Add(10);
            container.Add(20);
            Console.WriteLine(container.Get(0));
            #endregion

            #region Q3 - Pair<TKey, TValue>
            /*
            Multiple type parameters let a type or method accept more than one type argument
            separated by commas, such as <TKey, TValue> when pairing two related values.
            */
            var pair = new Pair<int, string>(1, "ItemOne");
            Console.WriteLine($"{pair.Key}: {pair.Value}");
            #endregion

            #region Q4 - Swap<T>
            /*
            A generic method declares its own type parameter list on the method itself,
            even if the enclosing class is not generic.
            */
            int x = 10, y = 25;
            GenericMethods.Swap(ref x, ref y);
            Console.WriteLine($"x={x}, y={y}");
            #endregion

            #region Q5 - FindMax<T>
            Console.WriteLine($"Max={GenericMethods.FindMax(x, y)}");
            #endregion

            #region Q6 - IRepository<T>
            /*
            A generic interface defines a contract parameterized by <T> so implementing
            types can enforce consistent operations across different entities.
            */
            IRepository<Product> repo = new ProductRepository();
            repo.Add(new Product { Id = 1, Name = "Keyboard" });
            Console.WriteLine($"Count={repo.GetAll().Count()}");
            #endregion

            #region Q7 - Struct Constraint
            /*
            'where T : struct' restricts T to non-nullable value types (excluding Nullable<T>).
            */
            var structBox = new StructContainer<int> { Value = 100 };
            Console.WriteLine($"Q7 Struct: {structBox.Value}");
            #endregion

            #region Q8 - Class Constraint
            /*
            'where T : class' restricts T to reference types.
            */
            var classBox = new ClassContainer<Animal> { Item = new Animal("Leo") };
            Console.WriteLine($"Q8 Class: {classBox.Item?.Name}");
            #endregion

            #region Q9 - new() Constraint
            /*
            'where T : new()' requires T to have a public parameterless constructor so 'new T()' can be called.
            */
            var factory = new Factory<Order>();
            var order = factory.Create();
            Console.WriteLine($"Q9 new(): OrderId={order.Id}");
            #endregion

            #region Q10 - Interface Constraint
            /*
            'where T : IInterface' requires T to implement that interface so its members can be called.
            */
            var printer = new Printer<Invoice>();
            printer.PrintItem(new Invoice { Code = "INV-01" });
            #endregion

            #region Q11 - Base Class Constraint
            /*
            'where T : BaseClass' requires T to be BaseClass or a type derived from it.
            */
            PrintAnimalName(new Dog("Rex"));
            #endregion

            #region Q12 - Multiple Constraints
            /*
            Multiple constraints on one type parameter are separated by commas (with 'new()' last),
            and extra 'where' clauses are added for each additional type parameter.
            */
            var service = new Service<Customer>();
            var customer = service.Build();
            Console.WriteLine($"Q12 Multiple: Active={customer.Active}");
            #endregion

            Console.ReadKey();
        }

        static void PrintAnimalName<T>(T animal) where T : Animal
        {
            Console.WriteLine($"Q11 BaseClass: {animal.Name}");
        }
    }
}