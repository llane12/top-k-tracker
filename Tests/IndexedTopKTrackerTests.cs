using NUnit.Framework;
using TopKTracker;

namespace TopKTrackerTests
{
    [TestFixture]
    public class IndexedTopKTrackerTests
    {
        // ─────────────────────────────────────────────
        // Empty / Initial State
        // ─────────────────────────────────────────────

        [Test]
        public void GIVEN_NothingAdded_THEN_EmptyTrue()
        {
            var tracker = new IndexedTopKTracker<string>(3);

            Assert.That(tracker.Empty(), Is.True);
        }

        [Test]
        public void GIVEN_NothingAdded_THEN_GetTopKReturnsEmptyList()
        {
            var tracker = new IndexedTopKTracker<string>(3);

            Assert.That(tracker.GetTopK(), Is.Empty);
        }

        // ─────────────────────────────────────────────
        // Add — fewer than k elements
        // ─────────────────────────────────────────────

        [Test]
        public void GIVEN_FewerThanKElementsAdded_THEN_AllElementsInTopK()
        {
            var tracker = new IndexedTopKTracker<string>(3);

            tracker.Add("a");
            tracker.Add("b");

            Assert.That(tracker.GetTopK(), Is.EqualTo(["a", "b"]));
        }

        [Test]
        public void GIVEN_ExactlyKElementsAdded_THEN_AllElementsInTopK()
        {
            var tracker = new IndexedTopKTracker<string>(3);

            tracker.Add("a");
            tracker.Add("b");
            tracker.Add("c");

            Assert.That(tracker.GetTopK(), Is.EqualTo(["a", "b", "c"]));
        }

        // ─────────────────────────────────────────────
        // Add — more than k elements (eviction logic)
        // ─────────────────────────────────────────────

        [Test]
        public void GIVEN_MoreThanKDistinctElements_THEN_TopKContainsHighestFrequencies()
        {
            var tracker = new IndexedTopKTracker<string>(2);

            // "a"=3, "b"=2, "c"=1  → top-2 should be {"a","b"}
            tracker.Add("a"); tracker.Add("a"); tracker.Add("a");
            tracker.Add("b"); tracker.Add("b");
            tracker.Add("c");

            Assert.That(tracker.GetTopK(), Is.EqualTo(["b", "a"]));
        }

        [Test]
        public void GIVEN_NewElementBecomesTopK_THEN_WeakestElementEvicted()
        {
            var tracker = new IndexedTopKTracker<string>(2);

            // Start: "a"=2, "b"=1  → top-2 = {"a","b"}
            tracker.Add("a"); tracker.Add("a");
            tracker.Add("b");

            // "c" added 3 times → should displace "b"
            tracker.Add("c"); tracker.Add("c"); tracker.Add("c");

            Assert.That(tracker.GetTopK(), Is.EqualTo(["a", "c"]));
        }

        [Test]
        public void GIVEN_ExistingElementFrequencyIncreases_THEN_StillInTopK()
        {
            // Verifies that updating an element already in the maxHeap re-heapifies correctly
            var tracker = new IndexedTopKTracker<string>(2);

            tracker.Add("a"); tracker.Add("a"); tracker.Add("a");
            tracker.Add("b"); tracker.Add("b");
            tracker.Add("c"); // "c"=1, lives in maxHeap

            // Boost "c" past "b" and "a" → top-2 should become {"a","c"}
            tracker.Add("c"); tracker.Add("c"); tracker.Add("c");

            Assert.That(tracker.GetTopK(), Is.EqualTo(["a", "c"]));
        }

        // ─────────────────────────────────────────────
        // Remove — element in minHeap (top-k)
        // ─────────────────────────────────────────────

        [Test]
        public void GIVEN_TopKElementFrequencyDecremented_THEN_StillInTopKIfStrongest()
        {
            var tracker = new IndexedTopKTracker<string>(2);

            // "a"=3, "b"=2, "c"=1
            tracker.Add("a"); tracker.Add("a"); tracker.Add("a");
            tracker.Add("b"); tracker.Add("b");
            tracker.Add("c");

            // Remove one "a" → "a"=2, still beats "c"=1
            tracker.Remove("a");

            Assert.That(tracker.GetTopK(), Is.EqualTo(["b", "a"]));
        }

        [Test]
        public void GIVEN_WeakestTopKElementDropsBelowChallenger_THEN_SwapOccurs()
        {
            var tracker = new IndexedTopKTracker<string>(2);

            // "a"=3, "b"=2, "c"=2  → top-2 = {"a","b"} (or {"a","c"} — tie)
            // Make it unambiguous: "a"=3, "b"=3, "c"=2
            tracker.Add("a"); tracker.Add("a"); tracker.Add("a");
            tracker.Add("b"); tracker.Add("b"); tracker.Add("b");
            tracker.Add("c"); tracker.Add("c");

            // Remove "b" twice → "b"=1, now weaker than "c"=2 → swap
            tracker.Remove("b");
            tracker.Remove("b");

            Assert.That(tracker.GetTopK(), Is.EqualTo(["c", "a"]));
        }

        [Test]
        public void GIVEN_TopKElementRemovedToZero_THEN_BestChallengerPromoted()
        {
            var tracker = new IndexedTopKTracker<string>(2);

            // "a"=2, "b"=1, "c"=1
            tracker.Add("a"); tracker.Add("a");
            tracker.Add("b");
            tracker.Add("c");

            // Fully remove "a"
            tracker.Remove("a");
            tracker.Remove("a");

            // top-2 should now be {"b","c"}
            Assert.That(tracker.GetTopK(), Is.EqualTo(["b", "c"]));
        }

        // ─────────────────────────────────────────────
        // Remove — element in maxHeap (outside top-k)
        // ─────────────────────────────────────────────

        [Test]
        public void GIVEN_NonTopKElementFrequencyDecremented_THEN_TopKUnchanged()
        {
            var tracker = new IndexedTopKTracker<string>(2);

            // "a"=3, "b"=2, "c"=2
            tracker.Add("a"); tracker.Add("a"); tracker.Add("a");
            tracker.Add("b"); tracker.Add("b");
            tracker.Add("c"); tracker.Add("c");

            // "c" is in maxHeap; removing once shouldn't affect top-2
            tracker.Remove("c");

            Assert.That(tracker.GetTopK(), Is.EqualTo(["b", "a"]));
        }

        [Test]
        public void GIVEN_NonTopKElementRemovedToZero_THEN_TopKUnchanged()
        {
            var tracker = new IndexedTopKTracker<string>(2);

            tracker.Add("a"); tracker.Add("a");
            tracker.Add("b"); tracker.Add("b");
            tracker.Add("c");

            tracker.Remove("c");

            Assert.That(tracker.GetTopK(), Is.EqualTo(["b", "a"]));
        }

        // ─────────────────────────────────────────────
        // GetTopKSortedDesc / GetTopKSortedAsc
        // ─────────────────────────────────────────────

        [Test]
        public void GIVEN_ThreeElementsWithDistinctFrequencies_THEN_SortedDescCorrect()
        {
            var tracker = new IndexedTopKTracker<string>(3);

            tracker.Add("a"); tracker.Add("a"); tracker.Add("a"); // 3
            tracker.Add("b"); tracker.Add("b");                   // 2
            tracker.Add("c");                                      // 1

            var result = tracker.GetTopKSortedDesc();

            Assert.That(result, Is.EqualTo(["a", "b", "c"]));
        }

        [Test]
        public void GIVEN_ThreeElementsWithDistinctFrequencies_THEN_SortedAscCorrect()
        {
            var tracker = new IndexedTopKTracker<string>(3);

            tracker.Add("a"); tracker.Add("a"); tracker.Add("a"); // 3
            tracker.Add("b"); tracker.Add("b");                   // 2
            tracker.Add("c");                                      // 1

            var result = tracker.GetTopKSortedAsc();

            Assert.That(result, Is.EqualTo(["c", "b", "a"]));
        }

        // ─────────────────────────────────────────────
        // Edge Cases
        // ─────────────────────────────────────────────

        [Test]
        public void GIVEN_KEqualsOne_THEN_OnlyHighestFrequencyReturned()
        {
            var tracker = new IndexedTopKTracker<string>(1);

            tracker.Add("a"); tracker.Add("a");
            tracker.Add("b"); tracker.Add("b"); tracker.Add("b");
            tracker.Add("c");

            Assert.That(tracker.GetTopK(), Is.EqualTo(["b"]));
        }

        [Test]
        public void GIVEN_RemoveCalledOnUnknownElement_THEN_NoException()
        {
            var tracker = new IndexedTopKTracker<string>(2);
            tracker.Add("a");

            Assert.DoesNotThrow(() => tracker.Remove("z"));
        }

        [Test]
        public void GIVEN_AllElementsRemoved_THEN_EmptyTrue()
        {
            var tracker = new IndexedTopKTracker<string>(2);

            tracker.Add("a");
            tracker.Remove("a");

            Assert.That(tracker.Empty(), Is.True);
            Assert.That(tracker.GetTopK(), Is.Empty);
        }

        [Test]
        public void GIVEN_SameElementAddedAndRemovedRepeatedly_THEN_StateConsistent()
        {
            var tracker = new IndexedTopKTracker<string>(2);

            tracker.Add("a"); tracker.Add("a"); tracker.Add("a");
            tracker.Add("b"); tracker.Add("b");

            tracker.Remove("a");
            tracker.Remove("a");
            // "a"=1, "b"=2 → top-2 = {"a","b"}

            Assert.That(tracker.GetTopK(), Is.EqualTo(["a", "b"]));

            tracker.Remove("a");
            // "a" gone → top-1 (of 2 requested) = {"b"}

            Assert.That(tracker.GetTopK(), Is.EqualTo(["b"]));
        }

        // ─────────────────────────────────────────────
        // Regression: Bug 1 — Add() increments minHeap root
        // The element being incremented IS the current threshold.
        // Its count must be updated before the cross-heap comparison fires,
        // otherwise the comparison runs on a stale value and may incorrectly
        // evict it in favour of the maxHeap root.
        // ─────────────────────────────────────────────

        [Test]
        public void GIVEN_MinHeapRootIsIncremented_THEN_RemainsInTopK()
        {
            // "a"=3, "b"=2, "c"=2  →  minHeap root (threshold) is "b" or "c" at count=2
            // top-2 = {"a", "b"/"c"}
            var tracker = new IndexedTopKTracker<string>(2);

            tracker.Add("a"); tracker.Add("a"); tracker.Add("a");
            tracker.Add("b"); tracker.Add("b");
            tracker.Add("c"); tracker.Add("c");

            // Increment whichever of "b"/"c" is the minHeap root (the threshold element).
            // After increment it ties with "a" at 3, so it must stay in top-2.
            // If Add() compares before updating, it sees count=2 vs maxHeap root count=2,
            // which could trigger a spurious swap and eject the threshold element.
            tracker.Add("b");

            // "a"=3, "b"=3, "c"=2  →  top-2 must be {"a","b"}
            Assert.That(tracker.GetTopK(), Is.EqualTo(["b", "a"]));
        }

        [Test]
        public void GIVEN_MinHeapRootIsIncrementedPastMaxHeapRoot_THEN_NoSpuriousSwap()
        {
            // "a"=4, "b"=2, "c"=2. Increment "b" → 3. "c"=2 still weaker, no swap.
            var tracker = new IndexedTopKTracker<string>(2);

            tracker.Add("a"); tracker.Add("a"); tracker.Add("a"); tracker.Add("a");
            tracker.Add("b"); tracker.Add("b");
            tracker.Add("c"); tracker.Add("c");

            tracker.Add("b"); // "b" → 3, "c" = 2 — no swap expected

            Assert.That(tracker.GetTopK(), Is.EqualTo(["b", "a"]));
        }

        // ─────────────────────────────────────────────
        // Regression: Bug 2 — Remove() rebalance condition
        // The condition `_count[element] >= _count[smallestInTopK]` is true when
        // the element is STILL strong enough to be in the top-k, which means the
        // outer `if` block triggers a swap when it shouldn't.
        // These tests isolate the case where the minHeap root is decremented but
        // remains stronger than (or equal to) the maxHeap root.
        // ─────────────────────────────────────────────

        [Test]
        public void GIVEN_MinHeapRootDecremented_AndStillStrongerThanChallenger_THEN_NoSwap()
        {
            // "a"=4, "b"=3, "c"=1  →  top-2 = {"a","b"}, maxHeap root = "c"=1
            // Decrement "b" → "b"=2. "b" is still stronger than "c"=1, so no swap.
            var tracker = new IndexedTopKTracker<string>(2);

            tracker.Add("a"); tracker.Add("a"); tracker.Add("a"); tracker.Add("a");
            tracker.Add("b"); tracker.Add("b"); tracker.Add("b");
            tracker.Add("c");

            tracker.Remove("b"); // "b" → 2, "c" = 1 — no swap expected

            Assert.That(tracker.GetTopK(), Is.EqualTo(["b", "a"]));
        }

        [Test]
        public void GIVEN_MinHeapRootDecremented_AndWeakerThanChallenger_THEN_SwapOccurs()
        {
            // "a"=4, "b"=3, "c"=3  →  top-2 = {"a","b"}, maxHeap root = "c"=3
            // Decrement "b" → "b"=2. Now "c"=3 > "b"=2 → swap expected.
            var tracker = new IndexedTopKTracker<string>(2);

            tracker.Add("a"); tracker.Add("a"); tracker.Add("a"); tracker.Add("a");
            tracker.Add("b"); tracker.Add("b"); tracker.Add("b");
            tracker.Add("c"); tracker.Add("c"); tracker.Add("c");

            tracker.Remove("b"); // "b" → 2, "c" = 3 — swap expected

            Assert.That(tracker.GetTopK(), Is.EqualTo(["c", "a"]));
        }

        [Test]
        public void GIVEN_MinHeapRootDecremented_AndEqualToChallenger_THEN_TopKCountUnchanged()
        {
            // Tie-breaking: "a"=3, "b"=2, "c"=2.
            // Decrement "b" → "b"=1. "c"=2 is now strictly stronger → swap.
            var tracker = new IndexedTopKTracker<string>(2);

            tracker.Add("a"); tracker.Add("a"); tracker.Add("a");
            tracker.Add("b"); tracker.Add("b");
            tracker.Add("c"); tracker.Add("c");

            tracker.Remove("b"); // "b" → 1, "c" = 2 — swap expected

            Assert.That(tracker.GetTopK(), Is.EqualTo(["c", "a"]));
        }
    }
}
