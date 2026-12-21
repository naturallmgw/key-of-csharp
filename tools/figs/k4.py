from svg import Fig
f = Fig(880, 290)
f.text(20, 28, 'Tiered compilation: start fast, then recompile what turns out to be hot', size=14, weight=700, mono=False)
tiers = [('IL', 'in the assembly', 'mute'), ('Tier 0', 'quick, unoptimised,\ncounts calls', 'a'), ('Tier 0 + PGO', 'instrumented: records\ntypes and branches', 'o'), ('Tier 1', 'fully optimised, using\nthe recorded profile', 'f')]
for i, (n, sub, col) in enumerate(tiers):
    x = 24 + i * 215
    f.rect(x, 66, 190, 120, fill=col, stroke=col, op=.12)
    f.text(x + 95, 96, n, size=14, weight=700, anchor='middle')
    for j, line in enumerate(sub.split('\n')):
        f.text(x + 95, 130 + j * 18, line, size=11, anchor='middle', fill='mute')
    if i: f.arrow(x - 25, 126, x - 2, 126)
f.text(254, 210, 'first call', size=11, fill='mute'); f.text(470, 210, 'after ~30 calls', size=11, fill='mute'); f.text(680, 210, 'after more calls', size=11, fill='mute')
f.text(24, 250, 'A long loop inside a Tier 0 method is switched to optimised code mid-run: on-stack replacement (OSR).', size=12)
f.text(24, 272, 'ReadyToRun ships precompiled code to start faster; Native AOT compiles everything ahead of time, no JIT at all.', size=12)
f.save('k4-jit')
