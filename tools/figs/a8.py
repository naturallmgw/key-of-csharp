from svg import Fig
f = Fig(880, 300)
f.text(20, 28, 'await gives the thread back while you wait, and picks up where it left off', size=14, weight=700, mono=False)
f.text(24, 62, 'one thread, three downloads', size=12, fill='mute')
lanes = [('page A', 40, 260, 'a'), ('page B', 60, 330, 'o'), ('page C', 80, 220, 'f')]
for i, (n, start, end, col) in enumerate(lanes):
    y = 80 + i * 44
    f.text(24, y + 20, n, size=12, weight=700)
    f.rect(100 + start, y, 30, 30, fill=col, stroke=col, op=.5, r=4)
    f.rect(130 + start, y, end - start - 30, 30, fill=col, stroke=col, op=.1, r=4, dash='4 3')
    f.text(130 + start + (end - start - 30) / 2, y + 20, 'awaiting the network', size=10.5, anchor='middle', fill='mute')
    f.rect(100 + end, y, 30, 30, fill=col, stroke=col, op=.5, r=4)
f.text(460, 98, 'solid: the thread is running your code', size=11.5)
f.text(460, 120, 'dashed: no thread is used at all', size=11.5)
f.text(460, 142, 'total time is the longest wait, not the sum', size=11.5)
f.text(24, 238, 'var a = GetAsync(urlA); var b = GetAsync(urlB);  // both start now', size=12)
f.text(24, 260, 'await Task.WhenAll(a, b);                          // then wait for both', size=12)
f.text(24, 286, 'async is about waiting efficiently. Making CPU work faster is parallelism (Advanced 9).', size=12)
f.save('a8-async')
