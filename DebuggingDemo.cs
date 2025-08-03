using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace csh_code_review_debug_demo
{
    /// <summary>
    /// DebuggingDemo – [demonstrates breakpoints, watch windows, call stack navigation, and first‑chance exception handling]
    ///
    /// Topics: [breakpoints, variable inspection, watch expression evaluation, stepping through call stack, exception settings]
    ///
    /// Bug markers:
    /// - BUG: Intentional error or bug
    /// - TODO: Steps to fix bug
    /// - HINT: Debugging guidance
    /// - FIX: Expected solution approach
    ///
    /// DEBUGGING TIPS:
    /// - Set a breakpoint on the marked line in BreakpointExample()
    /// - Use the Watch window to monitor expression values in WatchWindowExample()
    /// - Step through nested calls in CallStackExample() using F10/F11 and observe the Call Stack window
    /// - Enable first‑chance exception break in ExceptionBreakpointExample() to pause at the throw
    /// </summary>

    internal class DebuggingDemo
    {
        public static void Run()
        {
            BreakpointExample();
            WatchWindowExample();
            CallStackExample();
            ExceptionBreakpointExample();
        }

        static void BreakpointExample()
        {
            int a = 3;
            int b = 5;
            int total = a + b;
            total *= 2;
            // place breakpoint here
            Console.WriteLine(total);
        }

        static void WatchWindowExample()
        {
            var point = new { X = 7, Y = 4 };
            int product = point.X * point.Y;
            int offset = point.X - point.Y;
            int result = product + offset;
            // you can add 'product', 'offset', or '((point.X + point.Y) % 5)' as a watch in the Watch window
            Console.WriteLine(result);
        }

        static void CallStackExample()
        {
            FirstLevel(10);
        }

        static void FirstLevel(int v)
        {
            SecondLevel(v + 2);
        }

        static void SecondLevel(int v)
        {
            ThirdLevel(v * 3);
        }

        static void ThirdLevel(int v)
        {
            int final = v - 1;
            // set breakpoint here and step into to observe multiple call stack frames
            Console.WriteLine(final);
        }

        static void ExceptionBreakpointExample()
        {
            string s = null;
            // BUG: uncomment the next line to trigger a NullReferenceException
            // TODO: step through the debugger with System.NullReferenceException set to break on throw
            // string upper = s.ToUpper();
            // FIX: check s for null before calling s.ToUpper(), e.g. 'if (s != null) upper = s.ToUpper();'
            Console.WriteLine("ExceptionBreakpointExample completed (no exception until bug line is uncommented).");
        }
    }
}
