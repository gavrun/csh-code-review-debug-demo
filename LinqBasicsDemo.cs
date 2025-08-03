using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace csh_code_review_debug_demo
{
    /// <summary>
    /// LinqBasicsDemo - Demonstrates LINQ query vs extension method syntax
    ///
    /// Topics: LINQ query syntax, LINQ method (extension) syntax, deferred execution
    ///
    /// BUG markers:
    /// - BUG: Intentional error or bug
    /// - TODO: Steps to fix bug
    /// - HINT: Debugging guidance
    /// - FIX: Expected solution approach
    ///
    /// DEBUGGING TIPS:
    /// - Step through the LINQ expression tree to inspect what gets evaluated
    /// - Use the Immediate Window to evaluate query variables at different stages
    /// - Watch the data source list before and after modifications for deferred execution effects
    /// </summary>

    internal class LinqBasicsDemo
    {
        public static void Run()
        {
            QuerySyntaxExample();
            MethodSyntaxExample();
            DeferredExecutionExample();
        }

        private static void QuerySyntaxExample()
        {
            var people = new List<Person>
            {
                new Person("Alice", 28),
                new Person("Bob", 35),
                new Person("Cathy", 22),
                new Person("David", 40)
            };

            // Filter people older than 30 using query syntax
            var query = from p in people
                        where p.Age > 30
                        orderby p.Name
                        select $"{p.Name} ({p.Age})";

            Console.WriteLine("QuerySyntaxExample result:");
            foreach (var s in query)
            {
                Console.WriteLine(s);
            }
        }

        private static void MethodSyntaxExample()
        {
            var people = new List<Person>
            {
                new Person("Alice", 28),
                new Person("Bob", 35),
                new Person("Cathy", 22),
                new Person("David", 40)
            };

            // BUG: We used == instead of >, so no one will match
            // TODO: Change operator to >
            // HINT: Compare the filter logic in QuerySyntaxExample
            var result = people
                .Where(p => p.Age == 30)      // BUG: incorrect comparison
                .OrderBy(p => p.Name)
                .Select(p => $"{p.Name} ({p.Age})");

            Console.WriteLine("MethodSyntaxExample result:");
            foreach (var s in result)
            {
                Console.WriteLine(s);
            }
            // FIX: p => p.Age > 30
        }

        private static void DeferredExecutionExample()
        {
            var numbers = new List<int> { 1, 2, 3, 4 };

            // Define query to select even numbers
            var evenQuery = numbers.Where(n => n % 2 == 0);

            numbers.Add(6);
            numbers.Add(8);

            Console.WriteLine("DeferredExecutionExample result:");
            foreach (var val in evenQuery)
            {
                Console.WriteLine(val);
            }

            // BUG: If 'numbers' were null at defining or during enumeration, NullReferenceException
            // For demonstration, you could set numbers = null and rerun to see the exception
        }

        private class Person
        {
            public string Name { get; }
            public int Age { get; }

            public Person(string name, int age)
            {
                Name = name;
                Age = age;
            }
        }
    }
}
