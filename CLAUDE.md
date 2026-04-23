# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project Layout

All application code lives under `Client/`. There is no backend yet — this is a Vue 3 SPA.

```
Client/
  src/
    assets/          # Global CSS (main.css)
    components/
      layout/        # Layout components (Navbar.vue)
    router/          # Vue Router (createWebHistory)
    stores/          # Pinia stores (nav.ts, counter.ts)
    theme/           # PrimeVue theme preset (Noir, based on Aura)
    views/           # Page components (HomeView, AboutView, ProjectsView, ContactView)
    __tests__/       # Vitest unit tests
  vite.config.ts
  vitest.config.ts
  eslint.config.ts
```

Path alias `@` maps to `Client/src/`.

## Commands

All commands run from `Client/`:

```bash
npm run dev          # Vite dev server
npm run build        # type-check + build
npm run test:unit    # Vitest (jsdom environment)
npm run lint         # oxlint + eslint (both with --fix)
npm run format       # oxfmt on src/
npm run type-check   # vue-tsc only
```

## Stack

- **Vue 3** with `<script setup lang="ts">` (Composition API)
- **Pinia** for state — stores go in `src/stores/`
- **Vue Router** with `createWebHistory`
- **Vite** with `@vitejs/plugin-vue` and `@tailwindcss/vite`
- **Tailwind CSS v4** — integrated via Vite plugin, no config file needed
- **PrimeVue 4** — component library; configured in `main.ts` with the custom `Noir` preset
  - Icons via `primeicons` (imported globally in `main.ts`)
  - Theme tokens available as CSS variables (`--p-surface-*`, `--p-primary-color`, etc.)
  - `tailwindcss-primeui` plugin bridges Tailwind and PrimeVue design tokens
- **Vitest** + `@vue/test-utils` for unit tests

## Style

- No semicolons, single quotes (enforced by oxfmt via `.oxfmtrc.json`)
- 2-space indent, 100-char line length (`.editorconfig`)
- Linting: oxlint (Rust, fast) + ESLint with vue/typescript rules; both run together via `npm run lint`
- `noUncheckedIndexedAccess: true` in `tsconfig.app.json`
- Vue components must use multi-word names (`defineOptions({ name: 'AppFoo' })` for single-word filenames)

## Conventions

- Nav items are driven by the `useNavStore` store (`src/stores/nav.ts`) — add/reorder items there
- The sidebar (hamburger → PrimeVue `Drawer`) lives in `Navbar.vue` and closes on navigation
- Views are lazy-loaded in the router except `HomeView`
