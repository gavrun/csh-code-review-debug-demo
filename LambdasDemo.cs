using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace csh_code_review_debug_demo
{
    /// <summary>
    ///
    /// LambdasDemo – Demonstrates lambda expressions, loop-variable closure bugs, and expression-tree compilation.  
    ///
    /// Topics: Func and Action delegates, closure capture issues in for‑loops, loop‑variable bug pattern.  
    ///
    /// Bug markers:
    /// - BUG: Intentional error or bug  
    /// - TODO: Steps to fix bug  
    /// - HINT: Debugging guidance  
    /// - FIX: Expected solution approach  
    ///
    /// DEBUGGING TIPS:
    /// - Set breakpoints inside closures and inspect captured variables per iteration.  
    /// - In the ExpressionTreeCompile method, use the Immediate or Watch window to compare `expr.Invoke(...)` vs compiled delegate.  
    ///
    /// </summary>

    internal class LambdasDemo
    {
        public static void Run()
        {
            BasicLambda();
            LambdaClosure();
            ExpressionTreeCompile();
        }

        private static void BasicLambda()
        {
            var numbers = new[] { 1, 2, 3, 4, 5, 6 };
            // BUG: Func<int, bool> is not compatible with Predicate<int>
            // TODO: Use Predicate<int> instead or inline lambda
            Func<int, bool> isEven = x => x % 2 == 0;
            var evens = Array.FindAll(numbers, isEven);
            // HINT: Array.FindAll requires Predicate<T>
            // FIX: Predicate<int> isEven = x => x % 2 == 0;
            Console.WriteLine($"Evens: {string.Join(',', evens)}");
        }

        private static void LambdaClosure()
        {
            var actions = new List<Action>();

            for (int i = 0; i < 3; i++)
            {
                // BUG: capturing loop variable 'i'; all actions will print the same final value (the loop continues after delegate creation)
                actions.Add(() => Console.WriteLine($"Bad capture: {i}"));

                // TODO: fix by capturing loop variable with a fresh local copy
                // HINT: declare a local inside the loop
                // FIX:
                //     int captured = i;
                //     actions.Add(() => Console.WriteLine($"Good capture:   {captured}"));
            }

            Console.WriteLine("Expected output (3 separate lines): 0, 1, 2");
            foreach (var act in actions)
                act();
        }

        private static void ExpressionTreeCompile()
        {
            Expression<Func<int, int, int>> expr = (a, b) => a * b;

            // BUG: invoking expression tree without compilation
            int badResult = expr.Invoke(3, 4);
            Console.WriteLine($"(Bad) expr.Invoke: {badResult}");

            // TODO: compile and invoke delegate
            // HINT: expression trees must be compiled before execution
            // FIX:
            //     var func = expr.Compile();
            //     int goodResult = func(3, 4);
            //     Console.WriteLine($"(Good) Compiled:   {goodResult}");
        }
    }
}
