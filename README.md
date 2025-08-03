# csh-code-review-debug-demo


**Code Review & Debugging Demo project** is a console application designed as a comprehensive training playground full of intentionally broken C# code.


## Project Overview

This is an **educational tool** for students learning to debug and read C# code in **Visual Studio**.

It contains dozens of specialized C# demo classes. Each class targets one C# topic and includes runnable methods with intentional typos, errors, bugs, and logic mistakes.

This application is not designed to compile and run as-is. Almost all classes **do not compile or run out of the box** — they are designed to break, throw exceptions, and to have bugs, so students can practice debugging.

Students are expected to:
- Optionally **exclude** class files **from project** for simplicity.
- **Uncomment one demo class at a time** in the `Program.Main` entry point.
- **Uncomment one method at a time** in the `TopicDemo.Run()` wrapper method.
- **Inspect the code** and check compile-time errors.
- **Set breakpoints** in the corresponding spots.
- **Run the application** in **Debug mode** (F5).
- **Inspect variables and step through the code** and check run-time errors.
- **Fix issues** marked in code.
- **Comment out** demo class and method before moving to the next one.


## Demo Classes Template

```
namespace csh_code_review_debug_demo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            // demo place holder
            TopicDemo.Run();

            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }
    }
}
```

```
namespace csh_code_review_debug_demo
{
    /// <summary>
    ///
    /// [Topic Name] - [Brief Description] 
    /// 
    /// Topics: [list specific concepts covered]
    /// 
    /// Bug markers:
    /// - BUG: Intentional error or bug
    /// - TODO: Steps to fix bug
    /// - HINT: Debugging guidance
    /// - FIX: Expected solution approach
    /// 
    /// DEBUGGING TIPS:
    /// - [Specific debugging tips for this topic]
    ///
    /// </summary>
    
    internal class [Topic]Demo
    {
        public static void Run()
        {
            DemoMethod();
        }

        private static void DemoMethod()
        {
            // Code examples with various issues
        }

        // Local classes and methods which help implementing a demo
    }
}
```


## Extensible Subjects Roadmap

```
Fundamentals

CsharpBasicsDemo - Variables, data types, operators, type conversion
ControlFlowDemo - If/else, switch, ternary operators
LoopsDemo - For, while, do-while, foreach, break, continue
ArraysDemo - Single/multi-dimensional arrays, jagged arrays
StringsDemo - String manipulation, formatting, StringBuilder
MethodsDemo - Parameters, return types, overloading, ref/out

Object-Oriented Programming

ClassesObjectsDemo - Constructors, fields, properties, access modifiers
InheritanceDemo - Base/derived classes, virtual/override, sealed
InterfacesDemo - Interface implementation, multiple interfaces
AbstractClassesDemo - Abstract classes vs interfaces
PolymorphismDemo - Method overriding, operator overloading
EncapsulationDemo - Properties, auto-properties, backing fields

Collections and Data Structures

ListsDemo - List<T>, ArrayList, capacity management
DictionariesDemo - Dictionary<K,V>, HashTable, KeyValuePair
StackQueueDemo - Stack<T>, Queue<T>, LIFO/FIFO operations
HashSetDemo - Set operations, uniqueness constraints
CustomCollectionsDemo - IEnumerable, ICollection implementations

Advanced Language Features

GenericsDemo - Generic classes, methods, constraints
DelegatesDemo - Action, Func, Predicate, multicast delegates
EventsDemo - Event handlers, custom events, EventArgs
LambdasDemo - Lambda expressions, expression trees
ExtensionMethodsDemo - Creating and using extension methods
AnonymousTypesDemo - Anonymous types and dynamic

Exception Handling Techniques

ExceptionsDemo - Try/catch/finally, custom exceptions
NullHandlingDemo - Null reference exceptions, null operators
DebuggingDemo - Breakpoints, watch windows, call stack

LINQ and Data Operations

LinqBasicsDemo - Query syntax vs method syntax
LinqAdvancedDemo - GroupBy, Join, SelectMany
LinqPerformanceDemo - Deferred execution, materialization

Asynchronous Programming

AsyncAwaitDemo - async/await patterns, Task<T>
TasksDemo - Task.Run, continuations, cancellation
ParallelDemo - Parallel.For, PLINQ, thread safety

Memory and Performance

ValueVsReferenceDemo - Stack vs heap, boxing/unboxing
GarbageCollectionDemo - GC behavior, IDisposable, using statements
MemoryLeaksDemo - Common memory leak patterns
PerformancePitfallsDemo - String concatenation, collection resizing

File I/O and Serialization

FileIODemo - File/Directory operations, streams
SerializationDemo - JSON, XML, binary serialization
StreamsDemo - MemoryStream, FileStream, StreamReader/Writer

Advanced Patterns

ReflectionDemo - Type inspection, dynamic invocation
AttributesDemo - Custom attributes, attribute usage
IndexersDemo - Creating and using indexers
OperatorOverloadingDemo - Custom operators
PatternMatchingDemo - Switch expressions, type patterns

Common Anti/Bug Patterns

OffByOneDemo - Array bounds, loop iterations
ConcurrencyBugsDemo - Race conditions, deadlocks
TypeConversionBugsDemo - Casting errors, overflow
LogicErrorsDemo - Boolean logic mistakes, precedence
ScopeVariableBugsDemo - Variable shadowing, closure issues
CompilerWarningsDemo - Understanding and fixing warnings
```

More topics and classes will be added.