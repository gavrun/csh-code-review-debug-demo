using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace csh_code_review_debug_demo
{
    /// <summary>
    /// StackQueue - Demonstrates LIFO and FIFO collection operations with common runtime and logic issues.
    ///
    /// Topics: Stack<T> Push, Pop, Peek; Queue<T> Enqueue, Dequeue, Peek; enumeration invalidation; order semantics
    ///
    /// Bug markers:
    /// - BUG: Intentional error or bug
    /// - TODO: Steps to fix bug
    /// - HINT: Debugging guidance
    /// - FIX: Expected solution approach
    ///
    /// DEBUGGING TIPS:
    /// - Use breakpoints to inspect stack.Count or queue.Count before operations.
    /// - Step into methods that throw InvalidOperationException to view call stack and exception details.
    /// - Watch for "Collection was modified" exceptions when altering a collection during enumeration.
    /// - Use conditional breakpoints to pause when index or count reaches certain thresholds.
    /// </summary>

    internal class StackQueueDemo
    {
        public static void Run()
        {
            PopFromEmptyStack();
            DequeueFromEmptyQueue();
            IterateStackWhileModifying();
            LogicUsingQueueForLifo();
        }

        // Pop from empty stack: expecting runtime exception
        private static void PopFromEmptyStack()
        {
            var stack = new Stack<int>();

            // BUG: Pop on empty stack causes InvalidOperationException
            // TODO: Run the line below to reproduce the runtime error
            try
            {
                var top = stack.Pop();   // BUG
                Console.WriteLine($"Top element is {top}");
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($"Caught: {ex.GetType().Name} – {ex.Message}");
                // HINT: Inspect 'stack' variable to see Count = 0 before Pop
            }

            // FIX: Use a count-check before popping:
            // if (stack.Count > 0) top = stack.Pop();
        }

        // Dequeue from empty queue: expecting runtime exception
        private static void DequeueFromEmptyQueue()
        {
            var queue = new Queue<string>();

            // BUG: Dequeue on empty queue causes InvalidOperationException
            // TODO: Uncomment the Dequeue call below to see the error
            try
            {
                var item = queue.Dequeue();  // BUG
                Console.WriteLine($"Dequeued item: {item}");
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($"Caught: {ex.GetType().Name} – {ex.Message}");
                // HINT: Use Watch to inspect queue.Count before calling Dequeue
            }

            // FIX: Protect with count-check:
            // if (queue.Count > 0) item = queue.Dequeue();
        }

        // Modify stack during foreach: expecting InvalidOperationException
        private static void IterateStackWhileModifying()
        {
            var stack = new Stack<int>();
            stack.Push(10);
            stack.Push(20);
            stack.Push(30);

            try
            {
                foreach (var element in stack)
                {
                    Console.WriteLine($"Element {element}");
                    // BUG: Modifying the collection while enumerating it
                    stack.Push(40);  // BUG
                    // HINT: This invalidates the enumerator
                }
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($"Caught: {ex.GetType().Name} – {ex.Message}");
                // HINT: The message typically says "Collection was modified"
            }

            // FIX: Avoid modifying while iterating; either iterate a snapshot:
            // foreach (var e in stack.ToArray()) …
        }

        // Using Queue<int> when LIFO order expected: logic bug demonstration
        private static void LogicUsingQueueForLifo()
        {
            var queue = new Queue<int>();
            queue.Enqueue(1);
            queue.Enqueue(2);
            queue.Enqueue(3);

            // We expected LIFO (3 then 2), but this gives FIFO (1 then 2)
            int first = queue.Dequeue();   // returns 1
            int second = queue.Dequeue();  // returns 2
            Console.WriteLine($"Dequeued in order: {first}, {second}");

            // BUG: Logical error — expecting LIFO behavior
            // HINT: Compare output to expected ordering
            // FIX: Use Stack<int> and Pop() for LIFO instead
        }
    }
}
