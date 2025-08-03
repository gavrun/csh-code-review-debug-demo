using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace csh_code_review_debug_demo
{
    /// <summary>
    /// PerformancePitfalls – Demonstrates two common C# performance anti‑patterns:
    /// String concatenation in tight loops, which causes excessive memory allocations.
    /// List<T> dynamic array resizing when initial Capacity isn’t set, causing repeated allocations and copies.
    ///
    /// Topics: string performance, StringBuilder, List<T> capacity & resizing
    ///
    /// Bug markers:
    /// - BUG: Intentional inefficient implementation to be debugged.
    /// - TODO: Steps to fix the bug.
    /// - HINT: Guidance on how to diagnose via timing and profiling.
    /// - FIX: Outline of the correct pattern to use instead.
    ///
    /// DEBUGGING TIPS:
    /// - Use System.Diagnostics.Stopwatch and Visual Studio Diagnostics Tools to profile time and allocations.
    /// - Watch for Gen‑0/Gen‑1 garbage collections or large numbers of small object allocations in the diagnostic graph.
    /// </summary>

    internal class PerformancePitfallsDemo
    {
        public static void Run()
        {
            Console.WriteLine("== P3‑1: String concatenation pitfall ==");
            StringConcatenationPitfall();
            Console.WriteLine();

            Console.WriteLine("== P3‑2: Collection resizing pitfall ==");
            CollectionResizingPitfall();
            Console.WriteLine();
        }

        private static void StringConcatenationPitfall()
        {
            const int N = 50_000;

            // BUG: Using string concatenation inside a loop causes O(N^2)-ish behavior and many allocations.
            Stopwatch sw = Stopwatch.StartNew();
            string s = "";
            for (int i = 0; i < N; i++)
            {
                s += i;                  // BUG: each iteration creates a new string
            }
            sw.Stop();
            Console.WriteLine($"Loop finished: length={s.Length}, time={sw.ElapsedMilliseconds} ms");

            // TODO: Replace above logic with StringBuilder for better performance.
            // HINT: Try switching the loop to:
            //   var sb = new StringBuilder(N * 3);
            //   for (...) sb.Append(i);
            //   var result = sb.ToString();
            // Measure the timing difference to see performance advantages.
            // FIX: StringBuilder amortizes and avoids repeated string allocation overhead.
        }

        private static void CollectionResizingPitfall()
        {
            const int N = 1_000_000;

            // BUG: Not specifying initial Capacity causes List<T> to resize its internal array many times
            Stopwatch sw = Stopwatch.StartNew();
            var list = new List<int>();  // capacity defaults (usually 0 or 4)
            for (int i = 0; i < N; i++)
            {
                list.Add(i);              // BUG: triggers multiple array reallocs during bump-up
            }
            sw.Stop();
            Console.WriteLine($"Added {list.Count} items: time={sw.ElapsedMilliseconds} ms, final Capacity={list.Capacity}");

            // TODO: Pre‑allocate list with expected size.
            // HINT: Try changing to:
            //   var list = new List<int>(N);
            //   for (...) list.Add(i);
            // Measure time and check Capacity remains at N.
            // FIX: Avoids repeated Array.Copy operations and reduces GC pressure.
        }
    }
}
