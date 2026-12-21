from svg import Fig
f = Fig(880, 320)
f.text(20, 28, 'Four loops, one question each: when do I check, and what do I step through?', size=14, weight=700, mono=False)
cards = [('while (cond)', 'check first,', 'may run 0 times', 'f'), ('do { } while (cond);', 'run first, check after,', 'runs at least once', 'o'),
         ('for (init; cond; step)', 'a counter in one line,', 'best for "n times"', 'a'), ('foreach (var x in items)', 'every item in order,', 'no index to get wrong', 'k')]
for i, (head, l1, l2, col) in enumerate(cards):
    x = 20 + i * 214
    f.rect(x, 48, 200, 150, fill=col, stroke=col, op=.10, r=12)
    f.text(x + 14, 76, head, size=12, weight=700)
    # little flow drawing
    f.circle(x + 100, 116, 18, fill=col, stroke=col)
    f.text(x + 100, 121, '?' if i != 3 else 'x', size=14, anchor='middle', weight=700, fill='bg')
    f.path(f'M{x+118} 116 C{x+170} 116 {x+170} 150 {x+118} 150 L{x+82} 150 C{x+30} 150 {x+30} 116 {x+80} 116', stroke=col, sw=2, arrow=True)
    f.text(x + 14, 178, l1, size=11.5)
    f.text(x + 14, 192, l2, size=11.5, fill='mute')
f.text(20, 236, 'Inside any loop:', size=12.5, weight=700)
f.text(20, 260, 'break      leave the loop now', size=12.5)
f.text(20, 282, 'continue   skip the rest of this pass, go to the next one', size=12.5)
f.text(470, 260, 'return     leave the whole method', size=12.5)
f.text(470, 282, 'a switch   picks one branch out of many', size=12.5)
f.save('f4-loops')
