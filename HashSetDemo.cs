using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace csh_code_review_debug_demo
{
    /// <summary>
    /// HashSetDemo – Set operations & uniqueness constraints
    ///
    /// Topics: HashSet<T>, duplicate filtering, custom equality, iteration exceptions, null handling
    ///
    /// Bug markers:
    /// – BUG: Intentional error or bug
    /// – TODO: Steps to fix bug
    /// – HINT: Debugging guidance
    /// – FIX: Expected solution approach
    ///
    /// DEBUGGING TIPS:
    /// – Step through Add() calls and inspect Contains() / GetHashCode()
    /// – Break on exceptions; examine call stack
    /// – Watch for return values of Add()
    /// – In custom comparers examine Equals/GetHashCode outputs
    /// </summary>

    internal class HashSetDemo
    {
        public static void Run()
        {
            MissingEqualityBug();
            ModifyWhileIteratingBug();
            NullReferenceBug();
        }

        private static void MissingEqualityBug()
        {
            var set = new HashSet<Person>();
            var p1 = new Person(1, "Alice");
            var p2 = new Person(1, "Alice");

            bool added1 = set.Add(p1);
            bool added2 = set.Add(p2);  // BUG: expected added2 == false, but true due to missing Equals/GetHashCode

            Console.WriteLine($"Added1: {added1}, Added2: {added2} (Count = {set.Count})");
            // TODO: override Equals and GetHashCode in Person to compare Id
            // HINT: inspect p1.Equals(p2) and p1.GetHashCode() in debugger
            // FIX: implement both; then added2 should be false
        }

        private static void ModifyWhileIteratingBug()
        {
            var set = new HashSet<int> { 1, 2, 3 };

            try
            {
                foreach (var i in set)
                {
                    Console.WriteLine($"Visiting {i}");
                    if (i == 2)
                    {
                        set.Add(4); // BUG: modifying set during iteration causes InvalidOperationException
                    }
                }
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($"Exception: {ex.GetType().Name} – {ex.Message}");
                // HINT: debugger stops here; inspect call stack
                // TODO: collect new values in a separate list and UnionWith after loop
                // FIX: never modify collection during foreach
            }
        }

        private static void NullReferenceBug()
        {
            var set = new HashSet<string> { "one", null, "three" };
            foreach (var s in set)
            {
                try
                {
                    Console.WriteLine(s.ToUpper()); // BUG: calling method on null causes NullReferenceException
                }
                catch (NullReferenceException)
                {
                    Console.WriteLine("Caught NullReferenceException for null");
                    // HINT: hover s in debugger
                    // TODO: add null check (if s != null) before using
                    // FIX: skip null or handle gracefully
                }
            }
        }

        internal class Person
        {
            public int Id { get; }
            public string Name { get; }

            public Person(int id, string name)
            {
                Id = id;
                Name = name;
            }

            // TODO: override Equals and GetHashCode based on Id
            // HINT: two Persons with same Id should be equal
            // FIX: override both or supply IEqualityComparer<Person>
        }
    }
}
