using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace csh_code_review_debug_demo
{
    /// <summary>
    /// GenericsDemo2 – Generic classes, generic methods, constraints, variance, default(T)
    /// Topics: Generic method unsafe cast, missing new() constraint, incorrect variance assignment, default(T) pitfalls
    ///
    /// Bug markers:
    /// - BUG: intentional error or misuse
    /// - TODO: how to fix the bug
    /// - HINT: debugging or reasoning guidance
    /// - FIX: suggested correction
    ///
    /// DEBUGGING TIPS:
    /// - Use F5 to catch runtime exceptions like InvalidCastException
    /// - Inspect call stack to see where T was inferred wrongly
    /// - Hover over generic type parameters to see actual types at runtime
    /// - Use “Go To Call” from exception to locate the bad generic cast
    /// - Check default(T) values in watch window for reference vs value types
    /// </summary>

    internal class GenericsDemo2
    {
        public static void Run()
        {
            GenericCastExample();
            //ConstraintViolationExample();
            //VarianceBugExample();
            //DefaultValueBugExample();
        }

        static void GenericCastExample()
        {
            object obj = 123;
            // BUG: unsafe generic cast – wrong type at runtime 
            var text = BoxAndUnbox<string>(obj);
            Console.WriteLine($"Obtained string: '{text}'");
            // TODO: call BoxAndUnbox<int>(…) or adjust method
            // HINT: debugger shows boxed value is Int32, T is String
            // FIX: BoxAndUnbox<int>(obj)
        }
        static T BoxAndUnbox<T>(object o)
        {
            return (T)o;
        }

        static void ConstraintViolationExample()
        {
            // BUG: this line fails to compile if uncommented
             var instance = FactoryClass<FooNoDefault>.Create();
            // TODO: uncomment 'where T : new()' or add default constructor to FooNoDefault
            // HINT: compiler error CS0310 – 'T' must be non-abstract and have a public parameterless constructor
            // FIX: declare FooNoDefault with public parameterless ctor OR constrain FactoryClass<T> where T : new()
        }
        class FactoryClass<T>
        {
            public static T Create()
            {
                return new T();
            }
        }
        class FooNoDefault
        {
            public FooNoDefault(int x) { }
        }

        static void VarianceBugExample()
        {
            IReadOnlyList<string> strings = new List<string> { "a", "b" };
            // BUG: cannot assign List<string> to IEnumerable<object> in contravariant context
             IEnumerable<object> objs = strings; // compile-time error
            // TODO: change variable type to IEnumerable<string> or project to object list
            // FIX: IEnumerable<string> or call strings.Cast<object>()
        }

        static void DefaultValueBugExample()
        {
            ReportDefault<int>();
            ReportDefault<string>();
            void ReportDefault<T>()
            {
                // BUG: confused default(T) is null for ref types, zero for value types
                T value = default;
                // HINT: watch 'value' in debugger as T varies
                Console.WriteLine($"default({typeof(T).Name}) = '{(value == null ? "null" : value.ToString())}'");
                // TODO: handle reference and value types differently if necessary
                // FIX: use default vs default(object) logic appropriately
            }
        }
    }
}
