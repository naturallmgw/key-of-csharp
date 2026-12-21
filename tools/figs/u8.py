from svg import Fig
f = Fig(880, 270)
f.text(20, 28, 'From a commit to something people can install', size=14, weight=700, mono=False)
steps = [('git push', 'to main or a tag', 'line'), ('CI: build', 'dotnet build', 'k'), ('CI: test', 'dotnet test', 'a'), ('publish', 'dotnet publish', 'o')]
for i, (n, s, col) in enumerate(steps):
    x = 20 + i * 172
    f.box(x, 60, 150, 64, n, col=col, sub=s, size=13)
    if i: f.arrow(x - 20, 92, x - 2, 92)
outs = [('NuGet package', 'dotnet pack', 'u'), ('single-file app', 'or NativeAOT', 'f'), ('container image', 'dotnet publish /t:', 'vio')]
for i, (n, s, col) in enumerate(outs):
    y = 40 + i * 62
    f.box(712, y, 150, 52, n, col=col, sub=s, size=12)
    f.arrow(688, 92, 710, y + 26)
f.text(20, 172, 'GitHub Actions runs these steps on a clean machine for every push,', size=12)
f.text(20, 192, 'so "it works on my machine" becomes "it works on a fresh machine".', size=12)
f.text(20, 238, 'A version tag (v1.2.0) can trigger the release: pack, publish, attach files.', size=12, fill='mute')
f.save('u8-ship')
