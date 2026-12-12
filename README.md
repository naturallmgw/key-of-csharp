# Key of C#

A website where students learn C# from their first program through advanced topics and down to how .NET runs their code. Working title.

## Run it on your computer

```sh
npm install
npm run dev
```

Then open the address it prints (it ends in `/key-of-csharp/`).

## How it's organised

- `src/data/curriculum.js`: the whole course map. Five movements (Foundations, Types and objects, Advanced C#, Core, and the optional Applied track for Unity and the web) and their modules.
- `src/pages/lessons/*.mdx`: one file per lesson, written in Markdown. The frontmatter at the top sets the title, track and module.
- `src/layouts/`: the page frame and the lesson frame.
- `public/widgets.js`: the interactive parts: the source-to-machine-code explorer, the memory stepper, the LINQ flow, quizzes, progress, the course score and copy buttons. Their content (stages, steps, quiz questions) lives near the top of each section in this file.
- `public/styles.css`: all the styling. Light ("paper") and dark ("concert hall") themes share one set of CSS variables.

## Adding a lesson

1. Write `src/pages/lessons/<slug>.mdx`, copying the frontmatter from an existing lesson.
2. In `src/data/curriculum.js`, put `'<slug>'` in that module's sixth field so the course map links to it.
3. For a quiz, add questions under `QUIZ` in `public/widgets.js` and drop `<div class="quiz" data-q="your-id"></div>` into the lesson.

## Publishing

Every push to `main` builds the site and publishes it with GitHub Pages (see `.github/workflows/deploy.yml`). In the repository's Settings > Pages, set Source to "GitHub Actions" once.

If the repository isn't called `key-of-csharp`, change `base` in `astro.config.mjs` to match.
