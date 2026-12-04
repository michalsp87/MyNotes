# 0004. Use Playwright for frontend end-to-end tests

## Status

Accepted

## Context

The React frontend (see [0003](0003-use-react-for-frontend.md)) has no automated tests that exercise it in a real browser. User flows such as clicking a button and checking the updated UI can only be verified manually, which is slow and easy to skip before a merge.

Alternatives considered:

- **Cypress**: mature and popular, but WebKit support is experimental and running several browsers in parallel requires a paid service.
- **Selenium / WebDriver**: broad browser support, but more setup and boilerplate, and no built-in waiting for elements.
- **Component tests only (Vitest + Testing Library)**: fast, but they run in a simulated DOM and do not cover real browser behavior or the app as a whole.

## Decision

Use Playwright with `@playwright/test` for end-to-end tests of the web frontend.

- Tests live in `frontend/e2e` and are written in TypeScript.
- The configuration lives in `frontend/playwright.config.ts`. Playwright starts the Vite dev server through `webServer`, so the tests don't depend on a manually started app.
- Locators use user-facing roles and text (`getByRole`, `getByText`), or `data-testid` where no stable accessible name exists. CSS classes and DOM structure are not used as selectors.
- Tests rely on Playwright's auto-waiting assertions (`expect(...).toHaveText`) instead of fixed delays.
- The tests cover the Chromium, Firefox and WebKit engines. Locally, running only `--project=chromium` is enough for a fast feedback loop.
- CI runs the tests from a workflow in the repository root `.github/workflows`, triggered by changes under `frontend/`. GitHub Actions ignores workflows stored in subfolders.

## Consequences

- Regressions in key user flows are caught automatically before merging.
- Browser binaries add roughly 100–150 MB per engine locally and in CI, and three engines make the run about three times slower than Chromium alone.
- End-to-end tests are slower and more fragile than unit tests, so they should cover only the key user flows, not every detail.
- Flows that call the backend API need either a running API with test data or mocked responses (`page.route`). Start with mocked responses for frontend-only tests, and decide on full-stack tests separately.
- Branded browsers that Playwright does not support (for example Opera) are not tested. They share the Chromium engine, which is covered.
