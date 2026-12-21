from svg import Fig
f = Fig(880, 290)
f.text(20, 28, 'Measure, find, fix, measure again', size=14, weight=700, mono=False)
steps = [('Measure', 'Stopwatch, counters,\nBenchmarkDotNet', 'a'), ('Find', 'profiler, flame graph,\nallocation report', 'o'), ('Fix', 'the one hot spot,\nnot everything', 'f'), ('Verify', 'same benchmark,\ncompare numbers', 'k')]
for i, (n, sub, col) in enumerate(steps):
    x = 24 + i * 215
    f.rect(x, 64, 190, 110, fill=col, stroke=col, op=.12)
    f.text(x + 95, 94, n, size=14, weight=700, anchor='middle')
    for j, line in enumerate(sub.split('\n')): f.text(x + 95, 126 + j * 18, line, size=11, anchor='middle', fill='mute')
    if i: f.arrow(x - 25, 119, x - 2, 119)
f.path('M 780 176 C 780 230, 120 230, 120 176', stroke='vio', arrow=True, dash='5 4')
f.text(450, 246, 'repeat until fast enough', size=11.5, anchor='middle', fill='vio')
f.text(24, 278, 'Guessing where time goes is wrong more often than right. A profiler is never wrong about where it went.', size=12)
f.save('k12-perf')
