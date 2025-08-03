using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace csh_code_review_debug_demo
{
    /// <summary>
    /// LinqAdvancedDemo – Demonstrates GroupBy, Join, SelectMany usage with common pitfalls
    ///
    /// Topics: GroupBy (wrong key), Join (inner vs wrong sequence), SelectMany (flat vs nested)
    ///
    /// Bug markers:
    /// – BUG:    Intentional bad LINQ usage
    /// – TODO:   What to change
    /// – HINT:   Ask what runtime / sequence actually is
    /// – FIX:    How to fix it
    ///
    /// DEBUGGING TIPS:
    /// – Set breakpoints inside each LINQ expression
    /// – Inspect group.Key or anonymouse type payload in Watch
    /// – Step into λ with F10 to see execution flow
    /// </summary>
    
    internal class LinqAdvancedDemo
    {
        public static void Run()
        {
            GroupBy();
            Join();
            SelectMany();
        }

        private static void GroupBy()
        {
            var data = new[]
            {
                new Data { Category = "A", Value = 10 },
                new Data { Category = "B", Value = 20 },
                new Data { Category = "A", Value = 30 },
                new Data { Category = "C", Value = 40 }
            };

            // BUG: grouping by Value → wrong groups
            var groups = data.GroupBy(x => x.Value);

            // TODO: change to GroupBy(x => x.Category)
            // HINT: group.Key should reflect department/category
            foreach (var g in groups)
                Console.WriteLine($"Key = {g.Key}, Count = {g.Count()}");

            // FIX: data.GroupBy(x => x.Category)
        }

        private static void Join()
        {
            var customers = new[]
            {
                new Customer { Id = 1, Name = "Alice" },
                new Customer { Id = 2, Name = "Bob" }
            };

            var orders = new[]
            {
                new Order { OrderId = 101, CustomerId = 1, Amount = 50 },
                new Order { OrderId = 102, CustomerId = 3, Amount = 75 }
            };

            // BUG: joining orders to orders (wrong data source), results empty or duplicated
            var q = orders.Join(
                orders,
                o => o.CustomerId,
                o2 => o2.CustomerId,
                (o, o2) => new { o.OrderId, CustomerName = o2.CustomerId }
            );

            // TODO: use orders.Join(customers,…)
            // HINT: check “q” element type in Watch
            foreach (var x in q)
                Console.WriteLine($"Order {x.OrderId} → CustID {x.CustomerName}");

            // FIX: orders.Join(customers, o => o.CustomerId, c => c.Id,
            //     (o, c) => new { o.OrderId, CustomerName = c.Name })
        }

        private static void SelectMany()
        {
            var departments = new[]
            {
                new Department { Name = "HR", Employees = new[] { new Employee("Alice"), new Employee("Bob") } },
                new Department { Name = "IT", Employees = new[] { new Employee("Carol") } }
            };

            // BUG: Select returns IEnumerable<Employee[]> not flat list
            var all = departments.Select(d => d.Employees);

            // TODO: use SelectMany(d ⇒ d.Employees)
            // HINT: hover “all” variable – it’s array not Employee
            foreach (var emp in all)
                Console.WriteLine(emp.Name); // error: emp is array, not Employee

            // FIX: departments.SelectMany(d ⇒ d.Employees)
        }

        private class Data
        {
            public string Category;
            public int Value;
        }

        private class Customer
        {
            public int Id;
            public string Name;
        }

        private class Order
        {
            public int OrderId;
            public int CustomerId;
            public decimal Amount;
        }

        private class Department
        {
            public string Name;
            public Employee[] Employees;
        }

        private class Employee
        {
            public string Name;
            public Employee(string name) { Name = name; }
        }
    }
}
