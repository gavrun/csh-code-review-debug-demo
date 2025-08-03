using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace csh_code_review_debug_demo
{
    /// <summary>
    /// InheritanceDemo - Demonstrates inheritance concepts and common mistakes
    /// 
    /// Topics: Base/derived classes, method hiding vs overriding, virtual/override, sealed classes, base keyword, type casting
    /// 
    /// Bug markers:
    /// - BUG: Intentional error or bug
    /// - TODO: Steps to fix bug
    /// - HINT: Debugging guidance
    /// - FIX: Expected solution approach
    /// 
    /// DEBUGGING TIPS:
    /// - Use breakpoints to inspect which method gets called at runtime
    /// - Use "Immediate Window" or "Watch" to explore casting behavior
    /// </summary>

    internal class InheritanceDemo
    {
        public static void Run()
        {
            Logger logger = new FileLogger();
            logger.Log("Starting process...");

            Logger another = new Logger();
            // FileLogger fileLogger = (FileLogger)another;
            // fileLogger.SaveToFile("result.txt");

            AuditLogger auditLogger = new AuditLogger();
            auditLogger.Log("Action taken.");
            auditLogger.LogWithBase("Action taken.");

            // SecureLogger secureLogger = new SecureLogger();
        }

        class Logger
        {
            public virtual void Log(string message)
            {
                Console.WriteLine($"[Logger] {message}");
            }
        }

        class FileLogger : Logger
        {
            // BUG: Missing 'override' causes method hiding
            // TODO: Add 'override' keyword
            // HINT: This method hides base.Log and leads to unexpected output when accessed via base reference
            public new void Log(string message)
            {
                Console.WriteLine($"[FileLogger] Writing to file: {message}");
            }

            public void SaveToFile(string filename)
            {
                Console.WriteLine($"[FileLogger] Saved log to {filename}");
            }
        }

        class AuditLogger : Logger
        {
            // FIX: Proper use of 'override' for dynamic dispatch
            public override void Log(string message)
            {
                Console.WriteLine($"[AuditLogger] AUDIT: {message}");
            }

            public void LogWithBase(string message)
            {
                // Demonstrates use of base keyword
                base.Log(message);
            }
        }

        sealed class SecureLogger
        {
            public void Log(string message)
            {
                Console.WriteLine($"[SecureLogger] {message}");
            }
        }

        // BUG: Cannot inherit from sealed class
        // TODO: Remove inheritance from sealed class
        class InsecureLogger : SecureLogger
        {
        }

    }
}
