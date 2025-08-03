using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace csh_code_review_debug_demo
{
    /// <summary>
    /// TasksDemo - Demonstrates Task.Run, continuations, cancellation and associated pitfalls
    /// 
    /// Topics: async Task, Task.Run, Task continuations, await vs .Result/.Wait, capturing loop variables,
    ///         CancellationToken usage, Task cancellation, exception handling in async methods.
    /// 
    /// Bug markers:
    /// - BUG: Intentional error or bug
    /// - TODO: Steps to fix bug
    /// - HINT: Debugging guidance
    /// - FIX: Expected solution approach
    /// 
    /// DEBUGGING TIPS:
    /// - Set breakpoints inside each demo method to observe execution order.
    /// - Use the Tasks window and Call Stack to trace continuations.
    /// - Watch local variables like CancellationTokenSource, current index in loops.
    /// - Observe task statuses (RanToCompletion, Canceled, Faulted).
    /// - Step into async methods to see where exceptions occur.
    /// </summary>

    internal class TasksDemo
    {
        public static void Run()
        {
            TaskRunWithoutAwait();
            ContinuationClosureBug();
            CancellationBugDemo();
        }

        private static void TaskRunWithoutAwait()
        {
            // BUG: Starting an async task but not awaiting it
            Task.Run(async () =>
            {
                await Task.Delay(500);
                Console.WriteLine("Inside task (should finish before exiting).");
            });

            // TODO: Ensure task has finished before method returns
            Console.WriteLine("TaskRunWithoutAwait exiting method.");
            // HINT: .Wait() or await the Task itself
            // FIX: Assign the Task to a variable and either await it (if method made async) or .Wait() it
        }

        private static void ContinuationClosureBug()
        {
            var tasks = new List<Task>();
            for (int i = 1; i <= 3; i++)
            {
                // BUG: Loop variable 'i' is captured incorrectly in continuation
                tasks.Add(Task.Run(() =>
                {
                    Console.WriteLine($"Task #{i} starting.");  // Might print 4 for all tasks
                }));
            }

            Task.WhenAll(tasks).Wait();

            // HINT: Each iteration should capture a separate copy of 'i'
            // FIX:
            //     int copy = i;
            //     tasks.Add(Task.Run(() => Console.WriteLine($"Task #{copy} starting.")));
        }

        private static void CancellationBugDemo()
        {
            var cts = new CancellationTokenSource();
            CancellationToken token = cts.Token;

            var longRunning = Task.Run(async () =>
            {
                for (int i = 0; i < 5; i++)
                {
                    token.ThrowIfCancellationRequested();  // correct place to check
                    await Task.Delay(300, token);
                    Console.WriteLine($"Iteration {i + 1}");
                }
            }, token);

            cts.CancelAfter(700);  // Cancel after ~2 iterations

            try
            {
                longRunning.Wait();
            }
            catch (AggregateException ex)
            {
                // BUG: Aggregated exception hides OperationCanceledException if not handled properly
                foreach (var inner in ex.InnerExceptions)
                {
                    Console.WriteLine($"Caught exception type: {inner.GetType().Name}");
                }
            }

            Console.WriteLine("CancellationBugDemo done.");
            // HINT: Use await on longRunning instead of .Wait() in async method to see OperationCanceledException directly
            // FIX: Make the method async Task and use await longRunning instead of .Wait()
        }
    }
}
