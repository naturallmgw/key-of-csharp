from svg import Fig
f = Fig(880, 300)
f.text(20, 28, 'Instance members belong to each object; static members belong to the class, once', size=14, weight=700, mono=False)
f.rect(20, 50, 260, 210, fill='o', stroke='o', op=.07, r=12, dash='6 4')
f.text(36, 74, 'class Enemy', size=13, weight=700)
f.text(36, 102, 'static int Count', size=12, fill='vio'); f.text(36, 120, 'static Enemy Spawn(...)', size=12, fill='vio')
f.text(36, 148, 'one copy, reached through the class:', size=11, fill='mute'); f.text(36, 166, 'Enemy.Count', size=12)
f.cells(36, 186, ['3'], w=60, col='k'); f.text(104, 208, 'the only Count', size=11, fill='mute')
for i, (n, hp) in enumerate([('goblin', 30), ('troll', 80), ('bat', 5)]):
    x = 330 + i * 180
    f.rect(x, 70, 160, 90, fill='a', stroke='a', op=.12, r=8)
    f.text(x + 12, 94, f'Name "{n}"', size=12); f.text(x + 12, 116, f'Hp {hp}', size=12)
    f.text(x + 12, 146, 'each object has its own', size=10.5, fill='mute')
    f.path(f'M{x+80} 160 C {x+80} 220 160 230 100 216', stroke='mute', dash='4 4')
f.text(330, 196, 'instance fields: one set per object, reached through a reference:', size=11.5, fill='mute')
f.text(330, 216, 'goblin.Hp', size=12)
f.text(330, 260, 'static methods have no "this": they can\'t touch Name or Hp without an object.', size=12)
f.save('o3-static')
