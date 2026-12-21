from svg import Fig
f = Fig(880, 330)
f.text(20, 28, 'A class is a blueprint; new makes an object on the heap; variables hold references to it', size=14, weight=700, mono=False)
f.rect(20, 50, 230, 170, fill='o', stroke='o', op=.08, r=10, dash='6 4')
f.text(36, 74, 'class Account', size=13, weight=700)
for i, t in enumerate(['string Owner', 'decimal Balance', 'Deposit(amount)', 'Withdraw(amount)']):
    f.text(48, 102 + i * 24, t, size=12, fill='ink' if i < 2 else 'vio')
f.text(20, 240, 'the blueprint: no data yet', size=11.5, fill='mute')
f.text(290, 74, 'stack (variables)', size=12, fill='mute')
for i, (n, tgt) in enumerate([('a', 0), ('b', 1), ('c', 0)]):
    y = 92 + i * 50
    f.cells(290, y, [n], w=60, col='f'); f.text(356, y + 22, 'ref', size=11, fill='mute')
f.text(560, 74, 'managed heap (objects)', size=12, fill='mute')
objs = [('Owner "Ana"', 'Balance 150'), ('Owner "Bo"', 'Balance 20')]
for i, (l1, l2) in enumerate(objs):
    y = 92 + i * 110
    f.rect(560, y, 200, 70, fill='a', stroke='a', op=.12, r=8)
    f.text(576, y + 28, l1, size=12); f.text(576, y + 50, l2, size=12)
f.arrow(384, 109, 556, 118, stroke='ink'); f.arrow(384, 159, 556, 222, stroke='ink'); f.arrow(384, 209, 556, 135, stroke='ink')
f.text(290, 268, 'var c = a;  copies the reference, not the object: a and c are the same account.', size=12.5)
f.text(290, 292, 'c.Deposit(50) is seen through a too.', size=12.5, fill='mute')
f.save('o1-objects')
