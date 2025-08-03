using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace csh_code_review_debug_demo
{
    /// Topics:
    ///   Event handler leaks — lapsed listeners
    ///   Unmanaged resource leaks — missing Dispose
    ///   Static-rooted objects — root leaks
    ///   Closure captures — captured‑local leaks
    ///   Unbounded collection growth — accidental retention
    ///
    /// Bug markers:
    ///   BUG: Denotes an intentional memory‑leak problem
    ///   TODO: The student must implement fixing code
    ///   HINT: Guidance for debugging the issue
    ///   FIX: The expected solution outline
    ///
    /// DEBUGGING TIPS:
    ///   Run this demo in Visual Studio Memory Profiler or dotnet-gcdump
    ///   Capture two memory snapshots before & after each Run* method
    ///   Look for growing object counts or pinned GUI/event roots
    ///   Watch GC.Collect-mark‑and‑compact before/after iterations
    ///   Use diagnostic GC dump to trace roots in heap
    ///
    /// Instructions:
    ///   Uncomment one Run* call in Run(), rebuild, and debug memory
    ///   Fix the BUG as per markers, then re‑run and verify no growth
    /// </summary>

    internal class MemoryLeaksDemo
    {
        public static void Run()
        {
            RunEventHandlerLeak();
            RunUnmanagedResourceLeak();
            RunStaticRootLeak();
            RunClosureCaptureLeak();
            RunCollectionGrowthLeak();
        }

        private static void RunEventHandlerLeak()
        {
            // BUG: subscribers never unsubscribe => the publisher retains them.
            // HINT: snapshot the heap after creation to see many Subscriber objects.
            // FIX: implement IDisposable on Subscriber or use weak events; unsubscribe.
            var publisher = new EventPublisher();

            for (int i = 0; i < 5000; i++)
            {
                var subscriber = new Subscriber(publisher);
                // TODO: fix by disposing subscriber or call publisher.E -= Handler.
            }

            GC.Collect();
            GC.WaitForPendingFinalizers();
            Thread.Sleep(20);

            Console.WriteLine("EventHandlerLeak – count of subscribers in publisher: " +
                publisher.SubscriberCount);
        }

        private static void RunUnmanagedResourceLeak()
        {
            // BUG: FileStream and StreamWriter are not disposed; OS handles leak.
            // HINT: observe handle count via Process Explorer or checking GC roots.
            // FIX: wrap streams in using or call Dispose() explicitly.
            for (int i = 0; i < 1000; i++)
            {
                var fs = new FileStream(Path.GetTempFileName(), FileMode.Create);
                var sw = new StreamWriter(fs);
                sw.WriteLine("Line " + i);
                // TODO: sw.Dispose(); fs.Dispose(); or better: using (var sw = ...)
            }

            GC.Collect();
            GC.WaitForPendingFinalizers();
            Thread.Sleep(20);

            Console.WriteLine("UnmanagedResourceLeak – finished loop; OS handles likely leaked");
        }

        private static void RunStaticRootLeak()
        {
            // BUG: static list holds references to LargeObject objects forever.
            // HINT: memory snapshot shows growing list anchored by GC roots.
            // FIX: clear the static list or avoid holding references in static state.
            for (int i = 0; i < 10000; i++)
            {
                var obj = new LargeObject(i);
                StaticHolder.Hold(obj);
            }

            GC.Collect();
            GC.WaitForPendingFinalizers();
            Thread.Sleep(20);

            Console.WriteLine("StaticRootLeak – static object count: " + StaticHolder.Count);
        }

        private static void RunClosureCaptureLeak()
        {
            // BUG: each lambda captures the outer 'listener' variable (strong reference).
            // HINT: check targets of callback delegates via memory snapshot.
            // FIX: capture just the needed id (value type) instead of whole object.
            var callbacks = new List<Action>();
            List<Listener> items = new List<Listener>();

            foreach (var id in Enumerable.Range(1, 5000))
            {
                var listener = new Listener(id);
                items.Add(listener);

                callbacks.Add(() => Console.WriteLine(listener.Id));
                // TODO: change to: var copy = id; callbacks.Add(() => Console.WriteLine(copy));
            }

            items = null;

            GC.Collect();
            GC.WaitForPendingFinalizers();
            Thread.Sleep(20);

            Console.WriteLine("ClosureCaptureLeak – callbacks still reference " +
                callbacks.Count(cb => cb.Target != null) + " listener targets");
        }

        private static void RunCollectionGrowthLeak()
        {
            // BUG: cache grows without bounds; always retains Added CachedItem instances.
            // HINT: persistent references survive GC; inspect GrowingCache.Cache in snapshot.
            // FIX: clear stale entries, limit cache size, or use weak references.
            for (int i = 0; i < 10000; i++)
            {
                CachedItem item = new CachedItem(Guid.NewGuid().ToString());
                GrowingCache.Add(item);
            }

            GC.Collect();
            GC.WaitForPendingFinalizers();
            Thread.Sleep(20);

            Console.WriteLine("CollectionGrowthLeak – GrowingCache size: " + GrowingCache.Size);
        }


        // helper types below

        private class EventPublisher
        {
            public event EventHandler? E;
            public int SubscriberCount => (E?.GetInvocationList().Length) ?? 0;
            public void Raise() => E?.Invoke(this, EventArgs.Empty);
        }

        private class Subscriber
        {
            private EventPublisher _publisher;
            public Subscriber(EventPublisher publisher)
            {
                _publisher = publisher;
                _publisher.E += Handler;
            }
            private void Handler(object? s, EventArgs e) { /* no-op */ }
            // TODO: implement IDisposable:
            // public void Dispose() => _publisher.E -= Handler;
        }

        private class LargeObject
        {
            public int Id { get; }
            public byte[] Buffer { get; }
            public LargeObject(int id)
            {
                Id = id;
                Buffer = new byte[1024 * 1024];
            }
        }

        private static class StaticHolder
        {
            private static readonly List<LargeObject> _store = new List<LargeObject>();
            public static void Hold(LargeObject obj) => _store.Add(obj);
            public static int Count => _store.Count;
            public static void Clear() => _store.Clear();
        }

        private class Listener
        {
            public int Id { get; }
            public Listener(int id) => Id = id;
        }

        private class CachedItem
        {
            public string Content { get; }
            public CachedItem(string content) => Content = content;
        }

        private static class GrowingCache
        {
            private static readonly List<CachedItem> _cache = new List<CachedItem>();
            public static void Add(CachedItem item) => _cache.Add(item);
            public static int Size => _cache.Count;
            public static void Clear() => _cache.Clear();
        }

    }
}
