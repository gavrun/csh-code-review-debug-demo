using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace csh_code_review_debug_demo
{
    /// <summary>
    /// StringsDemo – demonstrates string manipulation, formatting, performance, and null/runtime issues.
    /// Topics: string literals, substring logic, String.Format formatting, NullReferenceException, StringBuilder performance.
    /// Bug markers:
    /// - BUG: Intentional bug
    /// - TODO: What the student should do
    /// - HINT: Debugging guidance
    /// - FIX: How the fix should look
    /// DEBUGGING TIPS:
    /// - Set breakpoints and step into each method.
    /// - Use the Locals / Call Stack window in Visual Studio.
    /// - Check parameter values and exception types.
    /// </summary>

    internal class StringsDemo
    {
        public static void Run()
        {
            Syntax();
            SubstringLogic();
            RuntimeException();
            FormatError();
            PerformanceTest();
        }

        // BUG: missing semicolon after string assignment → syntax error
        public static void Syntax()
        {
            string greeting = "Hello, bug"  // BUG: missing semicolon
            // TODO: add missing semicolon to fix compilation
            // HINT: the compiler points to the next line
            // FIX: string greeting = "Hello, bug";
            Console.WriteLine(greeting);
        }

        // BUG: substring logic off-by-one resulting in wrong string
        public static void SubstringLogic()
        {
            string input = "VisualStudio";
            string part = input.Substring(6, 6); // BUG: second param should be length 4 to get "Studio"
            Console.WriteLine($"Extracted: {part}");
            // TODO: correct length parameter
            // HINT: how many chars from index 6 to end?
            // FIX: input.Substring(6, 5)
        }

        // BUG: causing NullReferenceException at runtime
        public static void RuntimeException()
        {
            string maybe = null; // BUG: not initialized
            Console.WriteLine(maybe.Length);
            // TODO: add a null check or initialize string
            // HINT: use String.IsNullOrEmpty before accessing Length
            // FIX: if (!String.IsNullOrEmpty(maybe)) { … }
        }

        // BUG: FormatException due to mismatched format placeholders
        public static void FormatError()
        {
            var name = "Alice";
            var score = 95;
            string result = String.Format("Player {1} scored {2} points", name, score); // BUG: placeholders {1}/{2} invalid
            Console.WriteLine(result);
            // TODO: adjust format string to match arguments
            // HINT: arguments are zero-based
            // FIX: String.Format("Player {0} scored {1} points", name, score)
        }

        // BUG: inefficient string concatenation—creates many temporary strings and may trigger GC heavily
        public static void PerformanceTest()
        {
            string s = "";
            for (int i = 0; i < 10000; i++)
            {
                s += "*"; // BUG: this makes O(n²) work due to immutable string
            }
            Console.WriteLine($"Length: {s.Length}");
            // TODO: replace with StringBuilder.Append loop
            // HINT: use System.Text.StringBuilder and Append in loop
            // FIX:
            // var sb = new StringBuilder();
            // for (...) sb.Append("*");
            // string s = sb.ToString();
        }
    }
}
