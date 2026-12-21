from svg import Fig
f = Fig(880, 300)
f.text(20, 28, 'C# compiles twice: to IL when you build, to machine code when it runs', size=14, weight=700, mono=False)
steps = [('Program.cs', 'your C#', 'f'), ('Roslyn', 'the C# compiler', 'o'), ('Hello.dll', 'IL + metadata', 'a'), ('CLR + JIT', 'the runtime', 'k'), ('x64 / Arm64', 'machine code', 'u')]
for i, (t, sub, col) in enumerate(steps):
    x = 20 + i * 172
    f.box(x, 56, 148, 70, t, col=col, sub=sub)
    if i < 4: f.arrow(x + 150, 91, x + 170, 91, stroke='ink')
f.text(20, 160, 'dotnet build', size=12.5, weight=700, fill='vio'); f.text(130, 160, 'runs Roslyn once, on your machine', size=12)
f.text(20, 184, 'dotnet run', size=12.5, weight=700, fill='vio'); f.text(130, 184, 'builds if needed, then starts the runtime, which JIT-compiles each method the first time it is called', size=12)
f.text(20, 222, 'Console.WriteLine("Hello, World!");', size=12.5)
f.text(20, 246, 'ldstr "Hello, World!"   call void [System.Console]System.Console::WriteLine(string)', size=12, fill='a')
f.text(20, 270, 'lea rdi, [string]   call System.Console.WriteLine', size=12, fill='u')
f.text(720, 222, 'C#', size=11, fill='mute'); f.text(720, 246, 'IL', size=11, fill='mute'); f.text(720, 270, 'machine code (simplified)', size=11, fill='mute')
f.save('f1-pipeline')
