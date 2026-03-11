# Top-K Items Tracker

This is just a DSA practice project.

The goal was to create a performant tracker that can work with a stream of items and deliver the top K items at any time.

Adding and removing elements should be O(log(k)) time and getting the top K should be O(k) time.

It uses 3 data structures:
- Dictionary / HashMap to store the count of each item
- Indexed Min Heap to store the top K items
- Indexed Max Heap to store the remaining items

This way, when an item is added or removed to/from the tracker, it takes only O(1) time to compare that item's new count to the smallest item in the top-K/largest item outside the top-K.

The Indexed Heaps allow for O(log(n)) updates when the item counts change.
