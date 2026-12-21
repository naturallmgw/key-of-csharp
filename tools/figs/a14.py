from svg import Fig
f = Fig(880, 270)
f.text(20, 28, 'Every test has the same three parts', size=14, weight=700, mono=False)
parts = [('Arrange', 'var account = new Account(100);', 'a'), ('Act', 'account.Withdraw(30);', 'o'), ('Assert', 'Assert.Equal(70, account.Balance);', 'k')]
for i, (n, code, col) in enumerate(parts):
    x = 24 + i * 285
    f.rect(x, 64, 260, 110, fill=col, stroke=col, op=.12)
    f.text(x + 16, 92, n, size=14, weight=700)
    f.text(x + 16, 128, code, size=11)
    if i: f.arrow(x - 24, 119, x - 2, 119)
f.text(24, 214, 'A test runner finds every [Fact], runs each in isolation, and reports pass or fail.', size=12)
f.text(24, 238, 'Good tests are fast, independent, repeatable, and fail for exactly one reason.', size=12)
f.save('a14-testing')
