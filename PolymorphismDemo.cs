using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace csh_code_review_debug_demo
{
    /// <summary>
    /// Polymorphism – demonstrates method overriding, hiding, dynamic dispatch, and
    /// operator overloading—with intentional bugs for debugging practice.
    ///
    /// Topics: virtual/override, new (method hiding), up‑casting polymorphism, operator+
    ///
    /// Bug markers:
    /// - BUG: Intentional error or bug
    /// - TODO: Steps to fix bug
    /// - HINT: Debugging guidance
    /// - FIX: Expected solution approach
    /// 
    /// DEBUGGING TIPS:
    /// - Inspect object.GetType() and dynamic dispatch in call site
    /// - Watch value of Vector before/after using operator; test both cases
    /// </summary>

    internal class PolymorphismDemo
    {
        public static void Run()
        {
            MethodHidingExample();
            OperatorOverloadingExample();
        }

        private static void MethodHidingExample()
        {
            // "new" hides base method but does NOT override at runtime
            BaseAnimal baseAsHiding = new DogHiding();
            Console.WriteLine($"Expect hidden – got: {baseAsHiding.Speak()}");
            // BUG: Hide vs override confusion – expected "Dog barks (hidden?)"
            // TODO: Change printf expectation or change to override
            // HINT: Cast to DogHiding to see hiding; use override to get polymorphism
            // FIX: Add virtual/override instead of new in derived type

            BaseAnimal baseAsOverride = new DogOverride();
            Console.WriteLine($"With override – got: {baseAsOverride.Speak()}");
            // SAFE: override ensures correct runtime dispatch
        }

        private static void OperatorOverloadingExample()
        {
            var v1 = new SimpleVector(3, 4);
            var v2 = new SimpleVector(1, 2);
            var result = v1 + v2;
            Console.WriteLine($"Wrong sum: {result}");
            // BUG: operator+ implementing subtraction
            // TODO: Swap '-' to '+'
            // HINT: Step into operator + in debugger and observe wrong sign
            // FIX: return new SimpleVector(a.X + b.X, a.Y + b.Y)
        }

        private abstract class BaseAnimal
        {
            public virtual string Speak() => "Animal speaks";
        }

        private class DogHiding : BaseAnimal
        {
            public new string Speak() => "Dog barks (hidden)"; // hides instead of overriding
        }

        private class DogOverride : BaseAnimal
        {
            public override string Speak() => "Dog barks (override)";
        }

        private class SimpleVector
        {
            public int X { get; }
            public int Y { get; }

            public SimpleVector(int x, int y)
            {
                X = x;
                Y = y;
            }

            public static SimpleVector operator +(SimpleVector a, SimpleVector b)
            {
                // BUG: implemented subtraction instead of correct addition
                return new SimpleVector(a.X - b.X, a.Y - b.Y);
            }

            public override string ToString() => $"({X}, {Y})";
        }
    }
}
