using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace csh_code_review_debug_demo
{
    /// <summary>
    /// Generics – Generic classes, methods, constraints  
    /// Topics: generic methods, generic classes, type-parameter constraints (IComparable<T>, new()), default(T) handling, casting safety  
    /// Bug markers legend:  
    ///   – BUG: Intentional error or bug  
    ///   – TODO: Steps to fix bug  
    ///   – HINT: Debugging guidance  
    ///   – FIX: Expected solution approach  
    /// DEBUGGING TIPS:  
    /// – Set breakpoints inside each generic method to observe actual type behavior at runtime  
    /// – Use the Immediate/Watch window: e.g. evaluate default(T); inspect runtime type of obj etc.  
    /// – Observe compile-time vs runtime exceptions (e.g. CompareTo accessibility vs InvalidCastException)
    /// </summary>

    internal class GenericsDemo
    {
        public static void Run()
        {
            int cmpFixed = GenericUtils.ConstrainedCompare(7, 3);
            Console.WriteLine($"ConstrainedCompare<int>(7,3) = {cmpFixed}");

            string? defS = GenericUtils.GetDefault<string>();
            Console.WriteLine($"GetDefault<string>() length = {defS.Length}");

            bool ok1 = GenericUtils.TryCast<int>(123, out int cast1);
            Console.WriteLine($"TryCast<int>(123) succeeded={ok1}, value={cast1}");

            bool ok2 = GenericUtils.TryCast<int>("oops", out int cast2);
            Console.WriteLine($"TryCast<int>(\"oops\") succeeded={ok2}, value={cast2}");

            var factorySafe = new GenericFactorySafe<DemoItem>();
            DemoItem item = factorySafe.CreateInstance();
            Console.WriteLine($"FactorySafe created DemoItem with Id={item.Id}");
        }

        internal static class GenericUtils
        {
            public static int UnconstrainedCompare<T>(T a, T b)
            {
                // BUG: Missing where T : IComparable<T>
                // TODO: Add constraint to signature: `where T : IComparable<T>`
                return a.CompareTo(b);
                // HINT: This method fails to compile for non‑comparable T
                // FIX: Change signature to ConstrainedCompare<T>(…) where T : IComparable<T>
            }

            public static int ConstrainedCompare<T>(T a, T b) where T : IComparable<T>
            {
                // FIX: Compare will work for any T implementing IComparable<T>
                return a.CompareTo(b);
            }

            public static T? GetDefault<T>()
            {
                // BUG: default(T) yields null for reference types; subsequent usage can NRE
                return default;
                // HINT: In debug, evaluate `default(T)` for different types
                // TODO: Consider adding `where T : struct` or check for null before usage
            }

            public static bool TryCast<T>(object obj, out T result)
            {
                // BUG: Direct cast `(T)obj` can cause InvalidCastException
                result = (T)obj;
                return true;
                // HINT: Watch obj.GetType() vs typeof(T)
                // TODO: Rewrite using `if (obj is T t) { result = t; return true; } else { result = default!; return false; }`
                // FIX: Validate type before casting
            }
        }

        internal class GenericFactory<T>
        {
            public T CreateInstance()
            {
                // BUG: No `where T : new()` constraint—invalid code for reference or non-parameterized types
                return new T();
                // TODO: Add new() constraint: `class GenericFactory<T> where T : new()`
                // FIX: Once constrained, new T() is valid only for types with a public default constructor
            }
        }

        internal class GenericFactorySafe<T> where T : new()
        {
            public T CreateInstance()
            {
                return new T(); // FIX: Safe instantiation thanks to new() constraint
            }
        }

        internal class DemoItem
        {
            // Sample type for factory instantiation
            public int Id { get; set; }
            public DemoItem()
            {
                Id = 42;
            }
        }
    }
}
