from svg import Fig
f = Fig(880, 290)
f.text(20, 28, 'Load contexts: separate rooms for separate sets of assemblies', size=14, weight=700, mono=False)
f.rect(24, 60, 300, 180, fill='a', stroke='a', op=.1)
f.text(40, 84, 'Default context', size=12.5, weight=700); f.lines(40, 112, ['System.Private.CoreLib', 'YourApp.dll', 'PluginContracts.dll'], size=12)
for i, (n, ver) in enumerate([('Plugin A context (collectible)', 'Json 13.0'), ('Plugin B context (collectible)', 'Json 12.0')]):
    y = 60 + i * 96
    f.rect(400, y, 450, 84, fill='o', stroke='o', op=.1)
    f.text(416, y + 24, n, size=12.5, weight=700); f.text(416, y + 50, f'PluginX.dll, Newtonsoft.{ver}', size=11.5)
    f.text(416, y + 70, 'can be unloaded when nothing refers to it', size=10.5, fill='mute')
    f.arrow(398, y + 42, 326, 150)
f.text(24, 274, 'Plugins share only the contracts from the default context, so each can use its own versions of everything else.', size=12)
f.save('k11-loading')
