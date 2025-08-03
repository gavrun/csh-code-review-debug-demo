using Microsoft.VisualBasic;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using System.Threading;
using System.Xml;
using static System.Net.Mime.MediaTypeNames;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace csh_code_review_debug_demo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            Console.WriteLine("C# Code Review and Debug Demos");

            /* INSTRUCTIONS:
             1. Uncomment ONE demo at a time
             2. Set breakpoints in the demo classes code
             3. Use F5 to start debugging
             4. Fix the bugs you find
             5. Comment out the demo before moving to the next one
            */


            /* Fundamentals

            1. CsharpBasicsDemo - Variables, data types, operators, type conversion
            2. ControlFlowDemo - If /else, switch, ternary operators
            3. LoopsDemo - For, while, do -while, foreach, break, continue
            4. ArraysDemo - Single / multi - dimensional arrays, jagged arrays
            5. StringsDemo - String manipulation, formatting, StringBuilder
            6. MethodsDemo - Parameters, return types, overloading, ref/out
            */

            //CsharpBasicsDemo.Run();

            //ControlFlowDemo.Run();

            //LoopsDemo.Run();

            //ArraysDemo.Run();

            //StringsDemo.Run();

            //MethodsDemo.Run();


            /* Object-Oriented Programming

            7. ClassesObjectsDemo - Constructors, fields, properties, access modifiers
            8. InheritanceDemo - Base / derived classes, virtual/override, sealed
            9. InterfacesDemo - Interface implementation, multiple interfaces
            10. AbstractClassesDemo2 - Abstract classes vs interfaces
            11. PolymorphismDemo - Method overriding, operator overloading
            12. EncapsulationDemo - Properties, auto-properties, backing fields
             */

            //ClassesObjectsDemo.Run();

            //InheritanceDemo.Run();

            //InterfacesDemo.Run();

            //AbstractClassesDemo.Run();
            //AbstractClassesDemo2.Run();

            //PolymorphismDemo.Run();

            //EncapsulationDemo.Run();


            /* Collections & Data Structures

            13. ListsDemo - List<T>, ArrayList, capacity management
            14. DictionariesDemo - Dictionary<K, V>, HashTable, KeyValuePair
            15. StackQueueDemo - Stack<T>, Queue<T>, LIFO/FIFO operations
            16. HashSetDemo - Set operations, uniqueness constraints
            17. CustomCollectionsDemo - IEnumerable, ICollection implementations
             */

            //ListsDemo.Run();

            //DictionariesDemo.Run();

            //StackQueueDemo.Run();

            //HashSetDemo.Run();

            //CustomCollectionsDemo.Run();


            /* Advanced Language Features

            18. GenericsDemo2 - Generic classes, methods, constraints
            19. DelegatesDemo - Action, Func, Predicate, multicast delegates
            20. EventsDemo - Event handlers, custom events, EventArgs
            21. LambdasDemo - Lambda expressions, expression trees
            22. ExtensionMethodsDemo - Creating and using extension methods
            23. AnonymousTypesDemo - Anonymous types and dynamic
             */

            //GenericsDemo2.Run();
            //GenericsDemo2.Run();

            //DelegatesDemo.Run();

            //EventsDemo.Run();

            //LambdasDemo.Run();

            //ExtensionMethodsDemo.Run();

            //AnonymousTypesDemo.Run();


            /* Exception Handling & Debugging

            24. ExceptionsDemo - Try/catch/finally, custom exceptions
            25. NullHandlingDemo - Null reference exceptions, null operators
            26. DebuggingDemo - Breakpoints, watch windows, call stack
             */

            //ExceptionsDemo.Run();

            //NullHandlingDemo.Run();

            //DebuggingDemo.Run();

            //CallStackDemo.Run();


            /* LINQ & Data Operations

            27. LinqBasicsDemo - Query syntax vs method syntax
            28. LinqAdvancedDemo - GroupBy, Join, SelectMany
            29. LinqPerformanceDemo - Deferred execution, materialization
             */

            //LinqBasicsDemo.Run();

            //LinqAdvancedDemo.Run();

            //LinqPerformanceDemo.Run();


            /* Asynchronous Programming

            30. AsyncAwaitDemo - async/await patterns, Task<T>
            31. TasksDemo - Task.Run, continuations, cancellation
            32. ParallelDemo - Parallel.For, PLINQ, thread safety
             */

            // AsyncAwaitDemo.Run();

            // TasksDemo.Run();

            // ParallelDemo.Run();


            /* Memory & Performance

            33. ValueVsReferenceDemo - Stack vs heap, boxing/unboxing
            34. GarbageCollectionDemo - GC behavior, IDisposable, using statements
            35. MemoryLeaksDemo - Common memory leak patterns
            36. PerformancePitfallsDemo - String concatenation, collection resizing
             */

            // ValueVsReferenceDemo.Run();

            // GarbageCollectionDemo.Run();

            // MemoryLeaksDemo.Run();

            // PerformancePitfallsDemo.Run();



            /* File I/O & Serialization

            37. FileIODemo - File/Directory operations, streams
            38. SerializationDemo - JSON, XML, binary serialization
            39. StreamsDemo - MemoryStream, FileStream, StreamReader/Writer
             */

            // FileIODemo.Run();

            // SerializationDemo.Run();

            // StreamsDemo.Run();


            /* Advanced Patterns

            40. ReflectionDemo - Type inspection, dynamic invocation
            41. AttributesDemo - Custom attributes, attribute usage
            42. IndexersDemo - Creating and using indexers
            43. OperatorOverloadingDemo - Custom operators
            44. PatternMatchingDemo - Switch expressions, type patterns
             */

            // ReflectionDemo.Run();

            // AttributesDemo.Run();

            // IndexersDemo.Run();

            // OperatorOverloadingDemo.Run();

            // PatternMatchingDemo.Run();


            /* Common Bug Patterns

            45. OffByOneDemo - Array bounds, loop iterations
            46. ConcurrencyBugsDemo - Race conditions, deadlocks
            47. TypeConversionBugsDemo - Casting errors, overflow
            48. LogicErrorsDemo - Boolean logic mistakes, precedence
            49. ScopeVariableBugsDemo - Variable shadowing, closure issues
            50. CompilerWarningsDemo - Understanding and fixing warnings
             */


            /* Regular Expressions
             */

            //RegexDemo.Run();


            /*
             */

            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }
    }
}
