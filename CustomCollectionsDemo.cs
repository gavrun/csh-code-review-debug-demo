using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace csh_code_review_debug_demo
{
    /// <summary>
    /// CustomCollections - demo of implementing a custom collection with IEnumerable<T> and ICollection<T>.
    ///
    /// Topics: IEnumerable<T>, IEnumerator<T>, ICollection<T>, Add/Remove, Count, IsReadOnly, CopyTo, GetEnumerator, yield return.
    ///
    /// Bug markers:
    /// - BUG: Intentional logic or compilation bug
    /// - TODO: Fix or implement code correctly
    /// - HINT: Suggest setting breakpoints or inspecting state
    /// - FIX: Correct implementation or expected outcome
    ///
    /// DEBUGGING TIPS:
    /// - Watch fields like _items and _version for enumeration bugs.
    /// - Run example methods under breakpoint to inspect MoveNext, Current behavior.
    /// - Use Watch window with MyCollection<int> and Array.Copy targets.
    /// </summary>

    internal class CustomCollectionsDemo
    {
        public static void Run()
        {
            SyntaxErrorExample();
            DuplicateAddLogicError();
            EnumeratorResetBugExample();
            CopyToIndexBugExample();
            YieldEnumeratorBug();
        }

        internal static void SyntaxErrorExample()
        {
            // BUG: implements ICollection<T> but forgot to implement Count property
            // TODO: implement Count getter properly
            var col = new IncompleteCollection<int>();
        }

        internal static void DuplicateAddLogicError()
        {
            var col = new MyCollection<int>();
            col.Add(5);
            col.Add(5);  // BUG: duplicate value allowed, duplicates not filtered
            Console.WriteLine($"Count should be 1 but is {col.Count}");  // outputs 2

            // HINT: inspect _items, Add should check Contains
            Console.WriteLine("--- After fixing, expecting Count=1 ---");
            Console.WriteLine($"Contains 5? {col.Contains(5)}");

            col.Remove(5);
            Console.WriteLine($"Count after Remove(5): {col.Count}");
        }

        internal static void EnumeratorResetBugExample()
        {
            var col = new MyCollection<int>() { 1, 2, 3 };
            var iter = col.GetEnumerator();

            Console.WriteLine("First iteration:");
            while (iter.MoveNext())
                Console.Write(iter.Current + " ");
            Console.WriteLine();

            // BUG: Reset not implemented: should restart but throws
            iter.Reset();
            Console.WriteLine("After Reset:");
            while (iter.MoveNext())
                Console.Write(iter.Current + " ");
            Console.WriteLine();

            // FIX: implement Reset to set _index = -1 in enumerator
        }

        internal static void CopyToIndexBugExample()
        {
            var col = new MyCollection<int>() { 10, 20, 30 };
            var arr = new int[3];

            try
            {
                // BUG: calls CopyTo(arr, 1) but arr too small, IndexOutOfRange
                col.CopyTo(arr, 1);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Expected exception: {ex.GetType().Name}");
            }

            // FIX: ensure target length >= Count + index
        }

        internal static void YieldEnumeratorBug()
        {
            // BUG: Reset is not supported in compiler-generated iterators
            // HINT: call col.GetEnumerator().Reset() in debugger—see exception

            var col = new MyCollectionWithYield<int>() { 1, 2, 3 };
            Console.WriteLine("First foreach:");
            foreach (var x in col) Console.Write(x + " ");  // should print “1 2 3”
            Console.WriteLine();
            Console.WriteLine("Second foreach (fresh iterator, no state retention):");
            foreach (var x in col) Console.Write(x + " ");  // should print “1 2 3”
            Console.WriteLine();
            Console.WriteLine("Trying Reset() manually via enumerator:");
            try
            {
                var iter = col.GetEnumerator();
                iter.MoveNext();  // move to element #1
                iter.Reset();     // BUG: Reset throws NotSupportedException
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Expected exception: {ex.GetType().Name}");
            }
            // HINT: in Visual Studio, inspect the exception when debugging Reset()
            // FIX: Reset is not implemented by language-generated iterators by design
        }

    }

    internal class IncompleteCollection<T> : ICollection<T>
    {
        private readonly List<T> _items = new List<T>();

        public void Add(T item)
        {
            _items.Add(item);
        }

        public void Clear()
        {
            _items.Clear();
        }

        public bool Contains(T item)
        {
            return _items.Contains(item);
        }

        public void CopyTo(T[] array, int arrayIndex)
        {
            _items.CopyTo(array, arrayIndex);
        }

#pragma warning disable CS1591
        public IEnumerator<T> GetEnumerator()
        {
            return _items.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
#pragma warning restore CS1591

        public bool IsReadOnly => false;

        // BUG: Count property missing - compilation error here
        // TODO: add: public int Count => _items.Count;
    }

    internal class MyCollection<T> : ICollection<T>
    {
        private List<T> _items = new List<T>();
        private int _version;

        public int Count => _items.Count;

        public bool IsReadOnly => false;

        public void Add(T item)
        {
            // BUG: does not check for duplicates
            _items.Add(item);
            _version++;
        }

        public bool Remove(T item)
        {
            var removed = _items.Remove(item);
            if (removed) _version++;
            return removed;
        }

        public bool Contains(T item)
            => _items.Contains(item);

        public void Clear()
        {
            _items.Clear();
            _version++;
        }

        public void CopyTo(T[] array, int arrayIndex)
        {
            if (array is null)
                throw new ArgumentNullException(nameof(array));
            // BUG: no bounds check here — may throw
            _items.CopyTo(array, arrayIndex);
        }

        public IEnumerator<T> GetEnumerator()
        {
            return new MyEnumerator(this);
        }

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

        private class MyEnumerator : IEnumerator<T>
        {
            private readonly MyCollection<T> _collection;
            private int _index = -1;
            private readonly int _startVersion;

            public MyEnumerator(MyCollection<T> collection)
            {
                _collection = collection;
                _startVersion = collection._version;
            }

            public T Current
            {
                get
                {
                    if (_index < 0 || _index >= _collection._items.Count)
                        throw new InvalidOperationException("Enumerator is in invalid state");
                    return _collection._items[_index];
                }
            }

            object IEnumerator.Current => Current;

            public bool MoveNext()
            {
                if (_startVersion != _collection._version)
                    throw new InvalidOperationException("Collection was modified during enumeration.");

                if (++_index < _collection._items.Count)
                    return true;

                return false;
            }

            public void Reset()
            {
                // BUG: Reset not implemented
                throw new NotSupportedException("Reset is not supported");
                // TODO: implement Reset as _index = -1
                // FIX: _index = -1;
            }

            public void Dispose() { }
        }
    }

    internal class MyCollectionWithYield<T> : ICollection<T>
    {
        private readonly List<T> _items = new List<T>();
        public int Count => _items.Count;
        public bool IsReadOnly => false;
        public void Add(T item) => _items.Add(item);
        public void CopyTo(T[] array, int index) => _items.CopyTo(array, index);
        public bool Remove(T item) => _items.Remove(item);
        public void Clear() { _items.Clear(); }
        public bool Contains(T item) => _items.Contains(item);
        public IEnumerator<T> GetEnumerator()
        {
            foreach (var x in _items)
                yield return x;
        }
        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }
}
