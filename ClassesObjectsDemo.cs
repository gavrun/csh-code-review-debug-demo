using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace csh_code_review_debug_demo
{
    /// <summary>
    /// ClassesObjectsDemo - demonstrates constructors, fields, properties, access modifiers
    /// Topics: constructors; fields; properties; access modifiers
    /// Bug markers:
    /// - BUG: intentional error
    /// - TODO: what the student should do
    /// - HINT: how to debug it
    /// - FIX: expected solution
    ///
    /// DEBUGGING TIPS:
    /// - Use the debugger (F5) and watch locals to compare 'this.field' vs 'parameter'
    /// - Step into property-setter or method to see where logic diverges
    /// - Hover over compile errors in Visual Studio (error codes like CS0272)
    /// </summary>

    internal class ClassesObjectsDemo
    {
        public static void Run()
        {
            ConstructorMissingAssignmentExample();
            RuntimeNullReferenceExample();
            PropertySetterLogicExample();

            // Uncomment the next line to see a **compile‑time** error due to access modifier:
            AccessModifierCompileErrorExample();
        }

        private static void ConstructorMissingAssignmentExample()
        {
            var p = new Person("Alice", 30);
            // BUG: ‘Name’ was never assigned in constructor → still null
            // TODO: add `this.Name = name;` in the ctor
            // HINT: check Locals/Watch to inspect `p.Name` after instantiation
            // FIX: assign field in constructor
            Console.WriteLine(p.Name.Length); // <-- runtime NullReferenceException
        }

        private static void ConstructorInitializationBugExample()
        {
            Console.WriteLine("[Constructor example]");
            // BUG: field 'age' is never assigned in constructor
            var person = new Person("Eve"); // TODO: fix constructor so Age is initialized correctly
            // HINT: Step into GetInfo() to see that age is always 0 despite being passed to constructor
            Console.WriteLine(person.GetInfo()); // Expected "Eve is 30 years old."

            // FIX:
            // public Person(string name, int age)
            // {
            //     this.Name = name;
            //     this.age = age;
            // }
        }

        private static void RuntimeNullReferenceExample()
        {
            var p = new Person("Bob", 25);
            // FIX: after fixing ctor, Name is non-null → this works:
            Console.WriteLine(p.Name.ToUpper());
        }

        private static void PropertySetterLogicExample()
        {
            var p = new Person("Carol", 20);
            p.SetAge(30);
            // Unexpected: Age still 20
            // BUG: `SetAge` doesn’t update Age
            // TODO: change code to `Age = age;`
            // HINT: put a breakpoint in SetAge and inspect locals/this.Age
            // FIX: use direct assignment instead of the stray comparison or no-op
            Console.WriteLine($"Age after SetAge(30): {p.Age}");
        }

        private static void PropertyAutoSetterBugExample()
        {
            Console.WriteLine("[Property example]");
            var bank = new BankAccount { Balance = -100 }; // BUG: setter allows negative balance
                                                           // TODO: make setter prevent negative values
                                                           // HINT: Try setting a negative amount, then inspect Balance property in Watch
            Console.WriteLine($"Balance is {bank.Balance:C}"); // Unexpected: -100.00

            // FIX: set accessor should throw or clamp on negative
            // public decimal Balance
            // {
            //     get => _balance;
            //     set
            //     {
            //         if (value < 0) throw new ArgumentOutOfRangeException(...);
            //         _balance = value;
            //     }
            // }
        }

        private static void AccessModifierCompileErrorExample()
        {
            var p = new Person("Dave", 40);
            // BUG: cannot assign to the property, setter is private → compile error CS0272
            // TODO: either remove private set or expose a method like SetAge()
            p.Age = 41;
        }

        private class Person
        {
            public string Name;
            public int Age { get; private set; }

            public Person(string name, int age)
            {
                Age = age;
                // BUG: missing `this.Name = name;`
                // TODO: assign the parameter to the field
                // HINT: press F10 or F11 to step through ctor
                // FIX: this.Name = name;
            }

            public string GetInfo()
                => $"{Name} is {age} years old.";

            public void SetAge(int age)
            {
                // BUG: wrong logic — Age never updated
                // TODO: replace the buggy logic with `Age = age;`
                // HINT: inspect value of local `age` and `this.Age` in debugger
                // FIX: Age = age;
            }
        }

        private class Container
        {
            public string Label { get; private set; }
            public string _labelField; // BUG: should be private or readonly

            public void SetLabelViaMethod(string text)
            {
                Label = text.ToUpper(); // property applies rule
                _labelField = text;     // bypasses logic
            }
        }

        private class BankAccount
        {
            private decimal _balance;

            public decimal Balance
            {
                get => _balance;
                set
                {
                    // BUG: no validation, allows negative
                    _balance = value;
                }
            }
        }
    }
}
