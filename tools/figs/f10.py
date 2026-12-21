from svg import Fig
f = Fig(880, 330)
f.text(20, 28, 'What lives in a .NET solution, and what the dotnet command does with it', size=14, weight=700, mono=False)
f.rect(20, 46, 400, 260, fill='f', stroke='f', op=.05, r=12)
f.text(36, 70, 'Game.sln', size=13, weight=700); f.text(140, 70, 'a list of projects', size=11.5, fill='mute')
f.rect(36, 84, 368, 92, fill='o', stroke='o', op=.10, r=8)
f.text(50, 106, 'Game/Game.csproj', size=12.5, weight=700); f.text(50, 126, 'Program.cs  Player.cs  ...', size=12)
f.text(50, 146, '<PackageReference Include="Spectre.Console" />', size=11.5, fill='mute')
f.text(50, 164, '<ProjectReference Include="../Engine/Engine.csproj" />', size=11.5, fill='mute')
f.rect(36, 186, 368, 52, fill='a', stroke='a', op=.10, r=8)
f.text(50, 208, 'Engine/Engine.csproj', size=12.5, weight=700); f.text(50, 226, 'a class library: builds a .dll', size=12)
f.rect(36, 248, 368, 46, fill='k', stroke='k', op=.10, r=8)
f.text(50, 270, 'Tests/Tests.csproj', size=12.5, weight=700); f.text(50, 286, 'references Engine, runs with dotnet test', size=11.5)
cmds = [('dotnet new console -o Game', 'make a project from a template'), ('dotnet add package Spectre.Console', 'add a NuGet package'),
        ('dotnet restore', 'download packages (build does it too)'), ('dotnet build', 'compile to bin/Debug/net10.0/'),
        ('dotnet run', 'build if needed, then run'), ('dotnet test', 'run the test projects'), ('dotnet publish -c Release', 'make something to ship')]
for i, (c, d) in enumerate(cmds):
    f.text(450, 70 + i * 36, c, size=12, weight=700, fill='vio'); f.text(450, 86 + i * 36, d, size=11.5, fill='mute')
f.save('f10-projects')
