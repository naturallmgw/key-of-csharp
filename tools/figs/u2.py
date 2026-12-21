from svg import Fig
f = Fig(880, 280)
f.text(20, 28, 'Frame times: a GC pause is a dropped frame', size=14, weight=700, mono=False)
def frames(y, label, spikes, col):
    f.text(20, y - 8, label, size=12, weight=700)
    for i in range(30):
        h = 70 if i in spikes else 14 + (i * 7) % 6
        f.rect(20 + i * 27, y + 80 - h, 20, h, fill=col if i not in spikes else 'bad', stroke='none', op=.55, r=2)
    f.line(20, y + 80 - 33, 830, y + 80 - 33, stroke='mute', dash='4 4')
    f.text(836, y + 80 - 29, '16.7 ms', size=10, fill='mute')
f.text(0, 0, '')
frames(56, 'allocating every frame: garbage builds up, then the GC stops everything', {9, 21}, 'o')
frames(170, 'pooled and allocation-free: steady frames, nothing for the GC to do', set(), 'a')
f.save('u2-frames')
