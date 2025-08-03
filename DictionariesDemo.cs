using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace csh_code_review_debug_demo
{
    /// <summary>
    /// DictionariesDemo – Demonstrates Dictionary&lt;K,V&gt;, Hashtable, and KeyValuePair usage with common bug patterns
    /// Topics: Dictionary generic type, ContainsKey lookup, key duplication, Hashtable casting, modifying during enumeration, null key handling
    ///
    /// Bug markers:
    /// - BUG: intentional runtime error or misuse
    /// - TODO: solution step or comment on fixing
    /// - HINT: debugging guidance or exception clue
    /// - FIX: recommended correction
    ///
    /// DEBUGGING TIPS:
    /// - Set breakpoint at first line of each example method.
    /// - Run under debugger (F5), inspect variable states before crash.
    /// - Observe exception type and message in the Debug Output or Exception Helper.
    /// </summary>

    internal class DictionariesDemo
    {
        public static void Run()
        {
            KeyNotFound();
            DuplicateKey();
            HashTableCast();
            IterateModify();
            NullKey();
        }

        private static void KeyNotFound()
        {
            var dict = new Dictionary<string, int>
            {
                ["one"] = 1
            };
            // BUG: accessing a key that wasn't added causes KeyNotFoundException
            Console.WriteLine(dict["two"]);
            // TODO: fix by checking ContainsKey or using TryGetValue before reading
            // HINT: exception thrown when key is not present
            // FIX: if (dict.ContainsKey("two")) { ... } or dict.TryGetValue("two", out var value)
        }

        private static void DuplicateKey()
        {
            var dict = new Dictionary<int, string>();
            dict.Add(1, "one");
            // BUG: adding same key twice throws ArgumentException
            dict.Add(1, "uno");
            // TODO: prevent duplicate or use indexer for update
            // HINT: duplicate key damage shows in thrown exception message
            // FIX: dict[1] = "uno"; or wrap Add in ContainsKey check
        }

        private static void HashTableCast()
        {
            var ht = new Hashtable
            {
                { 1, "one" },
                { 2, 2 } // storing int instead of string
            };
            // BUG: invalid cast if wrong type value stored
            string s = (string)ht[2];
            Console.WriteLine(s);
            // TODO: validate actual stored type or avoid Hashtable
            // HINT: InvalidCastException
            // FIX: use generic Dictionary<int, string>, or check "is string" before cast
        }

        private static void IterateModify()
        {
            var dict = new Dictionary<int, string>
            {
                [1] = "one",
                [2] = "two"
            };
            foreach (KeyValuePair<int, string> kv in dict)
            {
                Console.WriteLine($"{kv.Key} = {kv.Value}");
                // BUG: modifying dictionary during iteration invalidates enumerator
                dict.Add(3, "three");
            }
            // TODO: collect changes in temp list then apply after loop
            // HINT: InvalidOperationException due to version change
            // FIX: use a separate list of pending additions or iterate over ToList()
        }

        private static void NullKey()
        {
            var dict = new Dictionary<string, string>();
            // BUG: adding a null key causes ArgumentNullException
            dict.Add(null, "nothing");
            Console.WriteLine(dict[null]);
            // TODO: enforce non-null key (validation or default key)
            // HINT: ArgumentNullException thrown when adding null key
            // FIX: check for null or use nullable types, or use dict.ContainsKey(null) properly
        }
    }
}
