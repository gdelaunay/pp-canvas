# Library documentation

Shared canvas semantics: each page describes a module of `Pp.Canvas`. Reproduced behavior, parity limits and player observations remain documented on the pp-runtimes side (`docs/en/support.md` of the pp-runtimes repo); this documentation links there instead of re-describing.

| Page | For |
|---|---|
| [runtime](runtime.md) | app execution: state, recalc, publication |
| [typing](typing.md) | formula typing: control-inferred types, scope |
| [loading](loading.md) | reading an app: .msapp, sources, WADL, catalog |
| [model](model.md) | the app model and its connectors |
| [tables](tables.md) | data sources and in-memory tables |
| [stores](stores.md) | the ITableStore port and the values it exchanges |
| [delegation](delegation.md) | queries delegated to a source |
| [controls](controls.md) | controls: properties, each one's own semantics |
| [connectors](connectors.md) | action connectors and the IConnectorService port |
| [hosting](hosting.md) | the host contract: RunContext, ICanvasHost, capabilities |
| [testing](testing.md) | result types and Test Studio run |
| [reference](reference.md) | embedded reference resources (catalog, themes) |

## Rules

These rules apply to all the project documentation (`README`, `docs/`). The French pages (`docs/fr/`) are the reference; `docs/en/` is their translation, updated with them.

**One fact, one home.** Each fact is written once, in the page responsible for it; elsewhere, a link.

| Fact | Home |
|---|---|
| inner workings of a library module | the module's page above |
| reproduced behavior, parity limit, player observation | pp-runtimes, `canvas/docs/en/support.md` |
| what goes over the wire between the runtime and a UI | pp-runtimes, `canvas/docs/en/protocol.md` |
| coupling to a package, a format, a service, a tool | pp-runtimes, `canvas/docs/en/dependencies.md` |

**Current state, not history.** A page describes the state of the code, with no development notes, intentions or past milestones.

**What the code does, not the code.** A page describes what the code does, in its own terms; it does not paraphrase files, quote lines or propose refactors.

**Module page format**: the role at the top, followed by `[Back]` to the indexing page; **Files** (unless the module fits in a single file, already named at the top); one section per subject; **Extend** at the end of the page.
