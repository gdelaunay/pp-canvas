<div align="center">

<img src="pp-canvas.svg" alt="Pp.Canvas" width="96" height="96" />

# Pp.Canvas

**Shared canvas core of the pp ecosystem — app model, typing, execution, loading, tests.**

[![CI](https://forgejo.gdelaunay.fr/gdelaunay/pp-canvas/actions/workflows/ci.yml/badge.svg)](https://forgejo.gdelaunay.fr/gdelaunay/pp-canvas/actions)
[![Release workflow](https://forgejo.gdelaunay.fr/gdelaunay/pp-canvas/actions/workflows/release.yml/badge.svg)](https://forgejo.gdelaunay.fr/gdelaunay/pp-canvas/releases)
[![Release](https://img.shields.io/badge/dynamic/json?url=https%3A%2F%2Fforgejo.gdelaunay.fr%2Fapi%2Fv1%2Frepos%2Fgdelaunay%2Fpp-canvas%2Freleases%2Flatest&query=%24.tag_name&label=release&color=C93C71)](https://forgejo.gdelaunay.fr/gdelaunay/pp-canvas/releases)
[![Package](https://img.shields.io/badge/dynamic/json?url=https%3A%2F%2Fforgejo.gdelaunay.fr%2Fapi%2Fv1%2Fpackages%2Fgdelaunay%3Ftype%3Dnuget%26q%3DPp.Canvas&query=%24%5B0%5D.version&label=Pp.Canvas&logo=nuget&color=C93C71)](https://forgejo.gdelaunay.fr/gdelaunay/-/packages/nuget/pp.canvas)
[![Base](https://img.shields.io/badge/base-Pp.PowerFx%201.8.1--pp.2-7E2159)](https://forgejo.gdelaunay.fr/gdelaunay/pp-power-fx)

[**Documentation**](docs/en/README.md) · [**Host / library boundary**](#host--library-boundary) · [**Consumers**](#consumers) · [**Build and tests**](#build-and-tests) · [**Publishing**](#publishing)

</div>

---

Canvas semantics, written **once**: a `Pp.Canvas` assembly (net10.0) extracted
from pp-runtimes' engine, with no host capability — no network, no port, no
disk. Hosts wire their capabilities through the ports (`RunContext`,
`ITableStore`, `IConnectorService`, `IChoiceValues`) and consume raw values;
packaging (JSON, JUnit, tool formats) stays with them.

| | |
|---|---|
| **Assembly** | `Pp.Canvas`, `PpCanvas.*` namespaces, net10.0 |
| **Base** | the [`Pp.PowerFx`](https://forgejo.gdelaunay.fr/gdelaunay/pp-power-fx) fork (`1.8.1-pp.2`), internals opened by `InternalsVisibleTo` |
| **Dependencies** | Pp.PowerFx + YamlDotNet, nothing else |
| **Tests** | 462 tests, green on Windows and Linux ([CI](https://forgejo.gdelaunay.fr/gdelaunay/pp-canvas/actions)) |
| **Documentation** | bilingual: `docs/fr/` (reference), `docs/en/` (translation) |
| **Agent instructions** | [AGENTS.md](AGENTS.md) · third-party notices: [THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md) |

## Host / library boundary

The criterion is **capability**, not folder. Three rings:

1. **Pure semantics** — model, typing, execution, loading, tests: no network,
   port, clock or disk. → the library.
2. **Ports** — `RunContext`, `ITableStore`, `IConnectorService`,
   `IChoiceValues`, `MemoryStore`: interfaces and neutral implementations. → the
   library.
3. **Adapters** — real connectors, dev server, CLI, packaging. → the hosts.

The constraint doing the sorting: **the library compiles without**
`FrameworkReference Microsoft.AspNetCore.App`, without `Azure.Identity` and
without disk access beyond the ports. Otherwise the toolkit's npm CLI ships
Kestrel and Azure, and the runtimes' single-file trimming breaks.

## Consumers

| Host | Drive | What it keeps |
|---|---|---|
| **pp-runtimes** | dynamic — recalc, propagation, real connectors, rendering | the `pp-canvas test/dev` exe, the dev server, the trimmed single-file, Studio observations |
| **pp-toolkit** | static — on-demand evaluation, on a snapshot | `AppChecker`/`FormulaColumnChecker`, its JSON host, its CLI i18n, its npm distribution |

One model, two drives: what changes per consumer is host depth and computation
steering, not the code's scope. Recalc is steerable (`Runtime.OnUpdate`,
timers), not inseparable from execution.

## Modules

| Folder | Role | Doc |
|---|---|---|
| `src/Model` | the app model and its connectors | [model](docs/en/model.md) |
| `src/Typing` | control-inferred types, formula scope, Studio rules | [typing](docs/en/typing.md) |
| `src/Loading` | reading an app: `.msapp`, sources, WADL, catalog | [loading](docs/en/loading.md) |
| `src/Data` | the ports: `ITableStore`, `IConnectorService`, `IChoiceValues`, `MemoryStore` | [stores](docs/en/stores.md) |
| `src/Execution` | `Runtime`: state, recalc, publication, controls, tables | [runtime](docs/en/runtime.md) |
| `src/Testing` | Test Studio: loading, run, result types | [testing](docs/en/testing.md) |
| `tests/` | the engine suite (462 tests) and its app fixtures | [support](docs/en/support.md) |
| `reference/` | control catalog, themes, icons — embedded | [reference](docs/en/reference.md) |

## Build and tests

Prerequisites: .NET 10 SDK (`global.json`), Node 24 for the translation test.

```bash
dotnet test tests                        # the suite (finish line: 462 green)
node scripts/i18n-test.mjs               # every translatable text has its en.json entry
```

## Publishing

On `v*` tag ([release.yml](.github/workflows/release.yml)): gate
(tag == csproj version + test suite), pack `Pp.Canvas`, push to the
[Forgejo NuGet feed](https://forgejo.gdelaunay.fr/gdelaunay/-/packages), tag
release with the `.nupkg` as asset. Bump the csproj `<Version>` before tagging.
