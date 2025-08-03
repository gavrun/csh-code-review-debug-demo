using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace csh_code_review_debug_demo
{
    /// <summary>
    /// CallStackBranchingDemo – Demonstrates how branching logic results in different call stack shapes depending on input value
    ///
    /// Topics: call stack visualization, branch-driven call paths, recursion depth, pipeline composition
    ///
    /// Bug markers:
    /// - BUG: incorrect branch threshold in StartProcessing — input == 10 gets misrouted
    /// - TODO: fix comparison operator so that values == 10 follow HighPipeline
    /// - HINT: step into StartProcessing and trace 'value' flow in Call Stack window
    /// - FIX: change `if (value > 10)` to `if (value >= 10)`
    ///
    /// DEBUGGING TIPS:
    /// - Set a breakpoint in StartProcessing and step through using F11
    /// - Use Call Stack window (Debug → Windows → Call Stack) to inspect method frame sequences
    /// - Add expressions to Watch (e.g., value) to trace how depth and parameters change
    /// - Run inputs 5, 10, and 15 to compare how execution paths and stack depths vary
    /// </summary>


    internal class CallStackDemo
    {
        public static void Run()
        {
            var testValues = new[] { 5, 10, 15 };
            foreach (var value in testValues)
            {
                try
                {
                    int result = StartProcessing(value);
                    Console.WriteLine($"Value {value} and Result {result}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[EX] value {value} and {ex.GetType().Name}: {ex.Message}");
                }
            }
        }

        private static int StartProcessing(int value)
        {
            // BUG: value == 10 currently routes incorrectly to LowPipeline
            // TODO: change '> 10' to '>= 10'
            // HINT: Set a breakpoint here and step through and observe which pipeline is selected
            if (value > 10)
                return HighPipeline(value);
            return LowPipeline(value);
        }

        private static int LowPipeline(int v)
        {
            // Simple linear call chain: +1, *2, +3, then exit
            return LowStage1(v + 1);
        }

        private static int LowStage1(int a)
        {
            return LowStage2(a * 2);
        }

        private static int LowStage2(int b)
        {
            return CommonExit(b + 3);
        }

        private static int HighPipeline(int v)
        {
            // More complex, deeper pipeline with final branching recursion
            return HighStage1(v - 1);
        }

        private static int HighStage1(int x)
        {
            return HighStage2(x * 2);
        }

        private static int HighStage2(int y)
        {
            return HighStage3(y + 2);
        }

        private static int HighStage3(int z)
        {
            return HighStage4(z * z);
        }

        private static int HighStage4(int w)
        {
            // Conditional recursion creates two different recursive stack paths
            if (w > 100)
                return RecurseBranch1(w - 5);
            return RecurseBranch2(w + 5);
        }

        private static int RecurseBranch1(int r)
        {
            // Tail-recursive: decreases r by 10 until base case (r <= 10)
            if (r <= 10)
                return CommonExit(r);
            return RecurseBranch1(r - 10);
        }

        private static int RecurseBranch2(int r)
        {
            // Adjusts r until even number, then returns halved value
            if (r % 2 == 0)
                return CommonExit(r / 2);
            return RecurseBranch2(r + 3);
        }

        private static int CommonExit(int x)
        {
            // Final calculation point — all branches converge here
            return x * 7;
        }
    }
}
