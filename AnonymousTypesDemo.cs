using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace csh_code_review_debug_demo
{
    /// <summary>
    /// AnonymousTypesDemo – Demonstrates anonymous types and dynamic in C#
    ///
    /// Topics: anonymous types (`new { … }`), type inference (`var`), projection
    ///         dynamic typing, runtime exceptions from dynamic
    ///
    /// Bug markers:
    /// - BUG: Intentional error or bug
    /// - TODO: Steps to fix bug
    /// - HINT: Debugging guidance
    /// - FIX: Expected solution approach
    ///
    /// DEBUGGING TIPS:
    /// - Use breakpoints in each example method to inspect the inferred types of `var` and `dynamic`
    /// - Watch for `runtime exception` thrown when property names are wrong on dynamic
    /// - Step over LINQ expressions to ensure correct projections
    /// </summary>

    internal class AnonymousTypesDemo
    {
        public static void Run()
        {
            //SyntaxAndProjectionExample();
            DynamicRuntimeErrorExample();
            //DynamicWrongPropertyNameExample();
            //EqualityBehaviorExample();
        }

        private static void SyntaxAndProjectionExample()
        {
            var people = new[]
            {
                new { Id = 1, Name = "Alice", Age = 30 },
                new { Id = 2, Name = "Bob", Age = 25 },
            };

            // BUG: Missing comma between properties causing syntax error
            var projected = people.Select(p => new { p.Id p.Name }); // Uncomment to see syntax error

            // TODO: Uncomment the line above and fix the missing comma
            // FIX: new { p.Id, p.Name }

            // Correct projection
            var correctProjected = new List<object>();
            foreach (var p in people)
            {
                correctProjected.Add(new { p.Id, p.Name });
            }

            foreach (var item in correctProjected)
            {
                Console.WriteLine(item); // Reduced output for debugging
            }
        }

        private static void DynamicRuntimeErrorExample()
        {
            var anon = new { Id = 101, Value = "XYZ" };
            dynamic dyn = anon;

            // This works: property exists
            Console.WriteLine(dyn.Value);

            // BUG: Accessing non-existent property causes runtime exception
             Console.WriteLine(dyn.WrongProperty);

            // TODO: Uncomment the above line to trigger runtime exception
            // HINT: Watch the exception thrown in debugger
            // FIX: Use dyn.Value or check property before access
        }

        private static void DynamicWrongPropertyNameExample()
        {
            var anon = new { First = "Hello", Second = "World" };
            dynamic dyn = anon;

            try
            {
                // BUG: This will compile but throw at runtime
                Console.WriteLine(dyn.Thrid); // typo in property name
            }
            catch (Microsoft.CSharp.RuntimeBinder.RuntimeBinderException ex)
            {
                Console.WriteLine($"Caught exception: {ex.Message}");
            }

            // HINT: Use debugger to inspect dyn.GetType() to see anonymous type definition
            // FIX: Change to dyn.Third
        }

        private static void EqualityBehaviorExample()
        {
            var a1 = new { X = 5, Y = 10 };
            var a2 = new { X = 5, Y = 10 };
            dynamic d1 = a1;
            dynamic d2 = a2;

            Console.WriteLine(a1.Equals(a2));      // True — same shape and values
            Console.WriteLine(object.ReferenceEquals(a1, a2)); // False — different instance

            // BUG: Assuming a1 == a2 works
            // HINT: == compares references when not overloaded
            Console.WriteLine(d1 == d2); // Might not compile or behave unexpectedly

            // FIX: Use Equals for logical equality, ReferenceEquals for identity
        }
    }
}
