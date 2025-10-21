using System;
using SOLID_LSP.BirdExample;
using SOLID_LSP.RectangleExample;
using SOLID_LSP.CollectionExample;
using SOLID_LSP.AccountExample;

namespace SOLID_LSP
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("============================================");
            Console.WriteLine("SOLID - Liskov Substitution Principle (LSP)");
            Console.WriteLine("Subtypes Must Be Substitutable for Base Types");
            Console.WriteLine("============================================");

            Console.WriteLine("\n\n=== Example 1: The Bird Problem ===");
            BirdDemo.RunBadExample();
            BirdDemo.RunGoodExample();

            Console.WriteLine("\n\n=== Example 2: Rectangle/Square Problem ===");
            RectangleDemo.RunBadExample();
            RectangleDemo.RunGoodExample();

            Console.WriteLine("\n\n=== Example 3: ReadOnly Collection Trap ===");
            CollectionDemo.RunBadExample();
            CollectionDemo.RunGoodExample();

            Console.WriteLine("\n\n=== Example 4: Account Withdrawal Problem ===");
            AccountDemo.RunBadExample();
            AccountDemo.RunGoodExample();

            Console.WriteLine("\n\n============================================");
            Console.WriteLine("LSP Summary:");
            Console.WriteLine("============================================");
            Console.WriteLine("✓ Subtypes must honor base type contracts");
            Console.WriteLine("✓ No unexpected exceptions in overrides");
            Console.WriteLine("✓ Behavioral substitution, not just structural");
            Console.WriteLine("✓ Use composition when inheritance doesn't fit");
            Console.WriteLine("✓ Check behavior at design time, not runtime");
            Console.WriteLine("============================================\n");
        }
    }
}
