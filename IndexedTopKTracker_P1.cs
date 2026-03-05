namespace TopKTracker
{
    // Prototype #1
    // BUG - Need to limit the _heap to k elements, otherwise it's just an arbitrary k elements where the first is the maximum
    public class IndexedTopKTracker_P1<T> where T : notnull
    {
        private readonly Dictionary<T, int> _counts = [];
        private readonly Dictionary<T, int> _heapIndex = [];
        private readonly List<T> _heap = [];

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
            _counts.Remove(root);

            if (_heap.Count > 0)
            {
                BubbleDown(0);
            }

            return root;
        }

        // O(log(n))
        public void Add(T element)
        {
            // 1. Update/Add Frequency
            if (!_counts.ContainsKey(element)) _counts[element] = 0;
            _counts[element]++;

            // 2. Update Heap
            if (_heapIndex.TryGetValue(element, out int index))
            {
                // Frequency only increases, so we only need to BubbleUp
                BubbleUp(index);
            }
            else
            {
                // Add new element to the end of the heap
                _heap.Add(element);
                _heapIndex[element] = _heap.Count - 1;
                BubbleUp(_heap.Count - 1);
            }
        }

        // O(log(n))
        public void Remove(T element)
        {
            if (!_heapIndex.TryGetValue(element, out int index)) return;

            _counts[element]--;

            if (_counts[element] > 0)
            {
                // Frequency decreased, so the item might need to sink
                BubbleDown(index);
            }
            else
            {
                // Swap the element to be deleted with the very last element
                int lastIndex = _heap.Count - 1;
                Swap(index, lastIndex);

                // Remove the last element
                _heap.RemoveAt(lastIndex);
                _heapIndex.Remove(element);
                _counts.Remove(element);

                // Re-heapify if the removed item was not at the end of the heap
                // Guard in case the heap is now empty
                if (index < _heap.Count)
                {
                    BubbleUp(index);
                    BubbleDown(index);
                }
            }
        }

        // O(k) - unsorted
        // BUG - The returned elements are not necessarily the top k elements
        public List<T> GetTopK(int k)
        {
            return _heap.Take(Math.Min(k, _heap.Count)).ToList();
        }

        // O(k*log(k)) - sorted
        // BUG - The returned elements are sorted, but they are not necessarily the top k elements
        public List<T> GetTopKSorted(int k)
        {
            return _heap.Take(Math.Min(k, _heap.Count)).OrderByDescending(t => _counts[t]).ToList();
        }

        // O(log(n))
        private void BubbleUp(int index)
        {
            while (index > 0)
            {
                int parent = (index - 1) / 2;
                // Compare frequencies (Max-Heap)
                if (_counts[_heap[index]] <= _counts[_heap[parent]]) break;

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
                int largest = index;

                // Does the left child exist and is it larger than our current largest?
                if (left < _heap.Count && _counts[_heap[left]] > _counts[_heap[largest]])
                    largest = left;

                // Does the right child exist and is it larger than our current largest?
                if (right < _heap.Count && _counts[_heap[right]] > _counts[_heap[largest]])
                    largest = right;

                if (largest == index) break;
                
                Swap(index, largest);
                index = largest;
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
    }
}
