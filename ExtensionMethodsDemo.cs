using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace csh_code_review_debug_demo
{
    /// <summary>
    ///
    /// ExtensionMethodsDemo – Demonstrates how to define and consume C# extension methods,
    /// highlighting common pitfalls with real bugs to debug.
    ///
    /// Topics: extension method syntax, 'this' modifier, null-safe implementation, ambiguity
    /// with multiple extension classes, boxing/unboxing performance, discovery via usings.
    ///
    /// Bug markers:
    /// - BUG: Intentional compile‑time or runtime error
    /// - TODO: Steps the student must perform to fix the bug
    /// - HINT: Pointing toward debugging tools or code inspection
    /// - FIX: What the correct implementation or usage should be
    ///
    /// DEBUGGING TIPS:
    /// - Use F12 or “Go To Definition” on the extension method call to see where the method is
    /// - Inspect the “this” parameter in Watch/Locals to confirm what object is being passed
    /// - Use Ctrl+Alt+M → Modules to check loaded assemblies in case of ambiguous methods
    /// - In PerformanceExample, use diagnostic tools or `dotTrace` to catch hidden boxing
    /// </summary>

    internal class ExtensionMethodsDemo
    {
        public static void Run()
        {
            ValidCallExample();
            NullSourceExample();
            AmbiguousExtensionExample();
            PerformanceExtensionExample();
        }

        static void ValidCallExample()
        {
            // Correctly defined and called extension method
            string text = "Echo";
            int n = 3;

            Console.WriteLine(
                // BUG: The following line won't compile: missing "using csh_code_review_debug_demo.Extensions;"
                // Fix by adding the appropriate using
                // TODO: Uncomment and fix that using, then call: text.Repeat(n)
                // Console.WriteLine(text.Repeat(n));

                // FIX:
                text.Repeat(n)
            );
        }

        static void NullSourceExample()
        {
            string s = null;

            // BUG: This code throws a NullReferenceException at runtime
            // when calling extension method on null
            // TODO: Add a null-check inside RepeatSafe
            // Hint: extension can be called even if s is null
            try
            {
                Console.WriteLine(s.RepeatSafe(2));
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception: " + ex.GetType().Name);
                // HINT: See the call stack and inspect the 'this' parameter (s) – it's null
                // FIX: In RepeatSafe, check for null: return string.Empty or treat as ""
            }
        }

        static void AmbiguousExtensionExample()
        {
            object o = 123;

            // BUG: Compiler error CS0121 – call is ambiguous between two Repeat implementations
            // TODO: Resolve ambiguity
            // Hint: look into which namespaces are imported, or qualify the extension class
            // Also, perhaps it's inappropriate to mix overloads for object and generic T
            // Let's pretend the using below brings an additional Repeat method, causing collision

            // Assume two static classes ExtensionHelpers and GenericExtensions define the same signature
            // FIX: Either remove one using or fully qualify which extension you intend to call
            // For demonstration, force the ambiguous call (comment it out to compile)
            // Console.WriteLine(o.Repeat(2));
        }

        static void PerformanceExtensionExample()
        {
            // Imagine we defined this extension on IEnumerable<int> returning List<int>
            // For a List<int> instance, this method will cause boxing if declared on non-generic IEnumerable
            IEnumerable<int> values = new List<int> { 1, 2, 3 };

            // BUG: subtle performance issue—this extension runs ImplicitCast which causes boxing
            // TODO: Inspect IL (using Debug → Windows → Disassembly) to see the boxing
            // FIX: Write more type-specific overload or generic extension to avoid boxing
            Console.WriteLine(
                values.CountItems() + " items"
            );
        }
    }

    public static class ExtensionHelpers
    {
        public static string Repeat(this string s, int times)
        {
            // BUG: forgot to account for negative 'times' or null s
            // TODO: add validation, throw ArgumentOutOfRangeException if times < 0
            var builder = new System.Text.StringBuilder();
            for (int i = 0; i < times; i++)
                builder.Append(s);
            return builder.ToString();
        }

        public static string RepeatSafe(this string s, int times)
        {
            // FIX: null-safe implementation
            if (s is null) return string.Empty;
            if (times < 0) throw new ArgumentOutOfRangeException(nameof(times));
            var builder = new System.Text.StringBuilder();
            for (int i = 0; i < times; i++)
                builder.Append(s);
            return builder.ToString();
        }
    }

    public static class GenericExtensions
    {
        public static int CountItems(this IEnumerable seq)
        {
            // BUG: casts every IEnumerator.Current to object, no generic => boxing if seq is value-type sequence
            if (seq is null) throw new ArgumentNullException(nameof(seq));
            int count = 0;
            foreach (var _ in seq)
                count++;
            return count;
        }
    }
}
