# Library documentation

Shared canvas semantics: each page describes a module of `Pp.Canvas`. Rendering and a UI protocol remain host concerns: this documentation does not describe them.

| Page | For |
|---|---|
| [support](support.md) | what the engine supports, behavior by behavior, with its limits |
| [runtime](runtime.md) | app execution: state, recalc, publication |
| [typing](typing.md) | formula typing: control-inferred types, scope |
| [loading](loading.md) | reading an app: .msapp, sources, WADL, catalog |
| [model](model.md) | the app model and its connectors |
| [tables](tables.md) | data sources and in-memory tables |
| [stores](stores.md) | the ITableStore port and the values it exchanges |
| [delegation](delegation.md) | queries delegated to a source |
| [controls](controls.md) | controls: properties, each one's own semantics |
| [connectors](connectors.md) | action connectors and the IConnectorService port |
| [testing](testing.md) | result types and Test Studio run |
| [tests](tests.md) | writing an app's tests: suites, data, simulated connectors |
| [reference](reference.md) | embedded reference resources (catalog, themes) |
| [Fluent theme calculation](fluent-theme-calcul.md) | the Fluent UI v9 Theme Designer calculation the library carries (`BrandPalette`) |

## Flow

```
Src/*.pa.yaml + libraries/<Lib> + *.msapr ──Loading──▶ CanvasApp (Model)
tests/                  ──Testing──▶ AppTests: suites, RunContext (data, connectors, user)
CanvasApp + scripts     ──Typing (AppTypes)──▶ Config, Globals, Contexts, Tables
Runtime(app, scripts, RunContext)  : evaluates each formula, values cached with their dependencies (Execution)
                                     ◀── Data: ITableStore, IConnectorService, IChoiceValues
TestRunner ──▶ SuiteReport ──▶ serialized by the host (console, JUnit, a tool's input format)
The host builds RunContext and consumes Publication (raw values; JSON packaging is its own)
```

## Conventions

- Model in immutable `record`s; logical names everywhere, display names resolved at typing.
- Formulas in en-US syntax (`pa.yaml` sources), whatever the locale.
- App locale (`Runtime.Culture`): the one of the evaluation (`Language()`, `Text`, `Value`, `Calendar.*`) and of values converted to text; without a host, fr-FR, the locale of the observations.
- Messages in French or English (`I18n.cs`): `T($"…")`, whose key is the French text written in the code, English coming from `en.json` (embedded); Power Fx messages in the same language (`ErrorCulture`). Language: `CultureInfo.CurrentUICulture`, French or else English; `PP_LANG` (`fr`, `en`) applied by the library from the first message, else by the system. What stays French whatever the language: the texts observed in Power Apps that the app reads ("Le champ « X » est obligatoire.", notified network errors). `node scripts/i18n-test.mjs` checks that every text is translated (`--write` adds the missing ones to `en.json`).
- Runtime-only functions: `__` prefix (`__Set`, `__Track`, `__Query`, `__Aggregate`).
- Source error (refused write, connector call): `RejectedException`, rendered as a Power Fx error by the runtime, like a network failure. Any other exception is an engine fault: rendered too as an error so the app keeps running, but kept in `Runtime.Faults` (typing included, `AppTypes.Faults`).
- Loading: all test data errors raised together, with file and line (`InvalidDataException`); for simulated connector responses, the per-entry list is in `Data["Errors"]`.

## Where to change for…

| Need | Place |
|---|---|
| Canvas function | `Typing/CanvasLibrary.Functions` (signature), `Runtime.InvokeAsync` / `InvokeMoreAsync` (effect) |
| Control property | `reference/controls.json` (type, default), `Runtime.ComputePropertyAsync` (computed value) |
| State read by a property (cache, dependencies, listening UI) | `Runtime.Recalc`: atom read (`Track`) and written (`Invalidate`) |
| Input or list control behavior | `Inputs` and `Selections` tables of `Runtime.Controls` |
| Formula accepted by Studio, refused by the engine | `FormulaRewriter` (execution), `StudioEngine` (typing) |
| Column type | `Model.Column`, `Msapr.ColumnType` / `Cdp.Column`, `Types.Record`, `Runtime.Data` (`Value`, `Raw`), `TestData.Convert`, stores |
| Delegated function | `Runtime.Delegation`: `Rewriter.Visit`, `Builder` |
| New row source | `ITableStore` + a host-side adapter, wired through `RunContext.Store` |
| Choice column values | the `IChoiceValues` port, implemented by the host's real store |
| `tests/` format | `TestLoader`, `TestData`, `ConnectorData` |

## Rules

These rules apply to all the project documentation (`README`, `docs/`). The French pages (`docs/fr/`) are the reference; `docs/en/` is their translation, updated with them.

**One fact, one home.** Each fact is written once, in the page responsible for it; elsewhere, a link.

| Fact | Home |
|---|---|
| inner workings of a library module | the module's page above |
| reproduced behavior, limit | [support](support.md) |
| coupling to a package, a format, a service | the concerned module's page |

**Current state, not history.** A page describes the state of the code, with no development notes, intentions or past milestones.

**What the code does, not the code.** A page describes what the code does, in its own terms; it does not paraphrase files, quote lines or propose refactors.

**Module page format**: the role at the top, followed by `[Back]` to the indexing page; **Files** (unless the module fits in a single file, already named at the top); one section per subject; **Extend** at the end of the page.
