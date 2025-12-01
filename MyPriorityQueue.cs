using System;
using System.Collections.Generic;
using System.Linq;

namespace Task6
{
    public interface QCompare<T>
    {
        int Compare(T x, T y);
    }

    public class ComparerAdapter<T> : QCompare<T> where T : IComparable<T>
    {
        private readonly IComparer<T> comparer;

        public ComparerAdapter(IComparer<T> comparer = null)
        {
            this.comparer = comparer ?? Comparer<T>.Default;
        }

        public int Compare(T x, T y) => comparer.Compare(x, y);
    }

    public class MyPriorityQueue<T> where T : IComparable<T>
    {
        private MaxHeap<T> heap;
        private QCompare<T> comparator;

        public MyPriorityQueue()
        {
            comparator = new ComparerAdapter<T>();
            heap = new MaxHeap<T>(comparator);
        }

        public MyPriorityQueue(T[] a)
        {
            if (a == null)
                throw new ArgumentNullException(nameof(a));

            comparator = new ComparerAdapter<T>();
            heap = new MaxHeap<T>(a, comparator);
        }

        public MyPriorityQueue(int initialCapacity)
        {
            comparator = new ComparerAdapter<T>();
            heap = new MaxHeap<T>(comparator);
        }

        public MyPriorityQueue(int initialCapacity, QCompare<T> comp)
        {
            comparator = comp ?? new ComparerAdapter<T>();
            heap = new MaxHeap<T>(comparator);
        }

        public MyPriorityQueue(MyPriorityQueue<T> c)
        {
            if (c == null)
                throw new ArgumentNullException(nameof(c));

            comparator = c.comparator;
            var elements = c.ToArray();
            heap = new MaxHeap<T>(elements, comparator);
        }

        public void Add(T e)
        {
            heap.Insert(e);
        }

        public void AddAll(T[] a)
        {
            if (a == null)
                throw new ArgumentNullException(nameof(a));

            foreach (var item in a)
            {
                heap.Insert(item);
            }
        }

        public void Clear()
        {
            heap.Clear();
        }

        public bool Contains(object o)
        {
            if (o is T item)
            {
                return heap.Contains(item);
            }
            return false;
        }

        public bool ContainsAll(T[] a)
        {
            if (a == null)
                throw new ArgumentNullException(nameof(a));

            foreach (var item in a)
            {
                if (!heap.Contains(item))
                    return false;
            }
            return true;
        }

        public bool IsEmpty() => heap.IsEmpty;

        public bool Remove(object o)
        {
            if (o is T item)
            {
                return heap.Remove(item);
            }
            return false;
        }

        public void RemoveAll(T[] a)
        {
            if (a == null)
                throw new ArgumentNullException(nameof(a));

            foreach (var item in a)
            {
                heap.Remove(item);
            }
        }

        public void RetainAll(T[] a)
        {
            if (a == null)
                throw new ArgumentNullException(nameof(a));

            var itemsToKeep = new List<T>();
            var allItems = heap.ToList();

            foreach (var item in allItems)
            {
                if (Array.IndexOf(a, item) >= 0)
                {
                    itemsToKeep.Add(item);
                }
            }
            heap.Clear();
            foreach (var item in itemsToKeep)
            {
                heap.Insert(item);
            }
        }

        public int Size() => heap.Count;

        public T[] ToArray() => heap.ToArray();

        public T[] ToArray(T[] a)
        {
            if (a == null)
                return heap.ToArray();

            var heapArray = heap.ToArray();
            if (a.Length < heapArray.Length)
            {
                a = new T[heapArray.Length];
            }

            Array.Copy(heapArray, a, heapArray.Length);
            if (a.Length > heapArray.Length)
            {
                a[heapArray.Length] = default(T);
            }
            return a;
        }

        public T Element()
        {
            if (heap.IsEmpty)
                throw new InvalidOperationException("Очередь пуста");

            return heap.GetMax();
        }

        public bool Offer(T obj)
        {
            try
            {
                heap.Insert(obj);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public T Peek() => heap.IsEmpty ? default(T) : heap.GetMax();

        public T Poll()
        {
            if (heap.IsEmpty)
                return default(T);

            return heap.RemoveMax();
        }
    }

    public class MaxHeap<T> where T : IComparable<T>
    {
        private readonly List<T> heap;
        private readonly QCompare<T> comparator;

        public MaxHeap(QCompare<T> comp)
        {
            comparator = comp;
            heap = new List<T>();
        }

        public MaxHeap(T[] array, QCompare<T> comp)
        {
            comparator = comp;
            heap = new List<T>(array ?? throw new ArgumentNullException(nameof(array)));
            BuildHeap();
        }

        public int Count => heap.Count;
        public bool IsEmpty => heap.Count == 0;

        public T GetMax()
        {
            if (IsEmpty)
                throw new InvalidOperationException("Куча пуста");
            return heap[0];
        }

        public T RemoveMax()
        {
            if (IsEmpty)
                throw new InvalidOperationException("Куча пуста");

            T max = heap[0];
            heap[0] = heap[Count - 1];
            heap.RemoveAt(Count - 1);
            if (!IsEmpty)
                SiftDown(0);
            return max;
        }

        public void Insert(T value)
        {
            heap.Add(value);
            SiftUp(Count - 1);
        }

        public void Clear()
        {
            heap.Clear();
        }

        public bool Contains(T item)
        {
            return heap.Contains(item);
        }

        public bool Remove(T item)
        {
            int index = heap.IndexOf(item);
            if (index == -1)
                return false;

            RemoveAt(index);
            return true;
        }

        public T[] ToArray() => heap.ToArray();

        public List<T> ToList() => new List<T>(heap);

        private void RemoveAt(int index)
        {
            if (index < 0 || index >= Count)
                return;

            heap[index] = heap[Count - 1];
            heap.RemoveAt(Count - 1);

            if (index < Count)
            {
                SiftDown(index);
                if (index > 0 && Compare(heap[index], heap[(index - 1) / 2]) > 0)
                {
                    SiftUp(index);
                }
            }
        }

        private void BuildHeap()
        {
            for (int i = Count / 2 - 1; i >= 0; i--)
            {
                SiftDown(i);
            }
        }

        private void SiftUp(int i)
        {
            while (i > 0)
            {
                int parent = (i - 1) / 2;
                if (Compare(heap[i], heap[parent]) > 0)
                {
                    Swap(i, parent);
                    i = parent;
                }
                else
                {
                    break;
                }
            }
        }

        private void SiftDown(int i)
        {
            while (i * 2 + 1 < Count)
            {
                int l = 2 * i + 1;
                int r = 2 * i + 2;
                int maxChild = l;

                if (r < Count && Compare(heap[r], heap[l]) > 0)
                    maxChild = r;

                if (Compare(heap[i], heap[maxChild]) >= 0)
                    break;

                Swap(i, maxChild);
                i = maxChild;
            }
        }

        private void Swap(int i, int j)
        {
            T temp = heap[i];
            heap[i] = heap[j];
            heap[j] = temp;
        }

        private int Compare(T a, T b) => comparator.Compare(a, b);
    }
}