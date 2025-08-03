using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace csh_code_review_debug_demo
{
    /// <summary>
    /// ControlFlowDemo – Demonstrates:
    ///   • if/else branches with logic errors
    ///   • switch-case usage and common compile‑time pitfall (missing break)
    ///   • ternary operator misuse due to type mismatch
    ///
    /// Topics: if/else, switch, ternary conditional operator
    ///
    /// Bug markers:
    ///   BUG: intentional bug
    ///   TODO: instructions to fix
    ///   HINT: debugging hint
    ///   FIX: expected correction
    ///
    /// DEBUGGING TIPS:
    ///   • Compile each method separately to catch CS0163 switch-fallthrough
    ///   • Use breakpoints in both branches of if/else or switch to inspect flow
    ///   • For ternary errors, hover result type to reveal mismatches
    /// </summary>

    internal class ControlFlowDemo
    {
        public static void Run()
        {

            IfElseLogicError();
            SwitchFallthroughCompileError();
            TernaryTypeMismatch();
            DanglingElse();
            IfChainVsElseIf();
            StringSwitchFallthrough();
            SwitchExpressionNonExhaustive();
            TernaryImplicitConversion();

        }

        static void IfElseLogicError()
        {
            int score = 85;
            bool isPassed;

            // BUG: logic error — score 85 > 60 should pass, but comparison is wrong
            // TODO: fix comparison to >=60 or to expected threshold
            isPassed = score > 90 ? true : false;

            // HINT: set breakpoint here and examine isPassed
            System.Console.WriteLine($"Passed? {isPassed}");
            // FIX: use (score >= 60) ? true : false; or simply score >= 60
        }

        static void SwitchFallthroughCompileError()
        {
            char grade = 'B';
            string message;

            switch (grade)
            {
                case 'A':
                    message = "Excellent";
                    break;
                case 'B':
                    message = "Good";
                    //break;
                // BUG: missing break causes CS0163 compile error in switch-case
                default:
                    message = "Needs Improvement";
                    break;
            }

            // TODO: insert break; after case 'B' block
            System.Console.WriteLine(message);
        }

        static void TernaryTypeMismatch()
        {
            int? maybe = null;
            // BUG: condition operator returns int? in one branch and string in the other
            // TODO: unify return types
            var result = maybe != null ? maybe : "n/a";

            // HINT: hover above result → see inferred type is object, but runtime may misbehave
            System.Console.WriteLine(result);
            // FIX: use maybe != null ? (object)maybe : "n/a"
        }

        static void DanglingElse()
        {
            int x = 5;

            // BUG: ambiguous else-binding – else attaches to inner if, not intended outer if
            if (x > 0)
                if (x % 2 == 0)
                    System.Console.WriteLine("Positive and even");
                else
                    System.Console.WriteLine("Odd"); // ambiguous: this else is for inner if only

            // HINT: add braces to properly group statements:
            //   if (x > 0) { if (x % 2 == 0) ... else ... }
            // FIX: use braces or restructure logic to avoid dangling‑else ambiguity
        }

        static void IfChainVsElseIf()
        {
            int grade = 75;
            string result = "Fail";

            // BUG: using separate if statements rather than an else-if ladder
            if (grade >= 60)
                result = "C";
            if (grade >= 70)
                result = "B";
            if (grade >= 85)
                result = "A";
            // In this logic, grade=75 sets result="C", then "B"; final result = "B"
            // If grade were 90, would set C->B->A resulting in "A", despite 90 being only one category
            System.Console.WriteLine(result);
            // HINT: debug by stepping through each if – else-if would exit after first true
            // FIX: chain using else if (grade >= 60) { ... } else if (grade >= 70) { ... }
        }

        static void StringSwitchFallthrough()
        {
            string color = "red";
            string output;

            switch (color)
            {
                case "red":
                    output = "warm";
                // BUG: missing break; C# prohibits implicit fall-through, this causes compile error CS0163
                case "blue":
                    output = "cool";
                    break;
                default:
                    output = "neutral";
                    break;
            }

            // HINT: error message will mention unreachable code or fallthrough
            System.Console.WriteLine(output);
            // FIX: add a break; after setting output for "red"
        }

        static void SwitchExpressionNonExhaustive()
        {
            DayOfWeek d = (DayOfWeek)7; // invalid enum value but compiles
            string mood = d switch
            {
                DayOfWeek.Monday => "Start",
                DayOfWeek.Friday => "Almost weekend"
                // BUG: missing _ or all enum arms → warning CS8509; at runtime, SwitchExpressionException thrown
            };

            System.Console.WriteLine(mood);
            // HINT: compiler emits warning CS8509; stepping into switch-expression shows where exception occurs
            // FIX: add `_ => "Unknown"` or handle all enum values comprehensively
        }

        static void TernaryImplicitConversion()
        {
            int a = 10, b = 20;

            // BUG: conditional result is inferred as int; assigning to byte x triggers type mismatch CS0029
            // TODO: explicit cast required for both branches
            byte x = (a > b) ? 10 : 20;
            System.Console.WriteLine(x);
            // HINT: hover on literal - type defaults to int. Cast to (byte)10 and (byte)20, or wrap ternary result
            // FIX: byte x = (byte)((a > b) ? 10 : 20);
        }
    }
}
