using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace csh_code_review_debug_demo
{
    /// <summary>
    /// ParallelDemo – Demonstrates Parallel.For, PLINQ and common threading bugs
    ///
    /// Topics: Parallel.For loops; shared mutable state; race conditions; locking; Interlocked operations;
    ///         PLINQ default unordered behavior; AsOrdered to preserve order;
    ///         deadlocks via inconsistent lock ordering
    ///
    /// Bug markers:
    /// - BUG: Intentional defect
    /// - TODO: What the student should implement to fix it
    /// - HINT: Debugging hint
    /// - FIX: Coding pattern or call to resolve
    ///
    /// DEBUGGING TIPS:
    /// - Set breakpoints inside each method to observe the counter and result values.
    /// - Use the Parallel Tasks window and Locals/Watch to monitor shared variables.
    /// - In the deadlock scenario, use threads view to inspect locked objects and thread stacks.
    /// </summary>

    internal class ParallelDemo
    {
        public static void Run()
        {
            ParallelForRaceCondition();
            PLINQOrderingIssue();
            DeadlockExample();
        }

        // Race condition in a Parallel.For loop updating a shared counter.
        private static void ParallelForRaceCondition()
        {
            const int n = 100_000;
            int counter = 0;

            // BUG: incrementing shared variable without synchronization leads to incorrect count
            Parallel.For(0, n, i =>
            {
                counter++;
            });

            Console.WriteLine($"Result without lock: {counter} (expected {n})");

            // TODO: Fix the bug by using thread-safe increment
            // HINT: Replace counter++ with Interlocked.Increment(ref counter)
            // FIX:
            // counter = 0;
            // Parallel.For(0, n, i =>
            // {
            //     Interlocked.Increment(ref counter);
            // });
            //
            // Console.WriteLine($"Result with Interlocked: {counter}");
        }

        // Demonstrates PLINQ default unordered execution vs. ordered projection.
        private static void PLINQOrderingIssue()
        {
            var numbers = Enumerable.Range(1, 20).ToArray();

            // BUG: AsParallel() does not preserve input ordering by default
            var firstFiveDefault = numbers
                .AsParallel()
                .Where(x => x % 2 == 0)
                .Take(5)
                .ToArray();

            Console.WriteLine("Default PLINQ first 5 evens (unordered): " +
                string.Join(",", firstFiveDefault));

            // TODO: Preserve the ordering when order matters
            // HINT: Use AsOrdered() before Where
            // FIX:
            // var firstFiveOrdered = numbers
            //     .AsParallel().AsOrdered()
            //     .Where(x => x % 2 == 0)
            //     .Take(5)
            //     .ToArray();
            //
            // Console.WriteLine("PLINQ ordered first 5 evens: " +
            //     string.Join(",", firstFiveOrdered));
        }

        // Causes a deadlock by locking two objects in opposite order across tasks.
        private static void DeadlockExample()
        {
            object lockA = new object();
            object lockB = new object();

            Task t1 = Task.Run(() =>
            {
                lock (lockA)
                {
                    // Simulate some work
                    Thread.Sleep(100);
                    lock (lockB)
                    {
                        Console.WriteLine("T1 acquired lockA then lockB");
                    }
                }
            });

            Task t2 = Task.Run(() =>
            {
                // BUG: inconsistent lock ordering causes potential deadlock
                lock (lockB)
                {
                    Thread.Sleep(100);
                    lock (lockA)
                    {
                        Console.WriteLine("T2 acquired lockB then lockA");
                    }
                }
            });

            Task.WaitAll(t1, t2);

            Console.WriteLine("Both tasks completed (unexpected if deadlocked)");

            // TODO: Prevent the deadlock by locking resources in a consistent order
            // HINT: Always acquire lockA before lockB, never invert
            // FIX:
            // // Use same order in both tasks:
            // lock (lockA)
            // {
            //     Thread.Sleep(100);
            //     lock (lockB) { ... }
            // }
        }
    }
}
