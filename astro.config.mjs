import { defineConfig } from 'astro/config';
import mdx from '@astrojs/mdx';

// GitHub Pages serves the site at https://<user>.github.io/<repository>/
// If the repository gets another name, change base to match it.
export default defineConfig({
  site: 'https://naturallmgw.github.io',
  base: '/key-of-csharp',
  trailingSlash: 'always',
  integrations: [mdx()],
  markdown: {
    shikiConfig: {
      themes: { light: 'catppuccin-latte', dark: 'catppuccin-mocha' },
      defaultColor: false,
    },
  },
});
