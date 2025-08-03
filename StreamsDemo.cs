using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace csh_code_review_debug_demo
{
    /// <summary>
    /// StreamsDemo - Demonstrates FileStream, MemoryStream, StreamReader/StreamWriter usage along with common bugs.
    ///
    /// Topics: FileStream open/write, MemoryStream buffer handling, StreamReader/StreamWriter encoding & flushing
    ///
    /// Bug markers:
    /// - BUG: Intentional error or bug
    /// - TODO: Steps to fix bug
    /// - HINT: Debugging guidance
    /// - FIX: Expected solution approach
    ///
    /// DEBUGGING TIPS:
    /// - Set breakpoints on each stream operation
    /// - Examine exceptions and their stack traces
    /// - Inspect stream objects (e.g. CanWrite, CanRead, Position, Length)
    /// - Use VS Watch/Locals to check disposal, buffers, file locks, encodings
    /// </summary>

    internal class StreamsDemo
    {

        public static void Run()
        {
            FileStreamDemo();
            MemoryStreamDemo();
            ReaderWriterDemo();
        }

        private static void FileStreamDemo()
        {
            string path = "demo.txt";

            // BUG: FileStream left undisposed, causing 'file in use' on subsequent writes
            FileStream fs = File.Open(path, FileMode.Create, FileAccess.Write);
            byte[] data = System.Text.Encoding.UTF8.GetBytes("Hello Streams");
            fs.Write(data, 0, data.Length);
            // TODO: Fix by wrapping FileStream in a using block
            // HINT: After Run, try rerunning logs; hitting same file reuse causes IOException for locked file
            // FIX: using (var fs = File.Create(path)) { ... }
            fs.Close(); // manually closing is fragile, especially if exception thrown above

            // Write again to show exception due to still open handle
            FileStream fs2 = File.Open(path, FileMode.Open, FileAccess.Read);
            int b = fs2.ReadByte();
            System.Console.WriteLine((char)b);
            fs2.Dispose();
        }

        private static void MemoryStreamDemo()
        {
            // BUG: MemoryStream disposed BEFORE reading its content
            MemoryStream ms = new MemoryStream();
            byte[] msg = System.Text.Encoding.ASCII.GetBytes("Memory stream!");
            ms.Write(msg, 0, msg.Length);
            ms.Dispose();  // disposing before reading

            // TODO: Fix by repositioning Dispose() after reading
            // HINT: Inspect exception thrown when stepping through the code (ObjectDisposedException)
            // FIX: ms.Position = 0; var data = ms.ToArray() or wrap in using (ms)
            ms.Position = 0;                      // this will throw because already disposed
            byte[] buffer = new byte[msg.Length];
            int read = ms.Read(buffer, 0, buffer.Length);
            System.Console.WriteLine(System.Text.Encoding.ASCII.GetString(buffer, 0, read));
        }

        private static void ReaderWriterDemo()
        {
            string path = "textdemo.txt";
            // BUG: StreamWriter content not flushed or closed before StreamReader reads
            using (var writer = new System.IO.StreamWriter(path))
            {
                // Using default encoding (UTF-8 BOM) while reader expects ASCII
                writer.Write("Line1\nLine2");
                // TODO: Fix by calling writer.Flush() or disposing writer before reader
                // HINT: Debug by checking file size on disk after Run – may be zero if not flushed
                // FIX: writer.Close(); or use 'using' so disposal flushes automatically
            }

            // Reader uses ASCII, mismatch with UTF-8 BOM will include BOM character
            using (var reader = new System.IO.StreamReader(path, System.Text.Encoding.ASCII))
            {
                string all = reader.ReadToEnd();
                System.Console.WriteLine($"Read: {all}");
            }
        }
    }
}
