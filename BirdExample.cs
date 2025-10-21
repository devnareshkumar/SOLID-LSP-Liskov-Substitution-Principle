using System;

namespace SOLID_LSP.BirdExample
{
    // ❌ BAD: Violates LSP - Penguin can't fly but inherits from Bird
    namespace BadExample
    {
        public class Bird
        {
            public virtual void Fly()
            {
                Console.WriteLine("  → Bird is flying in the sky");
            }
        }

        public class Sparrow : Bird
        {
            public override void Fly()
            {
                Console.WriteLine("  → Sparrow is flying gracefully");
            }
        }

        public class Eagle : Bird
        {
            public override void Fly()
            {
                Console.WriteLine("  → Eagle is soaring high");
            }
        }

        // LSP VIOLATION: Penguin can't fly but is forced to implement Fly()
        public class Penguin : Bird
        {
            public override void Fly()
            {
                throw new NotSupportedException("Penguins can't fly!");
            }
        }
    }

    // ✅ GOOD: Respects LSP - Proper hierarchy separation
    namespace GoodExample
    {
        public abstract class Bird
        {
            public abstract void Move();
            public string Name { get; set; } = "";
        }

        // Separate hierarchy for birds that can fly
        public abstract class FlyingBird : Bird
        {
            public override void Move()
            {
                Fly();
            }

            public abstract void Fly();
        }

        public class Sparrow : FlyingBird
        {
            public Sparrow() { Name = "Sparrow"; }

            public override void Fly()
            {
                Console.WriteLine($"  → {Name} is flying gracefully");
            }
        }

        public class Eagle : FlyingBird
        {
            public Eagle() { Name = "Eagle"; }

            public override void Fly()
            {
                Console.WriteLine($"  → {Name} is soaring high");
            }
        }

        // Penguin doesn't inherit from FlyingBird
        public class Penguin : Bird
        {
            public Penguin() { Name = "Penguin"; }

            public override void Move()
            {
                Swim();
            }

            public void Swim()
            {
                Console.WriteLine($"  → {Name} is swimming swiftly");
            }
        }

        public class Ostrich : Bird
        {
            public Ostrich() { Name = "Ostrich"; }

            public override void Move()
            {
                Run();
            }

            public void Run()
            {
                Console.WriteLine($"  → {Name} is running fast");
            }
        }
    }

    public static class BirdDemo
    {
        public static void RunBadExample()
        {
            Console.WriteLine("\n❌ BAD Example - LSP Violation:");
            Console.WriteLine("Trying to make all birds fly...");

            var birds = new BadExample.Bird[]
            {
                new BadExample.Sparrow(),
                new BadExample.Eagle(),
                new BadExample.Penguin() // This will break!
            };

            foreach (var bird in birds)
            {
                try
                {
                    bird.Fly();
                }
                catch (NotSupportedException ex)
                {
                    Console.WriteLine($"  ❌ ERROR: {ex.Message}");
                }
            }

            Console.WriteLine("\n⚠️  Problem: Code expecting a Bird crashes with Penguin!");
        }

        public static void RunGoodExample()
        {
            Console.WriteLine("\n✅ GOOD Example - LSP Respected:");
            Console.WriteLine("Birds move according to their nature:");

            var flyingBirds = new GoodExample.FlyingBird[]
            {
                new GoodExample.Sparrow(),
                new GoodExample.Eagle()
            };

            Console.WriteLine("\nFlying birds:");
            foreach (var bird in flyingBirds)
            {
                bird.Fly();
            }

            var allBirds = new GoodExample.Bird[]
            {
                new GoodExample.Sparrow(),
                new GoodExample.Eagle(),
                new GoodExample.Penguin(),
                new GoodExample.Ostrich()
            };

            Console.WriteLine("\nAll birds moving:");
            foreach (var bird in allBirds)
            {
                bird.Move();
            }

            Console.WriteLine("\n✓ No exceptions! Each bird moves appropriately.");
        }
    }
}
