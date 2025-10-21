using System;
using System.Collections.Generic;

namespace SOLID_LSP.CollectionExample
{
    // ❌ BAD: Violates LSP - ReadOnlyCollection throws exceptions
    namespace BadExample
    {
        public class ProductCollection
        {
            protected List<string> _products = new();

            public virtual void Add(string product)
            {
                _products.Add(product);
                Console.WriteLine($"  → Added: {product}");
            }

            public virtual void Remove(string product)
            {
                _products.Remove(product);
                Console.WriteLine($"  → Removed: {product}");
            }

            public int Count => _products.Count;

            public void Display()
            {
                Console.WriteLine($"  Products ({Count}):");
                foreach (var product in _products)
                {
                    Console.WriteLine($"    - {product}");
                }
            }
        }

        // LSP VIOLATION: Throws exceptions for methods it can't support
        public class ReadOnlyProductCollection : ProductCollection
        {
            public override void Add(string product)
            {
                throw new InvalidOperationException("Collection is read-only!");
            }

            public override void Remove(string product)
            {
                throw new InvalidOperationException("Collection is read-only!");
            }
        }
    }

    // ✅ GOOD: Respects LSP - Separate read/write interfaces
    namespace GoodExample
    {
        public interface IReadOnlyProductCollection
        {
            int Count { get; }
            string GetProduct(int index);
            void Display();
        }

        public interface IProductCollection : IReadOnlyProductCollection
        {
            void Add(string product);
            void Remove(string product);
        }

        public class ProductCollection : IProductCollection
        {
            private readonly List<string> _products = new();

            public void Add(string product)
            {
                _products.Add(product);
                Console.WriteLine($"  → Added: {product}");
            }

            public void Remove(string product)
            {
                _products.Remove(product);
                Console.WriteLine($"  → Removed: {product}");
            }

            public int Count => _products.Count;

            public string GetProduct(int index) => _products[index];

            public void Display()
            {
                Console.WriteLine($"  Products ({Count}):");
                foreach (var product in _products)
                {
                    Console.WriteLine($"    - {product}");
                }
            }
        }

        public class ReadOnlyProductCollection : IReadOnlyProductCollection
        {
            private readonly List<string> _products;

            public ReadOnlyProductCollection(List<string> products)
            {
                _products = new List<string>(products); // Create copy
            }

            public int Count => _products.Count;

            public string GetProduct(int index) => _products[index];

            public void Display()
            {
                Console.WriteLine($"  Read-Only Products ({Count}):");
                foreach (var product in _products)
                {
                    Console.WriteLine($"    - {product}");
                }
            }
        }
    }

    public static class CollectionDemo
    {
        public static void RunBadExample()
        {
            Console.WriteLine("\n❌ BAD Example - LSP Violation:");

            try
            {
                BadExample.ProductCollection collection = new BadExample.ReadOnlyProductCollection();
                collection.Add("Laptop"); // Will throw exception!
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($"  ❌ ERROR: {ex.Message}");
            }

            Console.WriteLine("\n⚠️  Problem: Code expecting ProductCollection crashes with ReadOnlyProductCollection!");
        }

        public static void RunGoodExample()
        {
            Console.WriteLine("\n✅ GOOD Example - LSP Respected:");

            // Create writable collection
            var writableCollection = new GoodExample.ProductCollection();
            writableCollection.Add("Laptop");
            writableCollection.Add("Mouse");
            writableCollection.Add("Keyboard");

            Console.WriteLine("\nWritable collection:");
            writableCollection.Display();

            // Create read-only collection from writable one
            var products = new List<string> { "Monitor", "Webcam", "Headset" };
            GoodExample.IReadOnlyProductCollection readOnlyCollection = 
                new GoodExample.ReadOnlyProductCollection(products);

            Console.WriteLine("\nRead-only collection:");
            readOnlyCollection.Display();

            Console.WriteLine("\n✓ No exceptions! Read-only collection doesn't expose Add/Remove methods.");
        }
    }
}
