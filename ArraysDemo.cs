using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace csh_code_review_debug_demo
{
    /// <summary>
    /// ArraysDemo – demonstrates single‑dimensional, multi‑dimensional, and jagged arrays,
    /// as well as related common bugs (off‑by‑one, null refs, index mismatches).
    /// Topics: single‑dimensional arrays, multi‑dimensional arrays, jagged arrays,
    /// off‑by‑one loops, null-reference exceptions.
    /// Bug markers:
    ///   – BUG: intentional error
    ///   – TODO: how to fix
    ///   – HINT: debugging tip
    ///   – FIX: expected resolution
    /// DEBUGGING TIPS:
    ///   – Use breakpoints inside examples; inspect array lengths and indices.
    ///   – Step through loops to catch out-of-bound and null-reference bugs.
    /// </summary>

    internal class ArraysDemo
    {
        public static void Run()
        {
            SingleDimensional_OutOfBounds();
            MultiDimensional_IndexMismatch();
            JaggedArray_NullSubarray();
            OffByOne_LoopError();
        }

        private static void SingleDimensional_OutOfBounds()
        {
            // BUG: using <= instead of < causes iteration past end
            int[] numbers = new int[5];
            for (int i = 0; i <= numbers.Length; i++)  // TODO: change to i < numbers.Length
                numbers[i] = i * 10;

            // FIX: use 'i < numbers.Length'
        }

        private static void MultiDimensional_IndexMismatch()
        {
            // BUG: outer loop uses GetLength(1), inner uses GetLength(0), swapped dimensions
            int[,] matrix = new int[3, 2];
            for (int row = 0; row < matrix.GetLength(1); row++)       // TODO: use GetLength(0)
                for (int col = 0; col < matrix.GetLength(0); col++)   // TODO: use GetLength(1)
                    matrix[row, col] = row + col;

            // FIX: swap row/col loops to match GetLength indexes
        }

        private static void JaggedArray_NullSubarray()
        {
            // BUG: inner arrays not initialized
            int[][] jagged = new int[3][];  // jagged[0..2] are null
            jagged[0][0] = 100;             // NullReferenceException

            // TODO: initialize subarrays, e.g. jagged[0] = new int[2];
        }

        private static void OffByOne_LoopError()
        {
            // BUG: using <= in a foreach-simulated loop with array length
            string[] names = new[] { "Alice", "Bob", "Charlie" };
            for (int j = 0; j <= names.Length; j++)   // TODO: change to j < names.Length
                Console.WriteLine(names[j]);

            // FIX: use 'j < names.Length'
        }
    }
}
