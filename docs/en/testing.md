# Tests

Reading an app's `tests/` and running the Test Studio suites, then the tests of the engine itself. [Back](README.md)

## Files

| File | Role |
|---|---|
| `Testing/AppTests.cs` | `AppTests`, `TestSuite`, `TestCase`, `TestStep` |
| `Testing/TestLoader.cs` | `tests/*.yaml`, `_app.yaml`, `_runtime.yaml` → `AppTests` |
| `Testing/TestData.cs` | `tests/data/*` → rows per table |
| `Testing/ConnectorData.cs` | `tests/connectors/*.yaml` → `SimulatedConnectors` |
| `Testing/TestRunner.cs` | running suites and cases (`SuiteReport`, `CaseReport`) |

## AppTests

`AppTests(Properties, Suites, Context)`: `Properties` = `_app.yaml` (`OnTestCaseStart`, `OnTestCaseComplete`, `OnTestSuiteComplete`); `Suites`: `TestSuite(Id, Name, Description, Cases)`; `TestCase(Id, Name, Description, Steps)`; `TestStep(Description, Formula)`; `Context`: `RunContext` ([runtime](runtime.md#runcontext)).

`TestLoader.Load`: without a `tests/` folder: empty suites. One suite per `*.yaml` (except `_app` and `_runtime`), `Suite` key required; `Id` the name by default. Step: formula alone, or `{ Description, Formula }`. `_runtime.yaml`: keys `User` (`FullName`, `Email`, `Image`, `EntraObjectId`) and `Params`, simple values; unknown key: error. Data: `TestData.Load` and `ConnectorData.Load`.

## Test data

`TestData.Load(appDir, data)`: `tests/data/*.yaml|yml|csv` (`_…` files ignored), one file per table.

- **Table**: `Table` key of the YAML, otherwise file name; name, logical name or entity set, case ignored.
- **Column**: name in the formulas, logical name, display name, or logical name without publisher prefix (`Code` → `pptst_code`) (`FindColumn`).
- **YAML**: `Table` (optional), `Records`; `Id` sets the key (Dataverse GUID, number for a list); `ManyToMany`: the N-N associations, per relationship (`{ relationship: [rows] }`).
- **CSV**: separator `,` or `;` (detected on the header), quotes, UTF-8 with or without BOM; empty cell: column absent; `null`: blank.
- **Conversion** (`Convert`, `Option`, `Fields`) according to `Column.Type`: choice by label or value (Yes/No: also `true` / `false`), multiple choice as a list (CSV: `A;C`), date and time without time zone as is, record column by `Value` alone or `{ field: value }`, table column as a list of records.
- **Lookups**: resolved once all rows are read: GUID, value of the primary name, or `{ column: value }`; the target must be in the data (a single row).
- **N-N associations** (`ManyToMany`): also resolved after reading all rows. The relationship is designated by the name of the relationship column (navigation / schema / intersect, with or without prefix) or by the logical name of the table on the other side (if there is only one relationship to it, otherwise: ambiguity); the associated rows are designated like a lookup. Each resolved association becomes a `SeedAssociation` (intersect table, canonical pair Entity1 / Entity2), returned by the overload `Load(appDir, data, out associations)` and taken by `TestLoader` into `RunContext.Associations` (filling the in-memory tracking at `Reset`).
- **Key**: generated if absent (GUID; list: next number after the largest, in file order).
- All errors are raised together: `Invalid test data:` + one line per error (file, line, column).

## Mocked responses

`ConnectorData.Load(appDir, data)`: `tests/connectors/*.yaml` (`_…` files ignored), one file per connector: `Connector` (name in the app or of the API, default: file name), `Operations`: an operation = a case or a list of cases `{ Args?, Response?, Error? }`. Checked against the app's WADL: operation, parameters of `Args`, `Response` converted (`Json`) to the response type (text, number, boolean, date, record, table; untyped object: guessed values). Errors raised together (`InvalidDataException`): the message puts them all one after another, the per-entry list is in `Data["Errors"]`.

## TestRunner

`new TestRunner(app, tests, verify?)`: `Runtime(app, scripts, context)` where `scripts` = step formulas + properties of `_app.yaml` (they take part in the inference: `Set` in a step). `Locals`: `OnTestCaseComplete` sees `TestCaseResult`, `OnTestSuiteComplete` sees `TestSuiteResult` (fields from the Microsoft docs). `verify`: `Runtime.Verify` ([runtime](runtime.md#reactivity)), differences in `Inconsistencies`.

**`RunCaseAsync`**:

1. `Runtime.Reset()`.
2. Case without steps: `Skipped`.
3. `StartAsync` (failure: `app start: …`), `OnTestCaseStart`, then each step; after each, `AdvanceTimersAsync`. Stop at the first error or the first false `Assert` (`Failure`); `failedStep` = number (1-based).
4. `OnTestCaseComplete` with `TestCaseResult`; its error fails a case that had passed.
5. `CaseReport(Id, Name, Status, Step, Message, Duration, Traces, Notifications, Launches)`.

**`RunAsync`**: suites in order, then `OnTestSuiteComplete` (error: `SuiteReport.Error`).

## Engine tests

`tests/` (xUnit, `Pp.Canvas.Tests`), messages in French whatever the machine's language (`I18nTests`). Test apps: `fixtures/apps/` (`Fixtures.Load`, `Fixtures.Dir`); component libraries: `fixtures/libraries/` (`<appDir>/../../libraries` from a test app). `fixtures/apps/` holds 12 unpacked apps, a lone `.msapp` (`Packaged/Runtime.msapp`), a classic export folder (`Exportee`) and its `.zip` (`Exportee.zip`).

| App | Origin / content |
|---|---|
| `Runtime` | written for the engine: input, collections, navigation, context, galleries, forms, choice lists, components, timers, canvas functions; its `Accueil.OnVisible` runs `SetFocus(txtNom)`, which exercises the batch's `focus` field |
| `Donnees` | Dataverse tables and test data, writes, `Errors`, `Defaults`, `DataSourceInfo`, `Validate` |
| `TestStudio` | multiple suites, `_app.yaml` |
| `Dataverse` | tables and choices, component from a library absent from the fixtures (opaque instance) |
| `N2N` | real N-N relationship Essais pp ↔ Contacts: loading of both sides, test data with `ManyToMany`, in-memory suite (linked read, `Relate` / `Unrelate`, row not found, association already present or absent) |
| `Connecteurs` | Office 365 Users, mocked responses |
| `ConnecteurPerso` | custom connector, mocked responses |
| `SharePoint` | SharePoint list, test data |
| `Tabulaire` | SQL Server, Excel, SharePoint list (multiple choices and persons, lookup) |
| `Themes` | modern themes: the entries of `References/ModernThemes.json` observed on seven app exports (lock, extreme torsion and vibrancy, adjusted shade, `RedTheme`), a screen whose controls render the catalog defaults citing `App.Theme` ([computation](fluent-theme-calcul.md#observation-apps)) |
| `Reactive` | Responsive layout (`DocumentLayoutScaleToFit` false): `App.Width/Height` follow the size reported by the host |
| `Carre` | square Fixed layout (800 × 800): `Screen.Orientation` and `Screen.Size` at the tie of two breakpoints |
| `Packaged`, `Exportee`, `Exportee.zip` | the three packaged app shapes: lone `.msapp` (archive of `Runtime`), export folder and its `.zip` — none carries `tests/` or `libraries/` |

| Test file | Covers |
|---|---|
| `TestStudioTests` | expected status of each case of the apps; cached values checked throughout (`CacheMatchesFullEvaluation`) |
| `RecalcTests` | values sent to the listening UI, cost of an action in evaluations, target chosen by `SetFocus` (reachable classic control, last call wins, gallery and `-1` and other screen: no batch), effects on the browser (`Launch` URL, order, batch of the action), `SaveData` data kept by the browser and reread at the collection's type |
| `LoaderTests` | elements, tables, choices, loading errors |
| `MsappTests` | the packaged shapes: `.msapp` read as is, export folder, `.zip`, refusals (archive without `Src`, invalid YAML, `.zip` depending on its content) |
| `TypingTests`, `BareTableTests`, `EnumBlankTests` | formulas refused at typing, inference of bare `Table`/`Record` properties, enum text literals |
| `TestDataTests` | test data, errors |
| `ManyToManyTests` | N-N outside execution: columns set on both sides, typing (table on the other side), test data associations, shared in-memory tracking |
| `DelegationTests` | 600 rows in memory: delegated filter, search, sort, count, aggregates, the rest capped |
| `NotificationTests`, `FaultTests` | notification of a failed write; engine faults kept in `Faults` without stopping the app |
| `ThemeTests` | ramp of each theme against the player observations, `PrimaryForeground`, settings read from the archive, themes as globals, published values and publication when the active theme changes |
| `GalleryTests`, `DataTableTests`, `DataGridTests`, `RowTemplateTests`, `FormTests`, `ContainerTests`, `AutoHeightTests`, `ItemDisplayTextTests`, `RichTextEditorTests`, `StartOfWeekTests` | classic and modern controls, layout, galleries, grids, forms, containers |
| `ImageTests`, `AttachmentsModernTests`, `ChartTests`, `PlaybackTests`, `PdfViewerTests`, `PdfFunctionTests`, `View3DTests`, `MobileTests` | media and images, attachments, charts, audio/video players, PDF, 3D, mobile controls |
| `I18nTests` | message language: French reference, English from the catalog, fallback to French, engine and Power Fx messages in the session language |

## Extending

- New file or key in `tests/`: `TestLoader` (suites, `_runtime`), `TestData` (data), `ConnectorData` (responses).
- New report field: `CaseReport`; its serialization (console, JUnit, a tool input format) is the host’s.
- New tested behavior: a Test Studio case in an app of `fixtures/apps` + its expected status in `TestStudioTests`; new app = new folder + row above; new library component = `fixtures/libraries/<Lib>/Src/Components/`.
