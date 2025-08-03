using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace csh_code_review_debug_demo
{
    /// <summary>
    /// InterfacesDemo - Demonstrates interface implementation, multiple interfaces, and common interface-related issues
    /// 
    /// Topics: Interface declaration, implementation, multiple interfaces, explicit implementation, casting
    /// 
    /// Bug markers:
    /// - BUG: Intentional error or bug
    /// - TODO: Steps to fix bug
    /// - HINT: Debugging guidance
    /// - FIX: Expected solution approach
    /// 
    /// DEBUGGING TIPS:
    /// - Use debugger to inspect object type vs interface reference
    /// - Pay attention to method accessibility and casting
    /// </summary>

    internal class InterfacesDemo
    {
        public static void Run()
        {
            IWorker worker = new Developer();
            worker.Work();

            //worker.Code(); 
            ((IDeveloper)worker).Code();

            IMultiRole person = new Consultant();
            person.Work();
            person.Consult();

            //((IWorker)person).Work();
        }

        interface IWorker
        {
            void Work();
        }

        interface IDeveloper
        {
            void Code(); // HINT: Check if the interface defines this method
        }

        class Developer : IWorker, IDeveloper
        {
            public void Work()
            {
                Console.WriteLine("Developer is working...");
            }

            public void Code()
            {
                Console.WriteLine("Developer is writing code...");
            }
        }

        interface IMultiRole
        {
            void Work();
            void Consult();
        }

        class Consultant : IMultiRole
        {
            public void Work()
            {
                Console.WriteLine("Consultant is working...");
            }

            public void Consult()
            {
                Console.WriteLine("Consultant is consulting...");
            }

            // BUG: Missing interface implementation
            // TODO: Uncomment to implement IWorker if needed
            //public void Code()
            //{
            //    Console.WriteLine("Consultant writes code.");
            //}

            // BUG: Wrong interface cast
            // TODO: Make sure interface is implemented
            // HINT: Use debugger to see actual type of person
        }

        // Explicit interface implementation to show accessibility constraints
        class ExplicitDeveloper : IWorker
        {
            void IWorker.Work()
            {
                Console.WriteLine("ExplicitDeveloper is working...");
            }
        }

        // Demonstrate interface inheritance
        interface ISeniorDeveloper : IWorker, IDeveloper
        {
            void ReviewCode();
        }

    }
}
