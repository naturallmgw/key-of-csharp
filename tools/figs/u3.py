from svg import Fig
f = Fig(880, 270)
f.text(20, 28, 'A coroutine is an iterator that Unity resumes once a frame', size=14, weight=700, mono=False)
for i in range(7):
    f.rect(30 + i * 118, 50, 104, 30, fill='k', stroke='k', op=.1, r=4)
    f.text(82 + i * 118, 70, f'frame {i + 1}', size=12, anchor='middle')
code = [('Fade() starts', 0), ('alpha 0.33', 1), ('alpha 0.67', 2), ('alpha 1.0', 3), ('WaitForSeconds(1)', 4), ('...', 5), ('done', 6)]
for t, i in code:
    col = 'u' if i not in (5,) else 'mute'
    f.box(30 + i * 118, 104, 104, 44, t, col='u' if t != '...' else 'line', size=11)
    if i < 6: f.arrow(30 + i * 118 + 104, 126, 30 + (i + 1) * 118 - 2, 126, stroke='line')
f.text(30, 184, 'yield return null;          pause here, resume next frame', size=12)
f.text(30, 206, 'yield return new WaitForSeconds(1);  resume once a second has passed', size=12)
f.text(30, 228, 'await Awaitable.NextFrameAsync();    the same idea with async and await', size=12)
f.text(30, 256, 'All of it runs on the main thread: nothing here is parallel.', size=12, fill='mute')
f.save('u3-coroutine')
