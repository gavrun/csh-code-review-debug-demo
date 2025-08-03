using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace csh_code_review_debug_demo
{
    /// <summary>
    /// PatternMatching – Demonstrates switch expressions and type‑pattern matching in C#
    /// Topics: switch expression, type patterns, relational patterns, discard (“_”) pattern, ‘when’ guards
    /// Bug markers:
    /// - BUG: Intentional error or bug
    /// - TODO: Steps to fix bug
    /// - HINT: Debugging guidance
    /// - FIX: Expected solution approach
    ///
    /// DEBUGGING TIPS:
    /// - Set breakpoints inside each example method to step into the flow.
    /// - Inspect intermediate evaluation of variables used in patterns.
    /// - When a switch expression seems to “fall through,” verify ordering of patterns.
    /// - Review NullReferenceException in type patterns: obj must be non‑null before matching.
    /// </summary>

    internal class PatternMatchingDemo
    {
        public static void Run()
        {
            WrongSwitchExpression();
            MissingTypePatternDefault();
            WrongRelationalPatternOrder();
            DiscardPatternCaughtNull();
        }

        private static void WrongSwitchExpression()
        {
            object input = "hello";
            // BUG: This isn’t a switch expression: using switch-statement syntax incorrectly in expression context
            // TODO: Change to proper C# 8+ switch expression with '=>' clauses
            // HINT: In C# 8+, you can write `var result = input switch { … }`
            string result = input switch // ❌ COMPILATION ERROR—this block is semantically wrong
            {
                string s => s.ToUpper(),
                _ => "UNKNOWN"
            }; // FIX: Correct usage is a single-line switch expression, not a switch statement in an expression context

            // Supposed action (won’t execute if compilation fails)
            Console.WriteLine($"WrongSwitchExpression result: {result}");
        }

        private static void MissingTypePatternDefault()
        {
            object o = 123;
            // BUG: No default (_) arm; if o is null or unrecognized shape, exception or unassigned 'message'
            // TODO: Add a "_" pattern arm to cover unmatched cases
            string message;
            // HINT: Switch expressions require all possible inputs to be handled
            message = o switch
            {
                int n when n > 100 => "Large int",
                int _ => "Small int"
                // Missing default: what if o is null or string?
            }; // FIX: Append `, _ => "Unsupported type"` to the switch

            Console.WriteLine($"MissingTypePatternDefault message: {message}");
        }

        private static void WrongRelationalPatternOrder()
        {
            int number = 42;
            // BUG: More specific condition (number < 10) placed after broader match (number < 100)
            // TODO: Reorder clauses so lower-range patterns come first
            // HINT: Switch is evaluated top to bottom; single match stops
            string label = number switch
            {
                < 100 => "Less than 100",
                < 10 => "Less than 10"
            }; // FIX: Swap the two lines: `< 10` must appear before `< 100`

            Console.WriteLine($"WrongRelationalPatternOrder label: {label}");
        }

        private static void DiscardPatternCaughtNull()
        {
            object potentialNull = null;
            // BUG: Discard pattern "_" matches null too, so nullable types may never reach when-clause
            // TODO: Guard null separately before pattern
            // HINT: Reorder or separate null check above switch
            string info = potentialNull switch
            {
                _ when potentialNull is null => "It was null",
                string s => $"String: {s}",
                _ => "Other"
            }; // FIX: Move null check before or use `null` literal pattern instead of discard

            Console.WriteLine($"DiscardPatternCaughtNull info: {info}");
        }
    }
}
