using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace csh_code_review_debug_demo
{
    /// <summary>
    ///
    /// Abstract Classes vs Interfaces – demonstrate how to define and implement abstract classes and interfaces, and the differences between them.
    ///
    /// Topics: interface definition, abstract class, implementing interface vs inheriting abstract class, explicit interface implementation, method hiding vs override, casting/polymorphism.
    ///
    /// Bug markers:
    /// - BUG: Intentional error or misuse of features
    /// - TODO: What the student must change to fix the issue
    /// - HINT: Debug guidance (breakpoints, type inspection, compiler message)
    /// - FIX: Correct implementation approach
    ///
    /// DEBUGGING TIPS:
    /// - Set breakpoints on Work() calls to inspect the runtime type.
    /// - Examine compiler errors like “does not implement interface member” or “must declare override.”
    /// - Use Call Stack and Watch windows to trace whether interface or overridden methods execute.
    /// </summary>

    internal class AbstractClassesDemo2
    {
        public static void Run()
        {
            InterfaceImplementationExample();
            AbstractClassOverrideExample();
            ExplicitInterfaceMethodExample();
            MethodHidingExample();
        }

        static void InterfaceImplementationExample()
        {
            Console.WriteLine("1) InterfaceImplementationExample:");

            IWorker w = new CompleteWorker();
            w.Work();

            // BUG: Uncommenting the next line causes compile-time error: IncompleteWorker does not implement IWorker.Work()
            // TODO: add public void Work() implementation inside IncompleteWorker
            // HINT: Check compiler error CS0535 and implement the method correctly
            // var w2 = new IncompleteWorker();
        }

        static void AbstractClassOverrideExample()
        {
            Console.WriteLine("2) AbstractClassOverrideExample:");

            AbstractWorker aw = new DerivedCompleteWorker();
            aw.Work();

            // BUG: Uncommenting the next line leads to compile-time error CS0534: DerivedIncompleteWorker does not implement inherited abstract member AbstractWorker.Work()
            // TODO: add 'public override void Work()' in DerivedIncompleteWorker
            // var aw2 = new DerivedIncompleteWorker();
        }

        static void ExplicitInterfaceMethodExample()
        {
            Console.WriteLine("3) ExplicitInterfaceMethodExample:");

            var ew = new ExplicitWorker();

            ew.Work();               // Calls the public Work() – not the interface method
            ((IWorker)ew).Work();    // Calls explicit interface implementation

            // BUG: Swapping call order or forgetting cast changes behavior
            // HINT: Set breakpoints inside both methods to see which one executes
        }

        static void MethodHidingExample()
        {
            Console.WriteLine("4) MethodHidingExample:");

            BaseWorker hidden = new HiddenWorker();
            BaseWorker proper = new OverrideWorker();

            hidden.Work();   // Calls BaseWorker.Work(), because HiddenWorker hid instead of overriding
            proper.Work();   // Calls OverrideWorker.Work() – the proper override

            // BUG: Using 'new' hides base method, not overrides it
            // TODO: replace 'new' with 'override' in HiddenWorker definition
            // HINT: Compare compiler warning CS0108 with CS0114 for override
        }
    }

    interface IWorker
    {
        void Work();
    }

    abstract class AbstractWorker
    {
        public abstract void Work();
    }

    class CompleteWorker : IWorker
    {
        public void Work()
        {
            Console.WriteLine("CompleteWorker working via interface implementation.");
        }
    }

    class IncompleteWorker : IWorker
    {
        // BUG: Missing Work() method implementation
        // TODO: add "public void Work()"
        // HINT: Visual Studio should flag error like:
        //       'IncompleteWorker' does not implement interface member 'IWorker.Work'
        // FIX: Implement Work(): Console.WriteLine(...)
    }

    class DerivedIncompleteWorker : AbstractWorker
    {
        // BUG: Missing override of abstract Work()
        // TODO: add "public override void Work()"
        // HINT: Compiler CS0534 indicates unimplemented abstract member
        // FIX: override the method and provide behavior
    }

    class DerivedCompleteWorker : AbstractWorker
    {
        public override void Work()
        {
            Console.WriteLine("DerivedCompleteWorker working via abstract class override.");
        }
    }

    class ExplicitWorker : IWorker
    {
        // Explicit interface implementation – not visible on the public surface
        void IWorker.Work()
        {
            Console.WriteLine("ExplicitWorker working via explicit interface implementation.");
        }

        public void Work()
        {
            Console.WriteLine("ExplicitWorker.Work() – class method, not interface.");
        }
    }

    abstract class BaseWorker
    {
        public virtual void Work()
        {
            Console.WriteLine("BaseWorker default Work()");
        }
    }

    class HiddenWorker : BaseWorker
    {
        // BUG: Uses new instead of override – hides the base method
        // TODO: change 'new void Work()' to 'public override void Work()'
        // FIX: proper override – ensures polymorphic behavior
        public new void Work()
        {
            Console.WriteLine("HiddenWorker hiding Work(), not overriding.");
        }
    }

    class OverrideWorker : BaseWorker
    {
        public override void Work()
        {
            Console.WriteLine("OverrideWorker overriding Work() properly.");
        }
    }
}
