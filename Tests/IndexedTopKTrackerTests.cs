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
        public void GIVEN_MoreThanKDistinctElements_WHEN_LargestElementOutsideTopKEqualsSmallestInsideTopK_THEN_TopKUnchanged()
        {
            var tracker = new IndexedTopKTracker<string>(2);

            // "a"=3, "b"=2, "c"=1, "d" = 1  → top-2 should be {"a","b"}
            tracker.Add("a"); tracker.Add("a"); tracker.Add("a");
            tracker.Add("b"); tracker.Add("b");
            tracker.Add("c");
            tracker.Add("d");

            Assert.That(tracker.GetTopK(), Is.EqualTo(["b", "a"]), "SETUP");

            // "c" now equals but does not exceed "b", so top k is unchanged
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
        // Add — multiple calls
        // ─────────────────────────────────────────────

        [Test]
        public void GIVEN_EstablishedTopKElements_WHEN_AddedElementExceedsSmallestInTopK_THEN_SmallestElementSwappedOut()
        {
            var tracker = new IndexedTopKTracker<string>(2);

            // SETUP: "a"=3, "b"=2
            tracker.Add("a"); tracker.Add("a"); tracker.Add("a");
            tracker.Add("b"); tracker.Add("b");
            Assert.That(tracker.GetTopK(), Is.EqualTo(["b", "a"]), "SETUP");

            // WHEN #1: "a"=3, "b"=2, "c"=3
            tracker.Add("c"); tracker.Add("c"); tracker.Add("c");
            Assert.That(tracker.GetTopK(), Is.EqualTo(["a", "c"]), "Step 1");

            // WHEN #2: "a"=3, "b"=4, "c"=3
            tracker.Add("b"); tracker.Add("b");
            Assert.That(tracker.GetTopK(), Is.EqualTo(["c", "b"]), "Step 2");

            // WHEN #3: "a"=3, "b"=4, "c"=4
            tracker.Add("c");
            Assert.That(tracker.GetTopK(), Is.EqualTo(["c", "b"]), "Step 3");

            // WHEN #4: "a"=3, "b"=4, "c"=4, "d"=5
            tracker.Add("d"); tracker.Add("d"); tracker.Add("d"); tracker.Add("d"); tracker.Add("d");
            Assert.That(tracker.GetTopK(), Is.EqualTo(["b", "d"]), "Step 4");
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

            // "a"=3, "b"=2, "c"=2  → top-2 = {"a","b"}
            tracker.Add("a"); tracker.Add("a"); tracker.Add("a");
            tracker.Add("b"); tracker.Add("b"); tracker.Add("b");
            tracker.Add("c"); tracker.Add("c");

            // Remove "b" twice → "b"=1, now weaker than "c"=2 → swap
            tracker.Remove("b");
            tracker.Remove("b");

            Assert.That(tracker.GetTopK(), Is.EqualTo(["c", "a"]));
        }

        [Test]
        public void GIVEN_KElements_AND_TopKElementRemovedToZero_THEN_RemainingElementBecomesMinHeapRoot()
        {
            var tracker = new IndexedTopKTracker<string>(2);

            // "a"=2, "b"=1
            tracker.Add("a"); tracker.Add("a");
            tracker.Add("b");

            // Fully remove "a"
            tracker.Remove("a");
            tracker.Remove("a");

            // Top-2 should now be just {"b"}
            Assert.That(tracker.GetTopK(), Is.EqualTo(["b"]));
        }

        [Test]
        public void GIVEN_MoreThanKElements_AND_TopKElementRemovedToZero_THEN_BestChallengerPromoted()
        {
            var tracker = new IndexedTopKTracker<string>(2);

            // "a"=2, "b"=1, "c"=1
            tracker.Add("a"); tracker.Add("a");
            tracker.Add("b");
            tracker.Add("c");

            // Fully remove "a"
            tracker.Remove("a");
            tracker.Remove("a");

            // Top-2 should now be {"b","c"}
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
        // Remove — multiple calls
        // ─────────────────────────────────────────────
        
        [Test]
        public void GIVEN_EstablishedTopKElements_WHEN_RemovedElementDropsBelowLargestOutsideTopK_THEN_LargestOtherElementSwappedIn()
        {
            var tracker = new IndexedTopKTracker<string>(2);

            tracker.Add("a"); tracker.Add("a"); tracker.Add("a"); tracker.Add("a");
            tracker.Add("b"); tracker.Add("b"); tracker.Add("b");
            tracker.Add("c"); tracker.Add("c");

            // SETUP: "a"=4, "b"=3, "c"=2
            Assert.That(tracker.GetTopK(), Is.EqualTo(["b", "a"]), "SETUP");

            // WHEN #1: "a"=4, "b"=1, "c"=2
            tracker.Remove("b"); tracker.Remove("b");
            Assert.That(tracker.GetTopK(), Is.EqualTo(["c", "a"]), "Step 1");

            // WHEN #2: "a"=4, "b"=1, "c"=1
            tracker.Remove("c");
            Assert.That(tracker.GetTopK(), Is.EqualTo(["c", "a"]), "Step 2");

            // WHEN #3: "a"=4, "b"=1
            tracker.Remove("c");
            Assert.That(tracker.GetTopK(), Is.EqualTo(["b", "a"]), "Step 3");

            // WHEN #4: "a"=1, "b"=1
            tracker.Remove("a"); tracker.Remove("a"); tracker.Remove("a");
            Assert.That(tracker.GetTopK(), Is.EqualTo(["b", "a"]), "Step 4");

            // WHEN #5: "a"=1
            tracker.Remove("b");
            Assert.That(tracker.GetTopK(), Is.EqualTo(["a"]), "Step 5");

            // WHEN #6: empty
            tracker.Remove("a");
            Assert.That(tracker.GetTopK(), Is.Empty, "Step 6");
            Assert.That(tracker.Empty(), Is.True, "Step 6");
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
        public void GIVEN_SameElementAddedAndRemovedRepeatedly_THEN_StateCorrect()
        {
            var tracker = new IndexedTopKTracker<string>(2);

            tracker.Add("a"); tracker.Add("a"); tracker.Add("a");
            tracker.Add("b"); tracker.Add("b");

            // "a"=3, "b"=2 → top-2 = {"b","a"}
            Assert.That(tracker.GetTopK(), Is.EqualTo(["b", "a"]));

            tracker.Remove("a");
            tracker.Remove("a");

            // "a"=1, "b"=2 → top-2 = {"a","b"}
            Assert.That(tracker.GetTopK(), Is.EqualTo(["a", "b"]));

            tracker.Add("a");

            // "a"=2, "b"=2 → top-2 = {"a","b"} as "a" has not exceeded "b"
            Assert.That(tracker.GetTopK(), Is.EqualTo(["a", "b"]));

            tracker.Add("a");

            // "a"=3, "b"=2 → top-2 = {"b","a"} as "a" has exceeded "b" so "b" becomes min heap root
            Assert.That(tracker.GetTopK(), Is.EqualTo(["b", "a"]));

            tracker.Remove("a");
            tracker.Remove("a");
            tracker.Remove("a");

            // "a" gone → top-1 (of 2 requested) = {"b"}
            Assert.That(tracker.GetTopK(), Is.EqualTo(["b"]));
        }
    }
}
