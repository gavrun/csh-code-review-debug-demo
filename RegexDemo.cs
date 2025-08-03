using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace csh_code_review_debug_demo
{
    /// <summary>
    /// RegexDemo - Demonstrates common bugs, exceptions, and performance pitfalls when working with regular expressions in C#.
    ///
    /// Topics: Greedy vs. Lazy quantifiers, catastrophic backtracking, invalid patterns, lack of timeout, null input issues.
    ///
    /// Bug markers:
    /// - BUG: Intentional error or pitfall in regex usage.
    /// - TODO: Steps to fix the bug.
    /// - HINT: Debugging guidance.
    /// - FIX: Expected solution or best practice.
    ///
    /// DEBUGGING TIPS:
    /// - Use Watch/QuickWatch to inspect Match.Groups and input length during timeouts.
    /// - Set breakpoints and step into Regex.Match to observe backtracking behavior (can be slow).
    /// - Use Immediate window to test Regex.IsMatch with sample patterns.
    /// - Use Try‑Catch to catch RegexParseException and inspect Exception.Offset.
    /// </summary>

    internal class RegexDemo
    {
        public static void Run()
        {
            GreedyVsLazyQuantifier();
            CatastrophicBacktrackingIssue();
            InvalidPatternBug();
            TimeoutDemo();
            NullInputBug();
        }

        private static void GreedyVsLazyQuantifier()
        {
            // BUG: Using greedy .* causes match to span too much
            string input = "<tag>first</tag><tag>second</tag>";
            var pattern = "<tag>(.*)</tag>"; // greedy - will capture from first <tag> to last </tag>
            var m = Regex.Match(input, pattern);
            Console.WriteLine($"Captured (greedy): '{m.Groups[1].Value}'");

            // TODO: Change to lazy quantifier to isolate inner content
            // FIX: "<tag>(.*?)</tag>"
            pattern = "<tag>(.*?)</tag>";
            m = Regex.Match(input, pattern);
            Console.WriteLine($"Captured (lazy): '{m.Groups[1].Value}'");

            // HINT: Greedy (.*) consumes as much as possible; lazy (.*?) backtracks earlier.
        }

        private static void CatastrophicBacktrackingIssue()
        {
            // BUG: Pattern (a+)+ is ReDoS/vulnerable to catastrophic backtracking
            var pattern = @"^(a+)+$";
            string input = new string('a', 20) + "x"; // no final 'x' match – triggers super‑exponential backtracking
            var regex = new Regex(pattern);
            try
            {
                var sw = Stopwatch.StartNew();
                var m = regex.IsMatch(input);
                sw.Stop();
                Console.WriteLine($"Backtracking result: {m}, elapsed: {sw.ElapsedMilliseconds} ms");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Exception: {ex.Message}");
            }

            // TODO: Refactor pattern to avoid nested quantifiers
            // FIX: use atomic grouping or (?:a)+c explicit boundaries instead
            // e.g. @"^(?>a+)+$" or better still @"^a+$" if you're validating only 'a's
        }

        private static void InvalidPatternBug()
        {
            // BUG: Using invalid regex group name triggers RegexParseException
            var badPattern = @"(?<a.>)";
            try
            {
                Regex.IsMatch("test", badPattern);
            }
            catch (RegexParseException ex)
            {
                Console.WriteLine($"Parse error at offset {ex.ErrorOffset}: {ex.Message}");
                // TODO: Rename group to valid identifier (starts with letter/underscore, alphanumeric)
                // FIX: @"(?<aDot>...)" instead of @"(?<a.>)"
            }
        }

        private static void TimeoutDemo()
        {
            // BUG: Missing timeout on Regex.Match for untrusted input
            var pattern = @"^(a+)+$"; // vulnerable pattern
            var badInput = new string('a', 300) + "x";
            try
            {
                var regex = new Regex(pattern); // no timeout
                var sw = Stopwatch.StartNew();
                var m = regex.IsMatch(badInput);
                sw.Stop();
                Console.WriteLine($"Match returned in {sw.ElapsedMilliseconds} ms");
            }
            catch (RegexMatchTimeoutException tex)
            {
                Console.WriteLine($"Timeout after {tex.Input.Length} chars");
            }

            // TODO: always specify RegexOptions and a timeout when pattern may take long
            // FIX: new Regex(pattern, RegexOptions.None, TimeSpan.FromMilliseconds(500));
        }

        private static void NullInputBug()
        {
            // BUG: Passing null as input string throws ArgumentNullException
            string input = null;
            string pattern = ".*";
            try
            {
                var m = Regex.Match(input, pattern); // will throw
                Console.WriteLine(m.Length);
            }
            catch (ArgumentNullException ex)
            {
                Console.WriteLine("Null input not allowed: " + ex.ParamName);
            }

            // TODO: guard against null input before calling Regex
            // FIX: input ??= string.Empty; or throw ArgumentException with user-friendly message
        }
    }
}
