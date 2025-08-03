using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace csh_code_review_debug_demo
{
    /// <summary>
    /// NullHandlingDemo – Demonstrates null‑related behavior: null‑reference exceptions, null‑conditional operators,
    /// null‑coalescing (??, ??=), and nullable value types.
    ///
    /// Topics: nullable reference vs. value types, null‑conditional (?.), null‑coalescing (?? and ??=), nullable int.
    ///
    /// Bug markers:
    /// - BUG: Intentional null mistake
    /// - TODO: What to fix
    /// - HINT: Debugger guidance
    /// - FIX: Suggested correction approach
    ///
    /// DEBUGGING TIPS:
    /// - Set breakpoints before the culprit lines to inspect variable null state.
    /// - Watch nullable variables (`Person p`, `int? age`, `List<string>? list`) in the Locals/Watch window.
    /// - Try applying `?.`, `??`, or `??=` before re-running after fixing.
    /// </summary>

    internal class NullHandlingDemo
    {
        public static void Run()
        {
            NullReferenceSimple();
            NullConditionalChain();
            NullCoalescingAssignBug();
            NullableValueTypeDefault();

            //try { NullReferenceSimple(); } catch { }
        }

        static void NullReferenceSimple()
        {
            Person p = null;
            // BUG: dereferencing `p`—NullReferenceException
            // HINT: Inspect `p` in debugger—confirm null.
            // TODO: Guard `p` before accessing its members.
            Console.WriteLine(p.Name.Length);
            // FIX: replace with `p?.Name?.Length ?? 0` or check `if (p != null)`
        }

        static void NullConditionalChain()
        {
            Person p = null;
            // Using null‑conditional to get `Name`, but not guarding next call
            // BUG: `name` is null, so `.ToUpper()` throws NullReferenceException again
            string name = p?.Name;
            string upper = name.ToUpper();
            Console.WriteLine(upper);
            // TODO: Use `name?.ToUpper()` or combine with `??`
            // FIX: `string upper = p?.Name?.ToUpper() ?? "[no name]"` 
        }

        static void NullCoalescingAssignBug()
        {
            List<string>? list = null;
            // BUG: `list ?? new List<string>()` does *not* assign back – so `list` remains null
            list ?? new List<string>();
            // HINT: Observe in debugger that `list` is still null here
            list.Add("demo");
            Console.WriteLine(list.Count);
            // TODO: Use `list ??= ...` to actually initialize `list`
            // FIX: `(list ??= new List<string>()).Add("demo");`
        }

        static void NullableValueTypeDefault()
        {
            int? age = null;
            // BUG: `age.Value` throws InvalidOperationException when `age` is null
            Console.WriteLine(age.Value);
            // HINT: Use `age.HasValue` or `??` to avoid unboxing null
            // TODO: Provide default value if null
            // FIX: `int actual = age ?? -1; Console.WriteLine(actual);`
        }

        class Person
        {
            public string? Name { get; set; }
        }
    }
}
