using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace csh_code_review_debug_demo
{
    /// <summary>
    /// CSharpBasicsDemo – Variables, data types, operators and type conversion
    /// Topics: declaration (var vs explicit), numeric promotion, operator precedence, implicit & explicit cast, overflow behavior
    /// Bug markers:
    ///   • BUG: intentional compile/runtime/logic error
    ///   • TODO: what student should change to fix it
    ///   • HINT: debugging hint (watch variables, inspect values)
    ///   • FIX: the expected correct approach
    /// DEBUGGING TIPS:
    ///   • Place breakpoints inside each method
    ///   • Use Watch/Immediate to evaluate intermediate expressions
    ///   • Step‐into (F11) to inspect conversions, operator chaining, exception stack
    /// </summary>
 
    internal class CsharpBasicsDemo
    {
        public static void Run()
        {
            SyntaxError();
            VariablesAndOperators();
            OperatorPrecedence();
            ConversionExamples();
            ParseError();
            DivideByZero();
            OverflowExamples();
            NullReference();
        }

        private static void SyntaxError()
        {
            // BUG: missing semicolon → compile error
             //Console.WriteLine("This line has a syntax bug")  // BUG
            // TODO: add trailing semicolon
        }

        // Variables, promotion & operator precedence examples
        private static void VariablesAndOperators()
        {
            Console.WriteLine("== Variables & Operators ==");

            // valid explicit types
            int i = 5;
            int j = 2;

            // BUG: wrong logical/arith operator precedence → may miscompute
            bool wrongLogic = i + j > 6 & 10 / j == 5;
            // TODO: experiment by changing j to 4 or 1; switch & to &&
            // HINT: single '&' isn’t short‐circuit and precedence binds differently
            Console.WriteLine($"wrongLogic = {wrongLogic}");

            // FIX: use parentheses and logical‐AND
            bool correctLogic = (i + j > 6) && (10 / j == 5);
            Console.WriteLine($"correctLogic = {correctLogic}");

            // BUG: compile‑time error – uncomment to explore
            // byte b = 999999999;         // TODO: use valid range (0..255) or cast
            // HINT: causes CS0031 / overflow in constant
            // FIX: e.g. byte b = 200;

            Console.WriteLine();
        }

        private static void OperatorPrecedence()
        {
            Console.WriteLine("OperatorPrecedence demo:");
            int a = 5, b = 2;
            // BUG: uses bitwise &, not logical &&, and lacks parentheses
            bool bad = a + b > 6 & 10 / b == 5; // Evaluate in debug with different b values
            // TODO: change '&' to '&&' and add parentheses for clarity
            Console.WriteLine($"bad result = {bad}");

            // FIX:
            bool good = (a + b > 6) && (10 / b == 5);
            Console.WriteLine($"good result = {good}");
        }

        // Parsing and explicit conversions
        private static void ConversionExamples()
        {
            Console.WriteLine("== Type Conversion ==");

            string str = "123";
            object obj = str;
            // implicit conversion: safe
            string fromObj = (string)obj;

            // BUG: FormatException at runtime
            string bad = "XYZ";
            int parsedValue = int.Parse(bad);
            // TODO: change to int.TryParse
            // HINT: hover over 'bad' then run F5 to see exception thrown
            Console.WriteLine($"parsedValue = {parsedValue}");

            Console.WriteLine();
        }

        private static void ParseError()
        {
            Console.WriteLine("ParseError demo:");
            // BUG: FormatException at runtime
            string input = "not-a-number";
            int value = int.Parse(input);  // TODO: switch to int.TryParse for safety
            Console.WriteLine($"parsed = {value}");
        }

        // Checked vs unchecked overflow
        private static void OverflowExamples()
        {
            Console.WriteLine("== Conversion & Overflow ==");

            int big = 300;

            unchecked
            {
                sbyte wrapped = (sbyte)big;
                Console.WriteLine($"unchecked cast of 300 → sbyte = {wrapped}");
            }

            try
            {
                checked
                {
                    sbyte fail = (sbyte)big;  // BUG: throws OverflowException
                    Console.WriteLine($"checked cast result = {fail}");
                }
            }
            catch (OverflowException ex)
            {
                Console.WriteLine($"caught {ex.GetType().Name}");
                // DEBUG: watch 'big' to confirm it's outside sbyte range
            }

            Console.WriteLine();
        }

        private static void DivideByZero()
        {
            Console.WriteLine("\n--- Divide by Zero Example ---");
            int x = 10, y = 0;

            try
            {
                // BUG: Division by zero leads to exception
                int result = x / y;
                Console.WriteLine($"Result = {result} (should never get here)");
            }
            catch (DivideByZeroException ex)
            {
                Console.WriteLine($"Caught: {ex.GetType().Name} – {ex.Message}");
                Console.WriteLine("HINT: Always check divisor before dividing to avoid this runtime exception");
            }
        }

        private static void NullReference()
        {
            Console.WriteLine("\n--- Null Reference Example ---");
            string s = null;

            try
            {
                // BUG: Calling a member on a null string
                Console.WriteLine($"Length = {s.Length}");
            }
            catch (NullReferenceException ex)
            {
                Console.WriteLine($"Caught: {ex.GetType().Name} – {ex.Message}");
                Console.WriteLine("HINT: Use `s?.Length` or check for null before using reference types");
            }

            // FIX: Safe null-aware usage:
            Console.WriteLine($"Safe check (using null‑conditional): s?.Length = {s?.Length}");
        }

    }
}
