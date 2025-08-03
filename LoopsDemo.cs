using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace csh_code_review_debug_demo
{
    /// <summary>
    /// LoopsDemo — Demonstrates for, while, do‑while, foreach, break & continue loops
    ///
    /// Topics: off‑by‑one errors, infinite loops, loop boundary mistakes,
    /// modifying collection during iteration, mis‑use of break vs continue
    ///
    /// Bug markers:
    /// - BUG: Intentional error or oversight
    /// - TODO: What to change to fix it
    /// - HINT: Debug guidance
    ///
    /// DEBUGGING TIPS:
    /// - Set breakpoints inside loop headers/body to inspect control variables.
    /// - Step through with F10/F11 and observe when loops exit or hang.
    /// - Check collection mutation during foreach; use a Copy or for‑loop instead.
    /// </summary>

    internal class LoopsDemo
    {
        public static void Run()
        {
            ForLoop();
            WhileLoop();
            DoWhileLoop();
            ForeachLoop();
            BreakContinueLoop();
        }

        static void ForLoop()
        {
            Console.WriteLine("ForLoop:");
            int sum = 0;

            // BUG: Off‑by‑one error — loop sums 1 through 5 instead of 1 through 4
            for (int i = 1; i <= 5; i++)  // TODO: change “<= 5” to “< 5”
            {
                sum += i;
                Console.Write($"|{i}");
            }

            Console.WriteLine($"| => sum = {sum}");
            // FIX: Expect sum = 10 if fixed boundary
        }

        static void WhileLoop()
        {
            Console.WriteLine("\nWhileLoop:");
            int count = 3;

            // BUG: Infinite loop — 'count' never changes
            while (count > 0)            // HINT: step inside and watch ‘count’
            {
                Console.WriteLine(count);
                // TODO: add count-- to exit loop
            }

            Console.WriteLine("Should never reach this line.");
        }

        static void DoWhileLoop()
        {
            Console.WriteLine("\nDoWhileLoop:");
            int n = 0;
            int result = 1;

            do
            {
                result *= 2;
                n++;
            }
            while (n <= 4);  // BUG: Executes 5 times; should use '< 4' for exactly 4

            Console.WriteLine($"After loop: n = {n}, result = {result}");
            // FIX: change to 'while (n < 4)' to get result == 16
        }

        static void ForeachLoop()
        {
            Console.WriteLine("\nForeachLoop:");
            var list = new List<int> { 1, 2, 3, 4 };

            try
            {
                foreach (int item in list)
                {
                    if (item % 2 == 0)
                        // BUG: modifying collection during iteration
                        list.Remove(item);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Caught: {ex.GetType().Name}");
            }

            Console.WriteLine($"Remaining count = {list.Count}, expected 2 if removals happened");
        }

        static void BreakContinueLoop()
        {
            Console.WriteLine("\nBreakContinueLoop:");
            Console.Write("Output: ");

            for (int i = 1; i <= 5; i++)
            {
                if (i == 3)
                    // BUG: using continue when break was intended
                    continue; // TODO: replace with break to stop at 3

                Console.Write($"{i} ");
            }

            Console.WriteLine("\nExpected: \"1 2 4 5\" with continue, \"1 2\" with break");
        }
    }
}
