using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace csh_code_review_debug_demo
{
    /// <summary>
    /// File I/O Demo - file and directory operations, streams, encoding, exception handling
    /// Topics: FileStream, StreamWriter, StreamReader, Directory, Path, exceptions
    /// 
    /// Bug markers:
    /// - BUG: Intentional error or bug
    /// - TODO: Steps to fix bug
    /// - HINT: Debugging guidance
    /// - FIX: Expected solution approach
    /// 
    /// DEBUGGING TIPS: Set breakpoints after writes, list temp folder contents, inspect file handles using Call Stack/Output/Watch
    /// </summary>

    internal class FileIODemo
    {
        public static void Run()
        {
            //var temp = Path.GetTempPath();  // e.g. "C:\Users\<user>\AppData\Local\Temp\"
            //Console.WriteLine(temp);
            //Debugger.Break();

            WriteAndReadFile();
            FileNotFoundExample();
            DirectoryOperations();
            StreamDisposalExample();
            LargeFileStreamingExample();
        }

        private static void WriteAndReadFile()
        {
            

            string path = Path.Combine(Path.GetTempPath(), "demo.txt");
            // BUG: FileStream opened without using/disposing causes file handle to remain locked
            FileStream fs = new FileStream(path, FileMode.Create, FileAccess.Write);
            StreamWriter writer = new StreamWriter(fs);
            writer.Write("Hello, file demo!");

            // TODO: Fix by properly disposing before attempting to read
            // HINT: The file may still be locked; reading too soon causes IOException
            // FIX: Wrap FileStream and StreamWriter in `using` or call Dispose/Flush
            writer.Flush();
            writer.Close();
            fs.Close();

            string content = File.ReadAllText(path);
            // CLEAN: No Console.WriteLine – verifying content via debugger
        }

        private static void FileNotFoundExample()
        {
            string missing = Path.Combine(Path.GetTempPath(), "likely_not_here.txt");
            try
            {
                // BUG: Reading a file that doesn’t exist throws FileNotFoundException
                string txt = File.ReadAllText(missing);
            }
            catch (FileNotFoundException)
            {
                // TODO: Provide fallback or informative error
                // HINT: Check if variable `missing` points to an unexpected name/location
                // FIX: if (!File.Exists(missing)) { File.WriteAllText(missing, "default"); }
            }
        }

        private static void DirectoryOperations()
        {
            string tempDir = Path.Combine(Path.GetTempPath(), "DemoDirectory");
            Directory.CreateDirectory(tempDir);
            File.WriteAllText(Path.Combine(tempDir, "child.txt"), "child");

            // BUG: Directory.Delete without recursive flag throws IOException if not empty
            Directory.Delete(tempDir);

            // TODO: Delete non-empty directories properly
            // HINT: Use overload with `recursive: true`
            // FIX: Directory.Delete(tempDir, recursive: true);
        }

        private static void StreamDisposalExample()
        {
            string path = Path.Combine(Path.GetTempPath(), "leak.txt");
            // BUG: FileStream not wrapped in using – potential resource leak
            FileStream fs = File.Open(path, FileMode.Create);
            StreamWriter wr = new StreamWriter(fs);
            wr.WriteLine("Some content");

            // TODO: Ensure stream and writer are disposed
            // HINT: Breakpoint inside using block shows proper disposal
            // FIX:
            // using (var file = File.Open(path, FileMode.Create))
            // using (var writer = new StreamWriter(file)) { writer.WriteLine("Some content"); }

            wr.Dispose();
            fs.Dispose();
        }

        private static void LargeFileStreamingExample()
        {
            string big = Path.Combine(Path.GetTempPath(), "bigfile.txt");
            // Prepare a large file (~10 MB)
            File.WriteAllText(big, new string('x', 10_000_000));

            // BUG: File.ReadAllText on a large file causes high memory usage
            string all = File.ReadAllText(big);

            // TODO: Stream and process in chunks or per line
            // HINT: Use `File.OpenRead` and `StreamReader.ReadLine()` or buffer
            // FIX:
            // using (var sr = File.OpenText(big))
            // {
            //     string line;
            //     while ((line = sr.ReadLine()) != null)
            //     {
            //         // process line
            //     }
            // }
        }
    }
}
