using NUnit.Framework;
using NUnit.Framework.Legacy;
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

            CollectionAssert.AreEquivalent(new[] { "a", "b" }, tracker.GetTopK());
        }

        [Test]
        public void GIVEN_ExactlyKElementsAdded_THEN_AllElementsInTopK()
        {
            var tracker = new IndexedTopKTracker<string>(3);

            tracker.Add("a");
            tracker.Add("b");
            tracker.Add("c");

            CollectionAssert.AreEquivalent(new[] { "a", "b", "c" }, tracker.GetTopK());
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

            CollectionAssert.AreEquivalent(new[] { "a", "b" }, tracker.GetTopK());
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

            CollectionAssert.AreEquivalent(new[] { "a", "c" }, tracker.GetTopK());
        }

        [Test]
        public void GIVEN_ExistingElementFrequencyIncreases_THEN_StillInTopK()
        {
            // Verifies that updating an element already in the maxHeap re-heapifies correctly
            var tracker = new IndexedTopKTracker<string>(2);

            tracker.Add("a"); tracker.Add("a"); tracker.Add("a");
            tracker.Add("b"); tracker.Add("b");
            tracker.Add("c"); // "c"=1, lives in maxHeap

            // Boost "c" past "b" → top-2 should become {"a","c"}
            tracker.Add("c"); tracker.Add("c"); tracker.Add("c");

            CollectionAssert.AreEquivalent(new[] { "a", "c" }, tracker.GetTopK());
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

            CollectionAssert.AreEquivalent(new[] { "a", "b" }, tracker.GetTopK());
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

            CollectionAssert.AreEquivalent(new[] { "a", "c" }, tracker.GetTopK());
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
            CollectionAssert.AreEquivalent(new[] { "b", "c" }, tracker.GetTopK());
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

            CollectionAssert.AreEquivalent(new[] { "a", "b" }, tracker.GetTopK());
        }

        [Test]
        public void GIVEN_NonTopKElementRemovedToZero_THEN_TopKUnchanged()
        {
            var tracker = new IndexedTopKTracker<string>(2);

            tracker.Add("a"); tracker.Add("a");
            tracker.Add("b"); tracker.Add("b");
            tracker.Add("c");

            tracker.Remove("c");

            CollectionAssert.AreEquivalent(new[] { "a", "b" }, tracker.GetTopK());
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

            Assert.That(result, Is.EqualTo(new[] { "a", "b", "c" }));
        }

        [Test]
        public void GIVEN_ThreeElementsWithDistinctFrequencies_THEN_SortedAscCorrect()
        {
            var tracker = new IndexedTopKTracker<string>(3);

            tracker.Add("a"); tracker.Add("a"); tracker.Add("a"); // 3
            tracker.Add("b"); tracker.Add("b");                   // 2
            tracker.Add("c");                                      // 1

            var result = tracker.GetTopKSortedAsc();

            Assert.That(result, Is.EqualTo(new[] { "c", "b", "a" }));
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

            Assert.That(tracker.GetTopK(), Is.EqualTo(new[] { "b" }));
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

            CollectionAssert.AreEquivalent(new[] { "a", "b" }, tracker.GetTopK());

            tracker.Remove("a");
            // "a" gone → top-1 (of 2 requested) = {"b"}

            CollectionAssert.AreEquivalent(new[] { "b" }, tracker.GetTopK());
        }
    }
}
