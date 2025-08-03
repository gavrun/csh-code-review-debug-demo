using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace csh_code_review_debug_demo
{
    /// <summary>
    /// 
    /// IndexersDemo - Creating and using indexers
    /// 
    /// Topics: indexers, this[], encapsulation, bounds checking
    /// 
    /// Bug markers:
    /// - BUG: Intentional error or bug
    /// - TODO: Steps to fix bug
    /// - HINT: Debugging guidance
    /// - FIX: Expected solution approach
    /// 
    /// DEBUGGING TIPS:
    /// - Step into indexer methods to inspect access logic
    /// - Watch out for array bounds and index mismatches
    /// - Use breakpoints in get/set to observe behavior
    /// 
    /// </summary>

    internal class IndexersDemo
    {
        public static void Run()
        {
            IndexerBug();
        }

        private static void IndexerBug()
        {
            var bookShelf = new BookShelf(3);

            // BUG: Accessing index out of range
            bookShelf[0] = "Clean Code";
            bookShelf[1] = "The Pragmatic Programmer";
            bookShelf[2] = "Design Patterns";
            bookShelf[3] = "Refactoring"; // BUG: Index out of bounds

            Console.WriteLine(bookShelf[1]);
        }
    }

    internal class BookShelf
    {
        private string[] books;

        public BookShelf(int size)
        {
            books = new string[size];
        }

        public string this[int index]
        {
            get
            {
                // BUG: No bounds checking
                return books[index];
            }
            set
            {
                // TODO: Add index bounds validation
                books[index] = value;
            }
        }
    }
}
