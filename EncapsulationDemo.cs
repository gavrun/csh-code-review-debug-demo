using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace csh_code_review_debug_demo
{
    /// <summary>
    /// Encapsulation – property-based access to fields, auto-properties, backing fields, 
    /// access modifiers, validation, read-only/write-only, property side effects. 
    /// 
    /// Topics: auto-properties; manual properties with backing fields; validation logic in setters; 
    /// different access modifiers; read-only vs write-only properties.
    /// 
    /// Bug markers:
    /// - BUG: Intentional implementation error or mis-encapsulation
    /// - TODO: Steps to fix the bug
    /// - HINT: Debugging recommendation
    /// - FIX: Describe how to correct the issue
    /// 
    /// DEBUGGING TIPS:
    /// - Set breakpoints inside each property setter/getter to observe value flow.
    /// - Inspect backing field vs auto-property values in the Locals/Watch window.
    /// - Use Immediate Window to try setting property values and see validation logic in action.
    /// - Observe compilation errors caused by wrong access modifiers or recursive calls.
    /// </summary>

    internal class EncapsulationDemo
    {
        public static void Run()
        {
            AutoProperty();
            BackingField();
            ValidationProperty();
            AccessModifierProperty();
        }

        private static void AutoProperty()
        {
            Console.WriteLine("\n-- AutoProperty Demo --");
            var obj = new AutoProp();
            // BUG: Intended to auto initialize to 100 but default is 0
            // TODO: change initializer or constructor
            // HINT: check declared default value of auto property
            // FIX: set public int Value { get; set; } = 100;
            Console.WriteLine($"Expected Value=100, Actual Value={obj.Value}");
        }

        private static void BackingField()
        {
            Console.WriteLine("\n-- BackingField Demo --");
            var obj = new BackingProp();
            try
            {
                obj.Value = 5;
            }
            catch (StackOverflowException)
            {
                Console.WriteLine("BUG: infinite recursion as property setter calls itself instead of backing field.");
            }
            obj._value = 5;
            Console.WriteLine($"Raw field assigned; Getter returns {obj.Value}");
        }

        private static void ValidationProperty()
        {
            Console.WriteLine("\n-- ValidationProperty Demo --");
            var obj = new ValidatedProp();
            try
            {
                obj.NonNegative = -10;
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Caught expected exception: {ex.Message}");
            }
            obj.NonNegative = 20;
            Console.WriteLine($"Property set to {obj.NonNegative}");
        }

        private static void AccessModifierProperty()
        {
            Console.WriteLine("\n-- AccessModifierProperty Demo --");
            var obj = new AccessModProp();
            obj.InternalValue = 15;
            Console.WriteLine($"InternalValue set/read from same assembly = {obj.InternalValue}");
            // TODO: try setting obj.PrivateValue = 30; causes compile-time error
            // HINT: look at setter accessibility of PrivateValue
            Console.WriteLine($"PrivateValue getter only = {obj.PrivateValue}");
        }

        private class AutoProp
        {
            // BUG: missing initial value; reader expected to see 100
            // TODO: initialize property in declaration or constructor
            // FIX: public int Value { get; set; } = 100;
            public int Value { get; set; }
        }

        private class BackingProp
        {
            public int _value; // public for demonstration
            public int Value
            {
                get
                {
                    return Value;   // BUG: infinite recursion (should return _value)
                }
                set
                {
                    // BUG: setter assigns property rather than backing field
                    // TODO: fix setter to assign `_value = value;`
                    Value = value;
                }
            }
        }

        private class ValidatedProp
        {
            private int _nonNeg;
            public int NonNegative
            {
                get
                {
                    return _nonNeg;
                }
                set
                {
                    // BUG: uses wrong comparison; > should be < 0
                    // TODO: correct the validation logic
                    if (value > 0)
                        _nonNeg = value;
                    else
                        throw new ArgumentException("NonNegative must be >= 0");
                    // FIX: change condition to “if (value >= 0)”
                }
            }
        }

        private class AccessModProp
        {
            // public get; internal set
            public int InternalValue { get; internal set; }

            private int _priv;
            // BUG: private setter means outside code can't assign PrivateValue
            public int PrivateValue
            {
                get
                {
                    return _priv;
                }
                private set
                {
                    _priv = value;
                }
            }

            public AccessModProp()
            {
                PrivateValue = 99;  // fine within class
            }
        }
    }
}
