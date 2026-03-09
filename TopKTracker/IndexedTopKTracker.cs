namespace TopKTracker
{
    public class IndexedTopKTracker<T> where T : notnull
    {
        private readonly int _k;

        private readonly Dictionary<T, int> _count = [];

        private readonly IndexedHeap<T> _minHeap; // Top k items
        private readonly IndexedHeap<T> _maxHeap; // All other items

        public IndexedTopKTracker(int k)
        {
            _k = k;

            _maxHeap = new IndexedHeap<T>((t1, t2) => _count[t1] <= _count[t2]);
            _minHeap = new IndexedHeap<T>((t1, t2) => _count[t1] >= _count[t2]);
        }

        /// <summary>
        /// Returns true if no items are currently tracked.
        /// </summary>
        /// <remarks>Performance: O(1)</remarks>
        public bool Empty()
        {
            return _minHeap.Count == 0;
        }

        // O(log(n))

        /// <summary>
        /// Add an element to the tracker. If it has not been seen yet, it will be tracked,
        /// otherwise its count will be incremented by 1.
        /// </summary>
        /// <remarks>Performance: O(log(k))</remarks>
        public void Add(T element)
        {
            // Update/Add Frequency
            if (!_count.ContainsKey(element)) _count[element] = 0;
            _count[element]++;

            if (_minHeap.Count < _k && !_minHeap.Contains(element))
            {
                // Less than k elements
                _minHeap.Add(element);
                return;
            }

            T smallestInTopK = _minHeap.Peek()!;

            if (_count[element] > _count[smallestInTopK] && !_minHeap.Contains(element))
            {
                // New element is now in the top k
                _minHeap.Pop();
                _minHeap.Add(element);

                // Remove new and add old threshold elements from max heap
                _maxHeap.Remove(element);
                _maxHeap.Add(smallestInTopK);
            }
            else if (_minHeap.Contains(element))
            {
                _minHeap.Update(element);
            }
            else if (_maxHeap.Contains(element))
            {
                _maxHeap.Update(element);
            }
            else
            {
                _maxHeap.Add(element);
            }
        }

        /// <summary>
        /// Remove an element to the tracker. If its count reaches zero, it will no longer be tracked,
        /// otherwise its count will be decremented by 1.
        /// </summary>
        /// <remarks>Performance: O(log(k))</remarks>
        public void Remove(T element)
        {
            if (!_count.TryGetValue(element, out _)) return;

            _count[element]--;

            T? largestOutsideTopK;

            if (_count[element] <= 0)
            {
                _minHeap.Remove(element);
                _maxHeap.Remove(element);
                _count.Remove(element);

                // Handle case where largest element in max heap has count of 1,
                // so was not swapped into the top k by the later check
                if (_minHeap.Count < _k)
                {
                    largestOutsideTopK = _maxHeap.Peek();
                    if (largestOutsideTopK != null)
                    {
                        _minHeap.Add(largestOutsideTopK);
                        _maxHeap.Remove(largestOutsideTopK);
                    }
                }
                return;
            }

            T? smallestInTopK = _minHeap.Peek();
            largestOutsideTopK = _maxHeap.Peek();

            if (smallestInTopK != null && _count[element] >= _count[smallestInTopK]
                && largestOutsideTopK != null && _count[element] < _count[largestOutsideTopK])
            {
                // Item has dropped out of the top k
                _minHeap.Pop();
                _minHeap.Add(largestOutsideTopK);

                _maxHeap.Pop();
                _maxHeap.Add(smallestInTopK);
            }
            else if (_minHeap.Contains(element))
            {
                // Frequency decreased, so the item might need to sink
                _minHeap.Update(element);
            }
            else
            {
                // Frequency decreased, so the item might need to sink
                _maxHeap.Update(element);
            }
        }

        /// <summary>
        /// Get current top k elements. The list is not sorted; the elements are returned in the order
        /// in which they are stored in the min heap, so something like ascending order.
        /// </summary>
        /// <remarks>Performance: O(k)</remarks>
        public List<T> GetTopK()
        {
            return _minHeap.ToList();
        }

        /// <summary>
        /// Get current top k elements, sorted in descending order.
        /// </summary>
        /// <remarks>Performance: O(k * log(k))</remarks>
        public List<T> GetTopKSortedDesc()
        {
            return _minHeap.OrderByDescending(t => _count[t]).ToList();
        }

        /// <summary>
        /// Get current top k elements, sorted in ascending order.
        /// </summary>
        /// <remarks>Performance: O(k * log(k))</remarks>
        public List<T> GetTopKSortedAsc()
        {
            return _minHeap.OrderBy(t => _count[t]).ToList();
        }
    }
}
