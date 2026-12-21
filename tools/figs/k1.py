from svg import Fig
f = Fig(880, 300)
f.text(20, 28, 'What happens between "dotnet run" and your first line of Main', size=14, weight=700, mono=False)
steps = [('dotnet run', 'the SDK builds\nProgram.cs -> app.dll', 'k'), ('dotnet (host)', 'reads app.runtimeconfig.json,\npicks a runtime version', 'a'), ('CoreCLR starts', 'GC heap, thread pool,\ntype loader', 'o'), ('JIT', 'compiles Main from IL\nto machine code', 'f'), ('Main runs', 'each new method is\ncompiled on first call', 'u')]
for i, (n, sub, col) in enumerate(steps):
    x = 18 + i * 172
    f.rect(x, 62, 152, 150, fill=col, stroke=col, op=.12)
    f.text(x + 76, 92, n, size=13, weight=700, anchor='middle')
    for j, line in enumerate(sub.split('\n')):
        f.text(x + 76, 130 + j * 18, line, size=10.5, anchor='middle', fill='mute')
    if i: f.arrow(x - 18, 137, x - 2, 137)
f.text(20, 250, 'SDK = compilers and tools.  Runtime = CoreCLR + the base class library.  C# version and .NET version are separate numbers.', size=11.5)
f.text(20, 274, 'C# 14 ships with .NET 10; the language is just the front of a much larger machine.', size=11.5)
f.save('k1-dotnet')
