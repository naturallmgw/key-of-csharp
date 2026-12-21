from svg import Fig
f = Fig(880, 270)
f.text(20, 28, 'An ASP.NET Core request goes through the middleware pipeline to an endpoint', size=14, weight=700, mono=False)
steps = [('HTTP request', 'GET /scores/top', 'mute'), ('exception\nhandler', None, 'o'), ('HTTPS,\nCORS, auth', None, 'o'), ('routing', 'picks endpoint', 'k'), ('endpoint', 'your lambda', 'a')]
for i, (n, s, col) in enumerate(steps):
    x = 20 + i * 172
    f.rect(x, 60, 150, 80, fill=col if col != 'mute' else 'line', stroke=col if col != 'mute' else 'line', op=.12)
    lines = n.split('\n')
    for j, l in enumerate(lines): f.text(x + 75, 92 + j * 17 - (8 if len(lines) > 1 else 0), l, size=13, weight=700, anchor='middle')
    if s: f.text(x + 75, 124, s, size=11, anchor='middle', fill='mute')
    if i: f.arrow(x - 20, 92, x - 2, 92)
f.path('M 790 142 C 790 200, 100 200, 100 142', stroke='a', arrow=True, dash='5 4')
f.text(445, 196, 'the response flows back out through the same middleware', size=11.5, anchor='middle', fill='a')
f.text(20, 236, 'The endpoint\'s parameters are filled in for you: route values, the JSON body, and services', size=12)
f.text(20, 254, 'from dependency injection (a database context, a logger) created for each request.', size=12)
f.save('u5-pipeline')
