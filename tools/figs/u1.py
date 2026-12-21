from svg import Fig
f = Fig(880, 300)
f.text(20, 28, 'A MonoBehaviour\'s life: Unity calls your methods, you never call them', size=14, weight=700, mono=False)
start = [('Awake', 'once, on load'), ('OnEnable', 'each enable'), ('Start', 'before 1st frame')]
for i, (n, s) in enumerate(start):
    f.box(20 + i * 128, 60, 112, 56, n, col='u', sub=s, size=13)
    if i: f.arrow(20 + i * 128 - 14, 88, 20 + i * 128 - 2, 88)
f.rect(410, 46, 330, 140, fill='k', stroke='k', op=.06, dash='5 4')
f.text(575, 66, 'every frame', size=11, anchor='middle', fill='mute')
loop = [('FixedUpdate', '0..n times'), ('Update', 'once'), ('LateUpdate', 'once')]
for i, (n, s) in enumerate(loop):
    f.box(422 + i * 106, 80, 96, 56, n, col='k', sub=s, size=12)
    if i: f.arrow(422 + i * 106 - 8, 108, 422 + i * 106 - 1, 108)
f.path('M 680 140 C 680 176, 470 176, 470 140', stroke='k', arrow=True, dash='4 3')
f.text(575, 178, 'render, then the next frame', size=11, anchor='middle', fill='mute')
f.arrow(390, 88, 408, 100)
end = [('OnDisable', 'each disable'), ('OnDestroy', 'once, at the end')]
for i, (n, s) in enumerate(end):
    f.box(410 + i * 170, 214, 150, 52, n, col='o', sub=s, size=13)
f.arrow(575, 186, 485, 212)
f.arrow(562, 240, 578, 240)
f.text(20, 230, 'Physics runs at a fixed rate (FixedUpdate);', size=12)
f.text(20, 250, 'drawing runs as fast as it can (Update).', size=12)
f.text(20, 280, 'Fields marked [SerializeField] are set in the Inspector before Awake runs.', size=12, fill='mute')
f.save('u1-lifecycle')
