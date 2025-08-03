using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace csh_code_review_debug_demo
{
    /// <summary>
    ///
    /// GarbageCollectionDemo – Demonstrates GC behavior, Dispose pattern misuse, using-statement vs leak
    ///
    /// Topics: nondeterministic finalizer, IDisposable pattern, GC.SuppressFinalize optimization, resource leak via missing dispose, using statement
    ///
    /// Bug markers:
    /// - BUG: intentional resource/dispose misuse or omission
    /// - TODO: what student should fix in this example
    /// - HINT: guidance for debugging or hints
    /// - FIX: expected best practice or solution
    ///
    /// DEBUGGING TIPS:
    /// - Set breakpoints in Dispose(bool), finalizers (~Class)
    /// - Use GC.Collect(); GC.WaitForPendingFinalizers(); to observe finalizer behavior
    /// - Inspect static counters to see when resources are freed or leaked
    ///
    /// </summary>

    internal class GarbageCollectionDemo
    {
        public static void Run()
        {
            DisposableLeakExample();
            FinalizerOnlyExample();
            DisposePatternExample();
        }

        private static void DisposableLeakExample()
        {
            // no dispose: exposes leak of unmanaged-like resource
            // BUG: LeakWithoutDispose is never disposed
            LeakWithoutDispose leak = new LeakWithoutDispose();
            leak.DoWork();

            leak = null;
            GC.Collect();
            GC.WaitForPendingFinalizers();     // force GC to show lack of cleanup
        }

        private static void FinalizerOnlyExample()
        {
            // BUG: OnlyFinalizer relies solely on finalizer – cleanup is non‑deterministic / may run late or never
            // HINT: breakpoint on finalizer to see when it runs; consider .NET Core behavior at process end
            OnlyFinalizer obj = new OnlyFinalizer();
            obj.DoWork();
            obj = null;

            GC.Collect();
            GC.WaitForPendingFinalizers();
        }

        private static void DisposePatternExample()
        {
            // BUG: missing SuppressFinalize – finalizer still runs despite Dispose
            using (BuggyDisposable bug = new BuggyDisposable())
            {
                bug.DoWork();
            }
            // Expect finalizer still executed – inefficiency & redundant cleanup
            GC.Collect();
            GC.WaitForPendingFinalizers();

            // FIX: proper Dispose pattern – Dispose(bool) + GC.SuppressFinalize
            // HINT: compare finalizer calls in output
            using (FixedDisposable good = new FixedDisposable())
            {
                good.DoWork();
            }
            GC.Collect();
            GC.WaitForPendingFinalizers();
        }

        // Simulates allocation of big managed buffer that should be released via Dispose
        private class LeakWithoutDispose
        {
            private byte[] largeBuffer = new byte[50_000_000]; // ~50MB
            public void DoWork() { Console.WriteLine("Working and leaking buffer of size " + largeBuffer.Length); }
            // no Dispose or finalizer – memory only released when object collected
        }

        // Relies only on finalizer for cleanup
        private class OnlyFinalizer
        {
            private byte[] _data = new byte[10_000_000];
            public void DoWork() => Console.WriteLine("OnlyFinalizer doing work");
            ~OnlyFinalizer()
            {
                Console.WriteLine("OnlyFinalizer finalizer running – data cleanup");
                // TODO: (student) add IDisposable implementation or using support
            }
        }

        // Implements IDisposable but BUG: does not call GC.SuppressFinalize(this)
        private class BuggyDisposable : IDisposable
        {
            private bool _disposed;
            private byte[] _buffer = new byte[20_000_000];
            public void DoWork() { Console.WriteLine("BuggyDisposable working"); }

            public void Dispose()
            {
                Dispose(true);
                // BUG: missing GC.SuppressFinalize(this) can cause finalizer to run unnecessarily
            }

            protected virtual void Dispose(bool disposing)
            {
                if (_disposed) return;
                if (disposing)
                {
                    Console.WriteLine("BuggyDisposable disposing managed resources");
                    _buffer = null;
                }
                _disposed = true;
            }

            ~BuggyDisposable()
            {
                Console.WriteLine("BuggyDisposable finalizer running");
                Dispose(false);
            }
        }

        // Proper dispose pattern with finalizer and SuppressFinalize
        private class FixedDisposable : IDisposable
        {
            private bool _disposed;
            private byte[] _buffer = new byte[20_000_000];

            public void DoWork() { Console.WriteLine("FixedDisposable working"); }

            public void Dispose()
            {
                Dispose(true);
                GC.SuppressFinalize(this); // recommended in Dispose pattern
            }

            protected virtual void Dispose(bool disposing)
            {
                if (_disposed) return;
                if (disposing)
                {
                    Console.WriteLine("FixedDisposable disposing managed resources");
                    _buffer = null;
                }
                // If there were unmanaged resources, release them here
                _disposed = true;
            }

            ~FixedDisposable()
            {
                Console.WriteLine("FixedDisposable finalizer running");
                Dispose(false);
            }
        }
    }
}
