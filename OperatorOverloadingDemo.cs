using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace csh_code_review_debug_demo
{
    /// <summary>
    /// OperatorOverloading – Demonstrates how to define and use custom operators in a user-defined struct,
    /// including arithmetic (+, unary -), equality (==, !=), and conversion operators.
    ///
    /// Topics: operator keyword, static binary and unary operators, matching == and !=, overriding Equals/GetHashCode,
    /// implicit conversion pitfalls.
    ///
    /// Bug markers:
    /// - BUG: Intentional error or bug
    /// - TODO: Steps to fix bug
    /// - HINT: Debugging guidance
    /// - FIX: Expected correct solution approach
    ///
    /// DEBUGGING TIPS:
    /// - Set breakpoints inside operator overloads.
    /// - Use Watches/Locals to inspect operand fields.
    /// - Compile with warnings enabled to catch missing !=/Equals pair.
    /// </summary>

    internal class OperatorOverloadingDemo
    {
        public static void Run()
        {
            AdditionOperatorBug();
            EqualityOperatorBug();
            ConversionOperatorBug();
        }

        private static void AdditionOperatorBug()
        {
            var c1 = new Complex(1, 2);
            var c2 = new Complex(3, 4);
            var result = c1 + c2;
            Console.WriteLine(result);
            // BUG: '+' operator incorrectly combines fields (should preserve order).
            // TODO: Swap calculations or fix formula.
            // HINT: Check both Real and Imag parts in the result.
            // FIX: new Complex(c1.Real + c2.Real, c1.Imag + c2.Imag)
        }

        private static void EqualityOperatorBug()
        {
            var a = new Complex(5, 6);
            var b = new Complex(5, 6);
            bool isEq = a == b;
            Console.WriteLine(isEq);
            // BUG: operator == is overloaded but operator != is missing – breaks consistency
            // TODO: Add operator != matching isEq = !(a == b)
            // HINT: Compiler warning advises to implement != alongside ==
            // FIX: public static bool operator !=(Complex x, Complex y) => !(x == y);
        }

        private static void ConversionOperatorBug()
        {
            Complex converted = 2.9;
            Console.WriteLine(converted);
            // BUG: implicit conversion from double truncates fractional part
            // TODO: Consider explicit conversion or rounding
            // HINT: Double's decimal portion gets lost by casting to int
            // FIX: Use explicit operator double→Complex or round: new Complex((int)Math.Round(d), 0)
        }

        private struct Complex
        {
            public int Real { get; }
            public int Imag { get; }

            public Complex(int real, int imag)
            {
                Real = real;
                Imag = imag;
            }

            public static Complex operator +(Complex left, Complex right)
            {
                // For AdditionOperatorBug, imagine this is implemented wrong intentionally:
                return new Complex(right.Real, left.Imag);  // BUG intentional
            }

            public static Complex operator -(Complex operand)
                => new Complex(-operand.Real, -operand.Imag);

            public static bool operator ==(Complex left, Complex right)
            {
                return left.Real == right.Real && left.Imag == right.Imag;
            }

            // NOTE: operator != is intentionally omitted in EqualityOperatorBug

            public override bool Equals(object obj)
                => obj is Complex other && this == other
                // BUG: This default works only if == is correct
                ;

            public override int GetHashCode()
                => HashCode.Combine(Real, Imag);

            public static implicit operator Complex(double value)
                => new Complex((int)value, 0); // BUG: drops fractional part

            public override string ToString()
                => $"{Real} + {Imag}i";
        }
    }
}
