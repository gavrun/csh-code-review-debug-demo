using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace csh_code_review_debug_demo
{
    /// <summary>
    /// Exceptions - Try/catch/finally, custom exceptions
    ///
    /// Topics: try/catch, specific vs general catch, finally blocks, exception propagation,
    ///          custom exception classes, resource disposal patterns
    ///
    /// Bug markers:
    /// ‌‌ - BUG: Intentional error or bug
    /// ‌‌ - TODO: Steps to fix bug
    /// ‌‌ - HINT: Debugging guidance
    /// ‌‌ - FIX: Expected solution approach
    ///
    /// DEBUGGING TIPS:
    /// ⁃ Set Visual Studio to break on all thrown exceptions (first‑chance)
    /// ⁃ Step into exception‑throwing code to inspect call stack
    /// ⁃ Hover or watch exception objects to examine Message, StackTrace, InnerException
    /// ⁃ Use “Exception Settings” (Debug → Windows) to tune catches
    /// </summary>

    internal class ExceptionsDemo
    {
        public static void Run()
        {
            DivisionByZero();
            NullDereference();
            CustomExceptionExample();
            ResourceCleanup();

            //try { DivisionByZero(); } catch { }
            //try { NullDereference(); } catch { }
            //try { CustomExceptionExample(); } catch { }
            //try { ResourceCleanup(); } catch { }
        }

        private static void DivisionByZero()
        {
            int numerator = 42;
            int denominator = 0;  // BUG: denominator = 0 triggers DivideByZeroException
            // TODO: wrap the below division in a try/catch or validate denominator beforehand
            // HINT: Set breakpoint on exception throw or enable first‑chance exception break
            int result = numerator / denominator;
            Console.WriteLine($"Result: {result}");
        }

        private static void NullDereference()
        {
            string text = null;
            // BUG: calling .ToUpper() on null reference causes NullReferenceException
            // TODO: Check for null (e.g. text != null) before calling method
            // HINT: Use debugger to inspect variable `text` at runtime
            string upper = text.ToUpper();
            Console.WriteLine($"Upper: {upper}");
        }

        private static void CustomExceptionExample()
        {
            // BUG: missing parentheses when throwing custom exception (compile error)
            // TODO: fix by invoking constructor properly
            // HINT: Remember to include constructor arguments if class defines none default
            throw new InvalidOperationCustomException;  // FIX: `throw new InvalidOperationCustomException("Error occurred");`
        }

        private static void ResourceCleanup()
        {
            var res = new DummyResource();
            try
            {
                res.Use();
                // BUG: Forgot to dispose resource in finally or using block
                // TODO: add `finally { res.Dispose(); }` or use `using` statement
                // HINT: Watch for handles or open file descriptors not released in debugger
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Caught: {ex.Message}");
            }
            // end of method: resource res is never disposed on success path
        }
    }

    internal class InvalidOperationCustomException : Exception
    {
        public InvalidOperationCustomException(string message) : base(message) { }
    }

    internal class DummyResource : IDisposable
    {
        private bool _inUse;
        public void Use()
        {
            if (_inUse) throw new InvalidOperationException("Resource already in use");
            _inUse = true;
        }

        public void Dispose()
        {
            if (_inUse)
            {
                _inUse = false;
            }
        }
    }
}
