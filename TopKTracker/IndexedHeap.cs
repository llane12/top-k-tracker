using System.Collections;

namespace TopKTracker
{
    /// <summary>
    /// An Indexed Heap structure. Whether it acts as a Min or Max Heap depends on the passed <paramref name="comparator"/> function.
    /// </summary>
    /// <typeparam name="T">Any non-nullable Type, used as Dictionary keys.</typeparam>
    /// <param name="comparator">BubbleUp comparator, negated for BubbleDown</param>
    public class IndexedHeap<T>(Func<T, T, bool> comparator) : IEnumerable<T> where T : notnull
    {
        private readonly Dictionary<T, int> _heapIndex = [];
        private readonly List<T> _heap = [];

        public int Count => _heapIndex.Count;

        // O(1)
        public bool Empty()
        {
            return _heap.Count == 0;
        }

        // O(1)
        public T? Peek()
        {
            return Empty() ? default : _heap[0];
        }

        // O(log(n))
        public T? Pop()
        {
            if (Empty()) return default;

            T root = _heap[0];
            int last = _heap.Count - 1;

            Swap(0, last);

            _heap.RemoveAt(last);
            _heapIndex.Remove(root);

            if (_heap.Count > 0)
            {
                BubbleDown(0);
            }

            return root;
        }

        // O(log(n))
        public void Add(T element)
        {
            if (_heapIndex.TryGetValue(element, out _)) return;

            // Add new element to the end of the heap
            _heap.Add(element);
            _heapIndex[element] = _heap.Count - 1;
            BubbleUp(_heap.Count - 1);
        }

        // O(log(n))
        public void Remove(T element)
        {
            if (!_heapIndex.TryGetValue(element, out int index)) return;

            // Swap the element to be deleted with the very last element
            int lastIndex = _heap.Count - 1;
            Swap(index, lastIndex);

            // Remove the last element
            _heap.RemoveAt(lastIndex);
            _heapIndex.Remove(element);

            // Re-heapify if the removed item was not at the end of the heap
            // Guard in case the heap is now empty
            if (index < _heap.Count)
            {
                BubbleUp(index);
                BubbleDown(index);
            }
        }

        // O(log(n)) + some overhead from the redundant Up or Down call
        public void Update(T element)
        {
            if (!_heapIndex.TryGetValue(element, out int index)) return;

            BubbleUp(index);
            BubbleDown(index);
        }

        // O(log(n))
        private void BubbleUp(int index)
        {
            while (index > 0)
            {
                int parent = (index - 1) / 2;

                // Compare frequencies
                if (comparator(_heap[index], _heap[parent])) break;

                Swap(index, parent);
                index = parent;
            }
        }

        // O(log(n))
        private void BubbleDown(int index)
        {
            while (index < _heap.Count)
            {
                int left = (2 * index) + 1;
                int right = (2 * index) + 2;
                int swap = index;

                // Does the left child exist and is it smaller/larger than current?
                if (left < _heap.Count && !comparator(_heap[left], _heap[swap]))
                    swap = left;

                // Does the right child exist and is it smaller/larger than current?
                if (right < _heap.Count && !comparator(_heap[right], _heap[swap]))
                    swap = right;

                if (swap == index) break;

                Swap(index, swap);
                index = swap;
            }
        }

        // O(1)
        private void Swap(int i, int j)
        {
            // 1. Swap the actual elements in the list
            T itemI = _heap[i];
            T itemJ = _heap[j];

            _heap[i] = itemJ;
            _heap[j] = itemI;

            // 2. Update the index map to reflect their NEW positions
            _heapIndex[itemJ] = i;
            _heapIndex[itemI] = j;
        }

        public IEnumerator<T> GetEnumerator()
        {
            return _heap.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        public override string ToString()
        {
            return _heap?.ToString() ?? "[]";
        }
    }
}
