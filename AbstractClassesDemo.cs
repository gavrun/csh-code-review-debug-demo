using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace csh_code_review_debug_demo
{
    /// <summary>
    /// AbstractClasses - Abstract classes vs interfaces
    /// 
    /// Topics: abstract classes, abstract methods, inheritance, interface implementation
    /// 
    /// Bug markers:
    /// - BUG: Intentional error or bug
    /// - TODO: Steps to fix bug
    /// - HINT: Debugging guidance
    /// - FIX: Expected solution approach
    /// 
    /// DEBUGGING TIPS:
    /// - Set breakpoints on abstract class methods and observe method calls via derived types
    /// - Check interface vs abstract class use cases
    /// </summary>

    internal class AbstractClassesDemo
    {
        public static void Run()
        {
            Animal dog = new Dog();
            dog.Speak();
            dog.Eat();

            Animal cat = new Cat();
            cat.Speak();
            cat.Eat();

            IWorker worker = new Robot();
            worker.Work();
            worker.Report();

            IWorker lazyWorker = new LazyHuman();
            lazyWorker.Work(); // BUG: Wrong behavior (doesn't work and report)
            lazyWorker.Report();

            Animal brokenAnimal = new BrokenCat();
            brokenAnimal.Speak(); // TODO: NotImplementedException
        }

        abstract class Animal
        {
            public Animal()
            {
                Console.WriteLine("Animal constructor called");
            }

            public abstract void Speak();

            public virtual void Eat()
            {
                Console.WriteLine("Animal eats generic food");
            }
        }

        class Dog : Animal
        {
            public override void Speak()
            {
                Console.WriteLine("Dog says: Woof");
            }

            public override void Eat()
            {
                Console.WriteLine("Dog eats kibble");
            }
        }

        class Cat : Animal
        {
            public override void Speak()
            {
                Console.WriteLine("Cat says: Meow");
            }

            // Uses base Eat()
        }

        class BrokenCat : Animal
        {
            // BUG: Missing Speak() implementation
            // TODO: Implement abstract Speak() to avoid runtime failure
            public override void Speak()
            {
                throw new NotImplementedException("Speak() not yet implemented"); // TODO: Throws at runtime
            }
        }

        interface IWorker
        {
            void Work();

            void Report()
            {
                Console.WriteLine("Default Report: Worker completed a task.");
            }
        }

        class Robot : IWorker
        {
            public void Work()
            {
                Console.WriteLine("Robot assembling components");
            }

            // Uses default Report()
        }

        class LazyHuman : IWorker
        {
            public void Work()
            {
                // BUG: Does not actually do anything
                Console.WriteLine("Human is procrastinating"); 
            }

            public void Report()
            {
                ;
            }
        }
    }
}
