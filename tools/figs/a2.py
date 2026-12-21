from svg import Fig
f = Fig(880, 300)
f.text(20, 28, 'An event is a delegate list that only its owner can raise', size=14, weight=700, mono=False)
f.rect(30, 70, 250, 150, fill='o', stroke='o', op=.1)
f.text(46, 96, 'Health (publisher)', size=12.5, weight=700)
f.text(46, 126, 'event Died', size=12)
f.text(46, 148, 'event Changed', size=12)
f.text(46, 186, 'Died?.Invoke(this, args)', size=11.5, fill='vio')
f.text(46, 206, 'only Health can raise it', size=11, fill='mute')
subs = [('UI health bar', 'Changed += bar.Redraw', 'a'), ('Sound', 'Died += sfx.PlayDeath', 'f'), ('Score', 'Died += score.AddKill', 'k')]
for i, (n, code, col) in enumerate(subs):
    y = 60 + i * 62
    f.rect(470, y, 380, 50, fill=col, stroke=col, op=.1)
    f.text(486, y + 21, n + ' (subscriber)', size=12, weight=700)
    f.text(486, y + 40, code, size=11.5)
    f.arrow(280, 145, 468, y + 25)
f.text(30, 262, 'Subscribers add (+=) and remove (-=) handlers. Outsiders cannot call Died() or reset it with =.', size=12)
f.text(30, 285, 'The publisher holds a reference to every subscriber, so forgetting -= keeps them alive.', size=12)
f.save('a2-events')
