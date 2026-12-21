from svg import Fig
f = Fig(880, 330)
f.text(20, 28, 'What each collection is built from, and what its operations cost', size=14, weight=700, mono=False)
rows = [('List<T>', 'growable array', 'O(1) by index, O(1)* add at end, O(n) insert or search'),
        ('Dictionary<K,V>', 'hash table of buckets', 'O(1) average add, lookup and remove by key'),
        ('HashSet<T>', 'hash table, keys only', 'O(1) average Contains, Add, Remove'),
        ('SortedDictionary<K,V>', 'red-black tree', 'O(log n) everything, keys kept in order'),
        ('Queue<T> / Stack<T>', 'circular array / array', 'O(1) enqueue, dequeue, push, pop'),
        ('PriorityQueue<T,P>', 'binary heap in an array', 'O(log n) enqueue and dequeue, O(1) peek'),
        ('LinkedList<T>', 'nodes with prev and next', 'O(1) insert next to a node, O(n) to find it')]
for i, (n, how, cost) in enumerate(rows):
    y = 52 + i * 36
    f.rect(16, y, 848, 30, fill='a' if i % 2 == 0 else 'k', stroke='none', op=.07, r=6)
    f.text(24, y + 20, n, size=12.5, weight=700); f.text(230, y + 20, how, size=11.5, fill='mute'); f.text(450, y + 20, cost, size=11.5)
f.text(20, 318, '* amortised: an add is usually instant, and occasionally copies the whole array into one twice the size.', size=11.5)
f.save('a6-collections')
