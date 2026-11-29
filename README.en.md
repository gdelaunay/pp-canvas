<div align="center">

<img src="pp-canvas.svg" alt="Pp.Canvas" width="96" height="96" />

# Pp.Canvas

**Semantic engine for canvas apps — loading, typing, reactive evaluation, Test Studio.**

[![CI](https://forgejo.gdelaunay.fr/gdelaunay/pp-canvas/actions/workflows/ci.yml/badge.svg)](https://forgejo.gdelaunay.fr/gdelaunay/pp-canvas/actions)
[![Release workflow](https://forgejo.gdelaunay.fr/gdelaunay/pp-canvas/actions/workflows/release.yml/badge.svg)](https://forgejo.gdelaunay.fr/gdelaunay/pp-canvas/releases)
[![Package](https://img.shields.io/badge/dynamic/json?url=https%3A%2F%2Fforgejo.gdelaunay.fr%2Fapi%2Fv1%2Fpackages%2Fgdelaunay%3Ftype%3Dnuget%26q%3DPp.Canvas&query=%24%5B0%5D.version&label=Pp.Canvas&logo=nuget&color=C93C71)](https://forgejo.gdelaunay.fr/gdelaunay/-/packages/nuget/pp.canvas)
[![Power Fx](https://img.shields.io/badge/Power%20Fx-1.8.1-7E2159)](https://forgejo.gdelaunay.fr/gdelaunay/pp-power-fx)
[![License: MIT](https://img.shields.io/badge/license-MIT-green)](LICENSE)

[**Français**](README.md) · [**Documentation**](docs/en/README.md) · [**Support and limits**](docs/en/support.md) · [**Modules**](#modules) · [**Build and tests**](#build-and-tests) · [**Publishing**](#publishing) · [**Third-party notices**](THIRD-PARTY-NOTICES.md)

</div>

---

`Pp.Canvas` (.NET 10) loads an exported canvas app (`.msapp`, unpacked `Src/*.pa.yaml` + `.msapr` folder, export `.zip`), infers its types the way Studio does on [`Pp.PowerFx`](https://forgejo.gdelaunay.fr/gdelaunay/pp-power-fx), evaluates the reactive state of controls and tables, and runs Test Studio suites.

Host-agnostic library (no network, no server, no output format): consumers wire their data sources and connectors through the ports (`RunContext`, `ITableStore`, `IConnectorService`, `IChoiceValues`).

## Modules

| Folder | Role | Doc |
|---|---|---|
| `src/Model` | app model and connectors | [model](docs/en/model.md) |
| `src/Loading` | reading an app: `.msapp`, `Src/*.pa.yaml`, `.msapr`, WADL, catalog | [loading](docs/en/loading.md) |
| `src/Typing` | type inference, formula scope, Studio rules, Fluent theme | [typing](docs/en/typing.md) |
| `src/Data` | data ports (`ITableStore`, `IConnectorService`, `IChoiceValues`) and `MemoryStore` | [stores](docs/en/stores.md), [connectors](docs/en/connectors.md) |
| `src/Execution` | `Runtime`: state, reactivity, publication, controls, tables, delegation | [runtime](docs/en/runtime.md), [controls](docs/en/controls.md), [tables](docs/en/tables.md), [delegation](docs/en/delegation.md) |
| `src/Testing` | Test Studio: reading `tests/`, simulated data, `TestRunner` | [testing](docs/en/testing.md), [tests](docs/en/tests.md) |
| `reference/` | control catalog and Fluent theme anchor table (embedded) | [reference](docs/en/reference.md), [Fluent theme](docs/en/fluent-theme-calcul.md) |
| `tests/` | engine test suite and app fixtures | [support](docs/en/support.md) |

## Build and tests

Prerequisites: .NET 10 SDK (`global.json`), Node.js 24 for the translation test.

```bash
dotnet test tests
node scripts/i18n-test.mjs
```

## Publishing

On `v*` tag ([release.yml](.github/workflows/release.yml)): checks that the tag matches `<Version>` in the csproj files and runs the test suite, then packs, pushes **two packages** to the [Forgejo NuGet feed](https://forgejo.gdelaunay.fr/gdelaunay/-/packages) and creates the release with the `.nupkg` assets:

- **`Pp.Canvas`** — the library. It also ships the catalog as free files (`contentFiles/any/any/reference/controls.json`, `reference/app-screen.json`, plus `reference/studio/insert-pane.json`), copied into the output directory: that is the path for non-.NET consumers, embedding remaining the runtime's.
- **`Pp.Canvas.Fixtures`** — the test fixtures (`fixtures/apps`, `fixtures/libraries`) as a pure content package: consumers (pp-runtimes) run their host tests against the single source, via a plain `PackageReference` — the files are copied into the output directory (`AppContext.BaseDirectory/fixtures/apps/…`).

---

<sub>Independent project, neither affiliated with nor endorsed by Microsoft. The Power Apps formats and behaviors it supports were observed for interoperability. Microsoft, Power Platform, Power Apps, Power Fx and Dataverse are trademarks of the Microsoft group.</sub>
