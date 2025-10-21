using System;

namespace SOLID_LSP.RectangleExample
{
    // ❌ BAD: Violates LSP - Square breaks Rectangle's contract
    namespace BadExample
    {
        public class Rectangle
        {
            public virtual int Width { get; set; }
            public virtual int Height { get; set; }

            public int CalculateArea()
            {
                return Width * Height;
            }
        }

        // LSP VIOLATION: Square changes the behavior of width/height setters
        public class Square : Rectangle
        {
            private int _side;

            public override int Width
            {
                get => _side;
                set => _side = value; // Also changes height!
            }

            public override int Height
            {
                get => _side;
                set => _side = value; // Also changes width!
            }
        }
    }

    // ✅ GOOD: Respects LSP - Separate shape implementations
    namespace GoodExample
    {
        public interface IShape
        {
            int CalculateArea();
            string GetShapeName();
        }

        public class Rectangle : IShape
        {
            public int Width { get; set; }
            public int Height { get; set; }

            public int CalculateArea()
            {
                return Width * Height;
            }

            public string GetShapeName() => $"Rectangle ({Width}x{Height})";
        }

        public class Square : IShape
        {
            public int Side { get; set; }

            public int CalculateArea()
            {
                return Side * Side;
            }

            public string GetShapeName() => $"Square ({Side}x{Side})";
        }
    }

    public static class RectangleDemo
    {
        public static void RunBadExample()
        {
            Console.WriteLine("\n❌ BAD Example - LSP Violation:");
            Console.WriteLine("Testing Rectangle with width and height...");

            TestRectangleBehavior(new BadExample.Rectangle());
            TestRectangleBehavior(new BadExample.Square());

            Console.WriteLine("\n⚠️  Problem: Square breaks the expectation that width and height are independent!");
        }

        private static void TestRectangleBehavior(BadExample.Rectangle rect)
        {
            rect.Width = 5;
            rect.Height = 10;

            var shapeName = rect is BadExample.Square ? "Square" : "Rectangle";
            Console.WriteLine($"\n  Testing {shapeName}:");
            Console.WriteLine($"    Set Width = 5, Height = 10");
            Console.WriteLine($"    Expected area: 50");
            Console.WriteLine($"    Actual area: {rect.CalculateArea()}");

            if (rect.CalculateArea() != 50)
            {
                Console.WriteLine($"    ❌ FAILED! Got {rect.CalculateArea()} instead of 50");
            }
            else
            {
                Console.WriteLine($"    ✓ Passed");
            }
        }

        public static void RunGoodExample()
        {
            Console.WriteLine("\n✅ GOOD Example - LSP Respected:");
            Console.WriteLine("Each shape has its own behavior:");

            var shapes = new GoodExample.IShape[]
            {
                new GoodExample.Rectangle { Width = 5, Height = 10 },
                new GoodExample.Square { Side = 7 }
            };

            foreach (var shape in shapes)
            {
                Console.WriteLine($"\n  {shape.GetShapeName()}");
                Console.WriteLine($"    Area: {shape.CalculateArea()}");
            }

            Console.WriteLine("\n✓ No unexpected behavior! Each shape works correctly.");
        }
    }
}
