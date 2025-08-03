using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace csh_code_review_debug_demo
{
    /// <summary>
    /// ListsDemo – Demonstrates List<T>, ArrayList, and capacity management
    /// Topics: List<T>, ArrayList, Count vs Capacity, boxing/unboxing, runtime cast exception
    /// Bug markers:
    /// - BUG: Intentional error or bug
    /// - TODO: Steps to fix bug
    /// - HINT: Debugging guidance
    /// - FIX: Expected solution approach
    ///
    /// DEBUGGING TIPS:
    /// - Set breakpoints inside loops to inspect Count, Capacity or current index
    /// - Use the Immediate or Watch window to inspect runtime types in ArrayList
    /// - Watch Capacity changes as you add or trim elements
    /// </summary>

    internal class ListsDemo
    {
        public static void Run()
        {
            ListIteration();
            ArrayListType();
            CapacityManagement();
        }

        static void ListIteration()
        {
            var numbers = new System.Collections.Generic.List<int> { 10, 20, 30 };
            for (int i = 0; i <= numbers.Count; i++) // BUG: off‑by‑one – loop uses <= instead of <
                Console.WriteLine(numbers[i]);      // throws ArgumentOutOfRangeException when i == Count
            // TODO: Change loop to i < numbers.Count
            // HINT: At breakpoint inspect i and numbers.Count
            // FIX: for (int i = 0; i < numbers.Count; i++) { … }
        }

        static void ArrayListType()
        {
            var arr = new System.Collections.ArrayList();
            arr.Add(1);
            arr.Add("two");
            arr.Add(3);
            foreach (var item in arr)
            {
                int value = (int)item;             // BUG: InvalidCastException when item is "two"
                Console.WriteLine(value);
            }
            // TODO: Use List<int> or ensure item is int before casting
            // HINT: Inspect item.GetType() at runtime
            // FIX: Use generic List<int> or check with `if (item is int)`
        }

        static void CapacityManagement()
        {
            var list = new System.Collections.Generic.List<string>(2);
            Console.WriteLine($"Initial Capacity = {list.Capacity}");
            list.Add("a");
            list.Add("b");
            Console.WriteLine($"Capacity after two adds = {list.Capacity}");
            list.Add("c");                        // auto-resizes internally (e.g., to 4)
            Console.WriteLine($"Capacity after third add = {list.Capacity}");
            list.Capacity = 1;                    // BUG: InvalidOperationException – capacity < Count
            // TODO: Only set Capacity >= Count
            // HINT: Inspect exception message at breakpoint
            // FIX: Either call list.TrimExcess() or set Capacity = list.Count
        }
    }
}
