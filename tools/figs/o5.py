from svg import Fig
f = Fig(880, 320)
f.text(20, 28, 'An interface is a contract: any class that signs it can be plugged in', size=14, weight=700, mono=False)
f.rect(300, 50, 280, 90, fill='a', stroke='a', op=.12, r=12)
f.text(316, 76, 'interface IScorer', size=13, weight=700)
f.text(316, 100, 'int Score(Run run);', size=12.5); f.text(316, 122, 'string Name { get; }', size=12.5)
impl = [('TimeScorer', 'fast runs win'), ('CoinScorer', 'most coins win'), ('StyleScorer', 'tricks and combos')]
for i, (n, d) in enumerate(impl):
    x = 40 + i * 280
    f.box(x, 200, 240, 60, n, col='o', sub=d)
    f.path(f'M{x+120} 198 L440 144', stroke='a', sw=1.5, dash='5 4', arrow=True)
f.text(40, 290, 'class Leaderboard(IScorer scorer) only knows the contract, so any scorer works, including ones written later.', size=12)
f.text(610, 80, 'a class can sign', size=11.5, fill='mute'); f.text(610, 96, 'many interfaces,', size=11.5, fill='mute'); f.text(610, 112, 'but has one base class', size=11.5, fill='mute')
f.save('o5-interfaces')
