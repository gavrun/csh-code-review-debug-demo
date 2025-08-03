using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace csh_code_review_debug_demo
{
    /// <summary>
    /// AttributesDemo – Demonstrate custom attribute declaration, proper usage, and runtime reflection.
    ///
    /// Topics: custom Attribute class, AttributeUsage (targets, Inherited, AllowMultiple),
    /// named‐vs‐positional parameters, reflection (GetCustomAttributes, null safety),
    /// attribute inheritance and metadata inspection,
    /// compile‐time vs runtime errors in attribute syntax and application.
    ///
    /// Bug markers:
    /// - BUG: intentional compile or runtime error or logic flaw
    /// - TODO: steps to fix the bug
    /// - HINT: debugging guidance to locate issue
    /// - FIX: expected solution approach
    ///
    /// DEBUGGING TIPS:
    /// - Expand IntelliSense on the attribute class to see its constructor and named properties;
    /// - Inspect AttributeUsage flags in the Attribute class declaration;
    /// - Use Watch window to inspect return of GetCustomAttributes vs GetCustomAttribute;
    /// - Set breakpoints in reflection logic to see what metadata is actually returned.
    /// </summary>

    internal class AttributesDemo
    {
        public static void Run()
        {
            ClassAttributeInheritanceScenario();
            MultipleAttributeScenario();
            MissingPropertySetterScenario();
            ReflectionNullScenario();
        }

        // Inherited = false but expecting attribute on subclass
        private static void ClassAttributeInheritanceScenario()
        {
            var childType = typeof(ChildType);
            // If bug present, this will return 0 instead of inherited attribute
            var attrs = childType.GetCustomAttributes(typeof(SimpleClassAttribute), inherit: true);
            Console.WriteLine($"Found {attrs.Length} SimpleClassAttribute on ChildType.");
        }

        // AllowMultiple = false but applied twice—compile‐time error
        private static void MultipleAttributeScenario()
        {
            // BUG: Applying DuplicateUseAttribute twice on this method
            // Expected compile failure indicating only one instance allowed
            var method = typeof(ChildType).GetMethod(nameof(ChildType.DuplicateUseMethod));
            var attrs = method!.GetCustomAttributes(typeof(DuplicateUseAttribute), inherit: false);
            Console.WriteLine($"Found {attrs.Length} DuplicateUseAttribute on method.");
        }

        // Missing setter for named parameter—compile error
        private static void MissingPropertySetterScenario()
        {
            // BUG: Compiler fails because SimpleMethodAttribute lacks setter for Description
            // TODO: Add a public set accessor to fix
            // HINT: Look at definition of SimpleMethodAttributeDescriptionOnly
            var method = typeof(ChildType).GetMethod(nameof(ChildType.MethodWithDescriptionOnly));
            var attr = method!.GetCustomAttribute<SimpleMethodAttributeDescriptionOnly>(inherit: false);
            Console.WriteLine($"Description: {attr.Description}");
        }

        // Reflection returns null and cast throws NullReferenceException
        private static void ReflectionNullScenario()
        {
            var method = typeof(ChildType).GetMethod(nameof(ChildType.MethodWithoutAttr));
            // BUG: attr is null, but we cast without checking → runtime exception
            var attr = (SimpleMethodAttribute)method!.GetCustomAttribute(typeof(SimpleMethodAttribute), inherit: false)!;
            Console.WriteLine($"PositionalArg: {attr.PositionalArg}");
        }

        // Support types 

        // Attribute can only be applied to class or struct; inherited default = true, AllowMultiple = false
        // [AttributeUsage(AttributeTargets.Class)] → default Inherited=true and AllowMultiple=false 
        [AttributeUsage(AttributeTargets.Class)]
        public sealed class SimpleClassAttribute : System.Attribute
        {
            public string Info { get; }
            public SimpleClassAttribute(string info)
            {
                Info = info;
            }
        }

        // Demonstrate multiple attribute compile failure
        // bugs if attempted to use twice
        [AttributeUsage(AttributeTargets.Method, AllowMultiple = false)]
        public sealed class DuplicateUseAttribute : System.Attribute
        {
            public int Id { get; }
            public DuplicateUseAttribute(int id) => Id = id;
        }

        // Demonstrate missing setter for named property
        [AttributeUsage(AttributeTargets.Method)]
        public sealed class SimpleMethodAttributeDescriptionOnly : System.Attribute
        {
            public string PositionalArg { get; }
            public string Description { get; }
            public SimpleMethodAttributeDescriptionOnly(string positionalArg) => PositionalArg = positionalArg;
            // BUG: no set accessor for Description
            // FIX: add "public string Description { get; set; }" so Description can be assigned named
        }

        // Proper method attribute with setter
        [AttributeUsage(AttributeTargets.Method)]
        public sealed class SimpleMethodAttribute : System.Attribute
        {
            public string PositionalArg { get; }
            public string Description { get; set; }
            public SimpleMethodAttribute(string positionalArg) => PositionalArg = positionalArg;
        }

        // Child type for inheritance and demonstrating methods
        [SimpleClass("Applied on ChildType")]
        public class ChildType : BaseType
        {
            // Scenario 2: Only a single DuplicateUseAttribute allowed
            [DuplicateUse(7)]
            //[DuplicateUse(8)] // TODO: Uncomment second line to reproduce compile error
            public void DuplicateUseMethod() { }

            // Scenario 3: using attribute which lacks setter
            [SimpleMethodAttributeDescriptionOnly("value1", Description = "Test")]
            public void MethodWithDescriptionOnly() { }

            // Scenario 4: method with no attribute
            public void MethodWithoutAttr() { }
        }

        [SimpleClass("Applied on BaseType")]
        public class BaseType { }
    }
}
