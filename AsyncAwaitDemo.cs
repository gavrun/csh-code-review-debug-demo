using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace csh_code_review_debug_demo
{
    /// <summary>
    /// AsyncAwaitDemo – Demonstrates async/await patterns, Task<T>, deadlock, and exception propagation
    ///
    /// Topics: async Task, async Task&lt;T&gt;, async void, awaiting, blocking calls, exception handling
    ///
    /// Bug markers:
    /// - BUG: Intentional async bug
    /// - TODO: Steps to fix bug
    /// - HINT: Debugging guidance
    /// - FIX: Expected solution approach
    ///
    /// DEBUGGING TIPS:
    /// - Set breakpoints inside async methods to follow continuations.
    /// - Use “Tasks” window or Call Stack while debugging to inspect in-flight tasks.
    /// - Look for unobserved exceptions thrown in async void methods.
    /// </summary>

    internal class AsyncAwaitDemo
    {
        public static void Run()
        {
            // Only one demo method at a time can be uncommented for debugging.
            // Comment out others before uncommenting.

            // AsyncVoidBug();
            // AsyncTaskDeadlock();
            // var r = AsyncExceptionHandling();
            // var v = AsyncReturnNullTask();
        }

        static async void AsyncVoidBug()
        {
            // BUG: async void never returns a Task and hides exceptions
            // TODO: Change signature to async Task to allow awaiting.
            // HINT: Uncaught exceptions may crash via TaskScheduler.UnobservedTaskException.
            // FIX: Replace ‘async void’ with ‘async Task’.
            await System.Threading.Tasks.Task.Delay(10);
            throw new System.InvalidOperationException("Simulated failure in async void");
        }

        static async Task AsyncTaskDeadlock()
        {
            // BUG: Blocking on Task.Result inside async method causes potential deadlock
            // TODO: Use await instead of .Result to avoid blocking the synchronization context.
            // HINT: Deadlocks often occur in UI or ASP.NET contexts with single-threaded synchronization.
            // FIX: Use await and async all the way.
            await System.Threading.Tasks.Task.Delay(10);
            // Intentional bug:
            var ms = System.Threading.Tasks.Task.Delay(10).Result;
            // This will deadlock in certain synchronization contexts.
            await System.Threading.Tasks.Task.Delay(10);
        }

        static async Task AsyncExceptionHandling()
        {
            // BUG: Catching generic Exception may hide issues.
            // TODO: Catch specific exception type thrown in inner Task.
            // HINT: Observe inner exception traits in debugger.
            // FIX: Catch ArgumentException instead of Exception.
            try
            {
                await System.Threading.Tasks.Task.Run(() => throw new System.ArgumentException("Async task error"));
            }
            catch (System.Exception)
            {
                System.Console.WriteLine("Caught generic exception");
            }
        }

        static async Task<int> AsyncReturnNullTask()
        {
            // BUG: Returning await null will get NullReferenceException
            // TODO: Return a valid Task<int> or Task.FromResult(…).
            // HINT: Break at the await line – the Task being awaited is null.
            // FIX: Initialize the Task or avoid awaiting null.
            System.Threading.Tasks.Task<int> t = null;
            return await t;
        }
    }
}
