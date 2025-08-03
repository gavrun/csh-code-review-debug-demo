using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace csh_code_review_debug_demo
{
    /// <summary>
    /// Delegates - Demonstrates Action, Func, Predicate, and multicast delegates.
    /// 
    /// Topics: Action, Func, Predicate, multicast delegate invocation order, customizing return values.
    /// 
    /// Bug markers:
    /// - BUG: Intentional error or bug
    /// - TODO: Steps to fix the bug
    /// - HINT: Debugging guidance
    /// - FIX: Expected solution approach
    /// 
    /// DEBUGGING TIPS:
    /// - Set breakpoints on delegate invocation lines.
    /// - Inspect delegate references and invocation lists via Watch/Locals to catch null or unexpected ordering.
    /// - For Func with return value, verify intermediate and final output via quick watch.
    /// - For multicast delegates, note only the return value of the *last* delegate is propagated.
    /// </summary>

    internal class DelegatesDemo
    {
        public static void Run()
        {
            ActionExample();
            FuncExample();
            PredicateExample();
            MulticastDelegateExample();
        }

        private static void ActionExample()
        {
            // BUG: Action delegate is never assigned -> NullReferenceException at runtime
            Action<string> action = null;
            // TODO: Assign the Action delegate before invoking
            // HINT: Hover or check in Locals window to see that 'action' is null
            action("Test"); // INVOCATION -> NullReferenceException
            // FIX: action = input => Console.WriteLine(input.ToUpper());
        }

        private static void FuncExample()
        {
            // BUG: Logic error – using subtraction instead of addition
            Func<int, int, int> addFunc = (x, y) =>
            {
                int result = x - y;
                return result;
            };
            int sum = addFunc(7, 5);
            Console.WriteLine($"Expected 12, but got {sum}");
            // TODO: Fix the logic to use x + y instead of x - y
            // HINT: Inspect 'result' in Autos/Watch when stepping through
            // FIX: result = x + y;
        }

        private static void PredicateExample()
        {
            // BUG: Wrong predicate logic – does not allow '5' even though we expect true for > 3
            Predicate<int> isGreaterThanThree = x => x > 10;
            bool check = isGreaterThanThree(5);
            Console.WriteLine($"Predicate(5) returned {check} (expected true)");
            // TODO: Adjust predicate logic to x > 3
            // HINT: Place breakpoint on predicate invocation and check delegate code
            // FIX: x => x > 3
        }

        private static void MulticastDelegateExample()
        {
            // BUG: Mixing Action with Func – compile-time error
            Action<int> act1 = x => Console.WriteLine($"First: {x}");
            Func<int, int> act2 = x =>
            {
                Console.WriteLine($"Second: {x}");
                return x * 2;
            };
            Delegate multi = act1;
            multi = Delegate.Combine(multi, act2); // inappropriate delegate combination
            // TODO: Ensure multicast delegates share same signature (use only Action or only Func)
            // HINT: In Watch, inspect InvocationList on 'multi'
            if (multi is Action<int> finalAction)
            {
                finalAction(3);
            }
            else if (multi is Func<int, int> finalFunc)
            {
                int result = finalFunc(3);
                Console.WriteLine($"Result from multicast Func: {result}");
            }
        }
    }
}
