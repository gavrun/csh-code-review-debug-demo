using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace csh_code_review_debug_demo
{
    /// <summary>
    /// Methods – Parameters, return types, overloading, ref/out
    /// Topics: value vs ref parameters, return-type rules, overload resolution, ref and out usage
    /// Bug markers:
    /// - BUG: one issue per example method
    /// - TODO: what must be corrected
    /// - HINT: pointers for student to guide debugging
    /// - FIX: suggested correction approach
    /// DEBUGGING TIPS:
    /// - Set breakpoints on calls
    /// - Observe compile-time errors
    /// - Watch Local and Call Stack windows
    /// </summary>

    internal class MethodsDemo
    {
        public static void Run()
        {
            ParameterBugExample();
            ReturnTypeBugExample();
            OverloadBugExample();
            RefOutBugExample();
        }

        static void ParameterBugExample()
        {
            int x = 1, y = 2;
            Swap(x, y);
            Console.WriteLine($"After Swap: x={x}, y={y}");
            // BUG: swap fails—parameters passed by value not affected in caller :contentReference[oaicite:0]{index=0}
            // TODO: change method signature to use ref
            // HINT: add ‘ref’ to both definition and call
            // FIX: Swap(ref int a, ref int b) { … }
        }

        static void Swap(int a, int b)
        {
            int temp = a;
            a = b;
            b = temp;
        }

        static int ReturnTypeBugExample()
        {
            int value = 10;
            if (value > 0)
                return value * 2;
            // BUG: missing return statement for non-positive value—compile error “not all code paths return a value” :contentReference[oaicite:1]{index=1}
            // TODO: add return or throw on all paths
            // HINT: non-void methods must return in all control flows
            // FIX: add “return 0;” or “throw new InvalidOperationException(…)”
        }

        private static int MissingReturnExample(int x)
        {
            if (x < 0)
            {
                // BUG: negative numbers never handled
                return -1;
            }
            else if (x == 0)
            {
                return 0;
            }
            // TODO: add default return here when x > 0
            // HINT: this function, as written, will not compile:
            //       “Error CS0161: 'MethodsDemo.MissingReturnExample(int)': not all code paths return a value.”
        }

        static void OverloadBugExample()
        {
            // BUG: ambiguous call Format("Alice") due to two overloads with optional parameter yields CS0121 :contentReference[oaicite:2]{index=2}
            Console.WriteLine(Format("Alice"));
            Console.WriteLine(Format("Bob", true));
        }

        private static int OverloadAmbiguityExample(int a, int b)
        {
            return a + b;
        }
        //Uncommenting the following causes compile‑time error:
        //private static string OverloadAmbiguityExample(int a, int b)
        //{
        //    return (a + b).ToString(); // FIX: change parameter types/order if an overload is really needed.
        //}
        

        static string Format(string name)
        {
            return $"Hello {name}";
        }

        static string Format(string name, bool excited = false)
        {
            return excited ? $"Hello {name}!" : Format(name);
        }

        static void RefOutBugExample()
        {
            int result;
            ParseInt("123", out result);
            Console.WriteLine(result);
            // BUG: ParseInt might not assign 'value'—compile error: “use of unassigned out parameter” :contentReference[oaicite:3]{index=3}
            // TODO: ensure out param is definitely assigned
            // HINT: methods with ‘out’ must assign value before exiting
            // FIX: value = int.TryParse(s, out var v) ? v : 0;
        }

        private static void OutParameterFailExample(bool ok, out int result)
        {
            if (ok)
            {
                result = 1;
            }
            // BUG: when ok is false, method exits without initializing ‘result’:
            // “Error CS0177: The out parameter 'result' must be assigned to before control leaves the current method.”
        }

        private static bool LogicErrorExample(int x)
        {
            // Intent: return true if x is positive
            // BUG: wrong operator used
            return x == 1;
            // FIX: return x > 0;
        }

        static void ParseInt(string s, out int value)
        {
            // BUG: out parameter not assigned before return—compiler prohibits this :contentReference[oaicite:4]{index=4}
            // TODO: assign to ‘value’ in all code paths
            // HINT: include assignment before all exits
            // FIX: try‐parse logic or direct int.Parse
        }
    }
}
