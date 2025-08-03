using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace csh_code_review_debug_demo
{
    /// <summary>
    /// ReflectionDemo – Type inspection and dynamic invocation
    ///
    /// Topics: System.Type.GetType, typeof, Activator.CreateInstance, MethodInfo.Invoke, BindingFlags,
    ///         PropertyInfo.GetValue/SetValue, read‑only vs writable properties, null results from reflection
    ///
    /// Bug markers:
    /// - BUG: Intentional error or bug
    /// - TODO: Steps to fix the bug
    /// - HINT: Debugging guidance
    /// - FIX: Expected solution approach
    ///
    /// DEBUGGING TIPS:
    /// - After GetType or GetMethod, inspect returned Type or MethodInfo before use: it may be null.
    /// - Set a breakpoint right after Activator.CreateInstance or Invoke to inspect exceptions.
    /// - Use immediate/watch to inspect BindingFlags values and type names.
    /// </summary>

    internal class ReflectionDemo
    {
        public static void Run()
        {
            InspectType();
            InvokeMethod();
            InvokeHiddenMember();
            ModifyProperty();
        }

        // Intentional single-bug design per example method

        static void InspectType()
        {
            // BUG: Wrong type name yields Type.GetType returning null
            string typeName = "csh_code_review_debug_demo.SampleClas"; // TODO: correct the class name string
            Type t = Type.GetType(typeName);
            // HINT: GetType returns null if the type name is misspelled or namespace is off
            Console.WriteLine(t.FullName); // FIX: correct spell or fully qualified name to avoid null
        }

        static void InvokeMethod()
        {
            Type t = typeof(SampleClass);
            object instance = Activator.CreateInstance(t);
            // BUG: Looking for SayHello() with no parameters; actual method signature requires a single string
            MethodInfo mi = t.GetMethod("SayHello", Type.EmptyTypes);
            if (mi == null)
            {
                Console.WriteLine("Method not found – inspect parameter list");
                return;
            }
            object result = mi.Invoke(instance, null);
            // HINT: Missing arguments causes TargetParameterCountException
            Console.WriteLine(result.ToString()); // FIX: call GetMethod("SayHello", new[] { typeof(string) }) and pass new object[] { "student" }
        }

        static void InvokeHiddenMember()
        {
            Type t = typeof(SampleClass);
            object instance = Activator.CreateInstance(t);
            // BUG: Didn’t include BindingFlags.NonPublic, so private method is not returned
            MethodInfo mi = t.GetMethod("SecretMessage", BindingFlags.Instance | BindingFlags.Public);
            if (mi == null)
            {
                Console.WriteLine("SecretMessage not found – adjust binding flags");
                return;
            }
            var msg = mi.Invoke(instance, null);
            // HINT: Null MethodInfo means reflection couldn't find it
            Console.WriteLine(msg); // FIX: use BindingFlags.Instance | BindingFlags.NonPublic
        }

        static void ModifyProperty()
        {
            Type t = typeof(SampleClass);
            object instance = Activator.CreateInstance(t);
            // BUG: Attempting to write to a read‑only property triggers exception
            PropertyInfo pi = t.GetProperty("ReadOnlyValue");
            // TODO: verify pi.CanWrite before calling SetValue
            pi.SetValue(instance, 999);
            // HINT: Setting a property without a setter causes TargetException
            Console.WriteLine(pi.GetValue(instance)); // FIX: use writable property "Value" or add setter
        }
    }

    // Helper class used by ReflectionDemo
    internal class SampleClass
    {
        public string Name { get; set; } = "Default";

        public int Value { get; set; } = 42;

        public int ReadOnlyValue { get; } = 100;

        public string SayHello(string recipient)
        {
            return $"Hello, {recipient}!";
        }

        private string SecretMessage()
        {
            return "This is a secret.";
        }

        public void UnusedMethod(string foo)
        {
            return;
        }
    }
}
