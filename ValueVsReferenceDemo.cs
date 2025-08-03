using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace csh_code_review_debug_demo
{
    /// <summary>
    /// ValueVsReferenceDemo – demonstrates value vs reference type behavior
    ///
    /// Topics: struct copy semantics, modifying value types vs reference types, boxing/unboxing,
    ///          InvalidCastException, performance overhead of boxing
    ///
    /// Bug markers:
    /// – BUG: Intentional error or bug
    /// – TODO: Steps to fix bug
    /// – HINT: Debugging guidance
    /// – FIX: Expected solution approach
    ///
    /// DEBUGGING TIPS:
    /// – Set a breakpoint and inspect in Watch and Locals: observe that struct copies don’t alias,
    ///   reference types share the same object, and boxed values are on the heap.
    /// – Step into methods to see parameter-by-value passing of structs (copied), versus reference types.
    /// – When an InvalidCastException occurs, inspect the object’s actual type in Autos/Watch.
    /// </summary>

    internal class ValueVsReferenceDemo
    {
        public static void Run()
        {
            ValueBehavior();
            ReferenceBehavior();
            BoxingUnboxingError();
            BoxingUnboxingPerformance();
        }

        private struct Point
        {
            public int X, Y;
            public Point(int x, int y) { X = x; Y = y; }
        }

        private class Box
        {
            public int Value;
            public Box(int val) { Value = val; }
        }

        private static void ValueBehavior()
        {
            var p1 = new Point(10, 20);
            var p2 = p1;           // copy struct
            p2.X = 99;            // BUG: modifying p2 does not affect p1
            // TODO: Change code so that modifying p2 modifies original p1
            // HINT: pass by ref or use class instead of struct
            Console.WriteLine($"p1.X={p1.X}, p2.X={p2.X}");
            // FIX: use ‘ref Point p2 = ref p1;’ or make Point a class
        }

        private static void ReferenceBehavior()
        {
            var b1 = new Box(5);
            var b2 = b1;          // alias reference
            b2.Value = 42;       // BUG: modifying b2.Value also affects b1
            // TODO: Clone the object to avoid aliasing
            // HINT: step into the assignment and watch object references in Memory window
            Console.WriteLine($"b1.Value={b1.Value}, b2.Value={b2.Value}");
            // FIX: b2 = new Box(b1.Value);
        }

        private static void BoxingUnboxingError()
        {
            object o = 123;      // box int
            // BUG: unboxing to wrong value type causes InvalidCastException
            long l = (long)o;    // InvalidCastException at runtime
            // TODO: Unbox to correct value type
            // HINT: The boxed object has type Int32, not Int64
            Console.WriteLine($"unboxed long = {l}");
            // FIX: use ‘int i = (int)o; long l = i;’
        }

        private static void BoxingUnboxingPerformance()
        {
            int[] array = new int[5] { 1, 2, 3, 4, 5 };
            object[] boxed = new object[5];
            for (int i = 0; i < array.Length; i++)
            {
                boxed[i] = array[i];  // BUG: each assignment boxes the value
                // HINT: see High CPU usage if this loop is large
                Console.WriteLine($"boxed[{i}] = {boxed[i]}");
            }
            // TODO: Avoid boxing in tight loops
            // FIX: use generics like List<int> or Span<int> to avoid boxing
        }
    }
}
