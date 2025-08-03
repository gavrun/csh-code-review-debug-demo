using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace csh_code_review_debug_demo
{
    /// <summary>
    /// LinqPerformanceDemo – Demonstrates performance pitfalls in LINQ due to deferred execution and poor materialization choices
    ///
    /// Topics: deferred execution, multiple enumeration cost, query materialization (ToList/ToArray), caching results
    ///
    /// Bug markers:
    /// - BUG: Unintended repeated enumeration of a query leading to performance hit or inconsistent results
    /// - TODO: Reduce repeated enumeration or cache results when needed
    /// - HINT: Inspect the call stack when query runs, check where enumeration happens
    /// - FIX: Materialize the query once via ToList(), ToArray(), or other means
    ///
    /// DEBUGGING TIPS:
    /// - Set breakpoints on where the query’s predicates execute (e.g. inside Where or Select)
    /// - Use the diagnostics tools (e.g. VS’s LINQ Add-in or DebuggerDisplay) to check when the query runs
    /// - Watch variable `query` and see its state before and after modification
    /// </summary>

    internal class LinqPerformanceDemo
    {
        public static void Run()
        {
            DeferredExecution();
            MaterializationRepeat();
            ToListVsToArray();
        }

        private static void DeferredExecution()
        {
            var numbers = new List<int> { 1, 2, 3, 4, 5 };

            // Define a LINQ query (not executed yet)
            var query = numbers.Where(n =>
            {
                Console.WriteLine($"Filtering {n}");
                return n % 2 == 0;
            });

            numbers.Add(6); // BUG: modifying source after query definition changes enumeration outcome

            Console.WriteLine("First enumeration:");
            foreach (var n in query)
            {
                Console.WriteLine(n);
            }

            Console.WriteLine("Second enumeration:");
            foreach (var n in query)
            {
                Console.WriteLine(n);
            }

            // TODO: Materialize the query before modifying the source to freeze its content
            // FIX: var query = numbers.ToList().Where(...);
        }

        private static void MaterializationRepeat()
        {
            IEnumerable<string> GetHeavySequence()
            {
                for (int i = 0; i < 5; i++)
                {
                    Console.WriteLine($"Generating element {i}");
                    Thread.Sleep(50); // Simulate expensive work
                    yield return $"Item-{i}";
                }
            }

            var query = GetHeavySequence().Where(s => s.Contains("Item"));

            Console.WriteLine("Count call:");
            var count = query.Count(); // enumerates sequence fully once
            Console.WriteLine($"Count = {count}");

            Console.WriteLine("Foreach enumeration:");
            foreach (var s in query) // enumerates again, repeating work
            {
                Console.WriteLine(s);
            }

            // BUG: sequence enumerated three times if Count() + ToList() + foreach + again
            // TODO: Cache the results to avoid multiple enumeration
            // FIX: var cache = query.ToList(); then use cache.Count and cache in foreach
        }

        private static void ToListVsToArray()
        {
            var rnd = new Random(42);
            var large = Enumerable.Range(0, 1000).Select(i =>
            {
                var x = rnd.Next(1000);
                return x;
            });

            Console.WriteLine("ToList() cost:");
            var list = large.ToList(); // materializes into List<int>

            Console.WriteLine("ToArray() cost:");
            var array = large.ToArray(); // materializes into int[]

            // Use list and array
            Console.WriteLine($"List sum = {list.Sum()}, Array sum = {array.Sum()}");

            // BUG: choosing ToArray() raises memory footprint when only needs enumeration
            // TODO: Use simpler enumeration (e.g. foreach directly on 'large') if no multiple passes or random access required
            // FIX: Direct enumeration via foreach or using iterator without ToList/ToArray when appropriate
        }
    }
}
