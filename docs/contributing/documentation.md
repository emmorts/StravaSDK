---
title: Contribute to the documentation
description: Build, preview, and update StravaSDK's branded Zensical site, generated API reference, and PlantUML diagrams.
---

# Contribute to the documentation

The documentation combines hand-written Markdown with API pages generated from C# XML comments. [Diátaxis](https://diataxis.fr/) determines where each hand-written page belongs. Zensical renders the site with a custom visual identity, self-hosted fonts, and directory-aware navigation.

## Documentation layout

| Path | Purpose |
| --- | --- |
| `docs/tutorials/` | Guided learning with a working result |
| `docs/how-to/` | Steps for a specific real-world task |
| `docs/explanation/` | Design, behavior, and tradeoffs |
| `docs/reference/` | Concise factual lookup material |
| `docs/api/` | Generated API Markdown; only `.nav.yml` is maintained manually |
| `docs/diagrams/` | PlantUML sources and the shared `_brand.inc` theme |
| `docs/assets/brand/` | Route logo and telemetry artwork |
| `docs/assets/diagrams/` | Generated SVG files |
| `docs/assets/fonts/` | Self-hosted fonts and their license files |
| `docs/stylesheets/extra.css` | Brand tokens, site styling, and responsive layouts |
| `overrides/home.html` | Custom home-page template |
| `zensical.toml` | Site, navigation, theme, and Markdown configuration |
| `docs/defaultdocumentation.json` | C# API generation settings |

Tutorials should not become reference tables. How-to guides should solve one task. Explanations should discuss why behavior exists. Reference pages should state exact defaults and constraints without a walkthrough. Link between modes instead of repeating the same content.

## Build locally

Prerequisites:

- .NET 10 SDK;
- Python 3 with `venv`;
- Bash and `curl`;
- [mise](https://mise.jdx.dev/) for the configured Java runtime.

Run:

```bash
mise install
./docs/build.sh
```

For a live preview:

```bash
./docs/build.sh --serve
```

The script performs the same steps as CI:

1. creates an isolated Python environment and installs pinned Zensical;
2. restores the pinned .NET API generator;
3. restores and builds `StravaSDK` in Release mode with XML documentation;
4. downloads and checksum-verifies PlantUML 1.2026.10;
5. renders every PlantUML source to SVG with the shared brand theme;
6. generates API Markdown from `StravaSDK.dll` and `StravaSDK.xml`;
7. runs `zensical build --strict`.

Strict mode treats broken internal links, invalid navigation, and other documentation warnings as build failures.

## Update navigation

Each `.nav.yml` controls its directory's title and item order. Top-level sections become sticky navigation tabs. Keep the order aligned with the reader's journey: Home, Tutorials, How-to guides, Explanation, Reference, API reference, Contributing.

Use descriptive section landing pages and avoid deeply nested hand-written content. The generated API tree uses `navigation.prune` so only the active branch expands. Do not flatten the API into the guide navigation.

## Update the brand

Brand decisions belong in shared assets, not page-specific styles:

- color tokens and typography in `docs/stylesheets/extra.css`;
- the logo and hero artwork in `docs/assets/brand/`;
- diagram colors and line styles in `docs/diagrams/_brand.inc`;
- navigation behavior in `zensical.toml`.

Sora is used for headings, Source Sans 3 for body text, and JetBrains Mono for code. Fonts are self-hosted; their SIL Open Font License files are included beside the font assets. Check both color schemes and narrow viewports after changing the design. Preserve visible keyboard focus and respect reduced-motion preferences.

## Update API documentation

Add XML comments to every new public type and member. Include useful summaries, parameter meanings, return values, units, defaults, and actual exceptions. Use `<inheritdoc />` for implementation members whose interface contract is complete.

Do not edit generated `docs/api/**/*.md` files or `docs/assets/diagrams/*.svg`; the next build replaces them. The API generator deletes generated Markdown under `docs/api`, so hand-written content belongs elsewhere.

After changing a public contract, update any affected guide, reference table, and README example. Keep code examples compilable and use placeholders only for user credentials and application-specific implementations.

## Add a diagram

Create a `.puml` file under `docs/diagrams`, include the shared theme immediately after `@startuml`, and reference its generated SVG:

```plantuml
@startuml
!include _brand.inc

actor Application
Application -> Strava: Typed request
@enduml
```

```markdown
![Description of the flow or relationship](../assets/diagrams/example.svg)
```

Use diagrams for architecture, sequences, state, or dependencies that prose cannot show as clearly. Keep the brand's petroleum, coral, and teal palette and check legibility against the shared light diagram canvas in both site color schemes. Do not duplicate data tables as diagrams.

## Continuous integration and publishing

`.github/workflows/docs.yml` builds the site for documentation and library changes on pull requests and `main`. Pull requests never deploy. A successful `main` build uploads `site/` and deploys it with GitHub's Pages actions.

In the repository's **Settings → Pages**, select **GitHub Actions** as the source. The published site is `https://emmorts.github.io/StravaSDK/`.

Dependency versions are pinned in `.config/dotnet-tools.json`, `docs/requirements.txt`, `mise.toml`, and `docs/build.sh`. Update them deliberately and run the strict build before committing.
