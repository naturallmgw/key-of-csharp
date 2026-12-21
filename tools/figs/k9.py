from svg import Fig
f = Fig(880, 300)
f.text(20, 28, 'await, unrolled: check, register a continuation, return, resume', size=14, weight=700, mono=False)
steps = ['awaiter = task.GetAwaiter()', 'if (awaiter.IsCompleted) keep going (no suspension)', 'else: save locals and state = 1 in the state machine', 'awaiter.OnCompleted(MoveNext)   // the continuation', 'return to the caller (the thread is free)', '... later, the task completes on some thread ...', 'MoveNext(): switch (state) case 1: result = awaiter.GetResult()']
for i, s in enumerate(steps):
    y = 56 + i * 32
    col = 'o' if i == 5 else 'a'
    f.rect(24, y, 830, 26, fill=col, stroke='none', op=.1, r=4)
    f.text(36, y + 18, f'{i + 1}. {s}', size=12)
f.text(24, 290, 'A SynchronizationContext, if present, decides which thread runs the continuation.', size=12)
f.save('k9-async')
