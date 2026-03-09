using NUnit.Framework;
using TopKTracker;

namespace TopKTrackerTests
{
    [TestFixture]
    public class IndexedHeapTests
    {
        private static bool MinHeapComparator(string strA, string strB)
        {
            return string.Compare(strA, strB) > 0;
        }

        private static bool MaxHeapComparator(string strA, string strB)
        {
            return string.Compare(strA, strB) < 0;
        }

        [Test]
        public void GIVEN_NothingAdded_THEN_EmptyTrue()
        {
            IndexedHeap<string> heap = new(MaxHeapComparator);

            Assert.That(heap.Empty(), Is.True);
        }

        [Test]
        public void GIVEN_OneElementAdded_THEN_EmptyFalse()
        {
            IndexedHeap<string> heap = new(MaxHeapComparator);

            heap.Add("a");

            Assert.That(heap.Empty(), Is.False);
        }

        private static readonly object[] minHeapTestCases =
        [
            new object[] { new string[] { "a", "b", "c" }, "a" },
            new object[] { new string[] { "a", "c", "b" }, "a" },
            new object[] { new string[] { "b", "a", "c" }, "a" },
            new object[] { new string[] { "b", "c", "a" }, "a" },
            new object[] { new string[] { "c", "a", "b" }, "a" },
            new object[] { new string[] { "c", "b", "a" }, "a" },
            new object[] { new string[] { "a", "aa", "aaa" }, "a" },
            new object[] { new string[] { "aa", "Aa", "aA", "AA" }, "aa" },
        ];

        [TestCaseSource(nameof(minHeapTestCases))]
        public void GIVEN_MinHeap_ThreeElementsAdded_THEN_PeekReturnsGreatest(object[] input)
        {
            IndexedHeap<string> heap = new(MinHeapComparator);

            foreach (string element in (string[])input[0])
            {
                heap.Add(element);
            }

            Assert.That(heap.Peek(), Is.EqualTo(input[1]));
        }

        private static readonly object[] maxHeapTestCases =
        [
            new object[] { new string[] { "a", "b", "c" }, "c" },
            new object[] { new string[] { "a", "c", "b" }, "c" },
            new object[] { new string[] { "b", "a", "c" }, "c" },
            new object[] { new string[] { "b", "c", "a" }, "c" },
            new object[] { new string[] { "c", "a", "b" }, "c" },
            new object[] { new string[] { "c", "b", "a" }, "c" },
            new object[] { new string[] { "a", "aa", "aaa" }, "aaa" },
            new object[] { new string[] { "aa", "Aa", "aA", "AA" }, "AA" },
        ];

        [TestCaseSource(nameof(maxHeapTestCases))]
        public void GIVEN_MaxHeap_ThreeElementsAdded_THEN_PeekReturnsLeast(object[] input)
        {
            IndexedHeap<string> heap = new(MaxHeapComparator);

            foreach (string element in (string[])input[0])
            {
                heap.Add(element);
            }

            Assert.That(heap.Peek(), Is.EqualTo(input[1]));
        }        
    }
}
