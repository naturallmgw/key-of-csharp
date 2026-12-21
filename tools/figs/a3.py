from svg import Fig
f = Fig(880, 310)
f.text(20, 28, 'foreach asks for one item at a time; yield return pauses the method between items', size=14, weight=700, mono=False)
f.rect(30, 60, 340, 200, fill='a', stroke='a', op=.08)
f.text(46, 84, 'your iterator method', size=12.5, weight=700)
code = ['IEnumerable<int> Evens()', '{', '    yield return 0;   // pause 1', '    yield return 2;   // pause 2', '    yield return 4;   // pause 3', '}                     // done']
f.lines(46, 110, code, size=12)
f.rect(510, 60, 340, 200, fill='o', stroke='o', op=.08)
f.text(526, 84, 'what foreach compiles to', size=12.5, weight=700)
code2 = ['var e = Evens().GetEnumerator();', 'while (e.MoveNext())', '{', '    var x = e.Current;', '    ...', '}']
f.lines(526, 110, code2, size=12)
f.arrow(510, 150, 372, 150); f.text(441, 142, 'MoveNext()', size=11, anchor='middle', fill='mute')
f.arrow(372, 176, 510, 176); f.text(441, 194, 'true, Current', size=11, anchor='middle', fill='mute')
f.text(30, 290, 'The compiler turns the method into a state machine: each MoveNext runs to the next yield and stops.', size=12)
f.save('a3-iterators')
