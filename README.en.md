# Pp.Canvas

Shared canvas core of the pp ecosystem — app model, typing, execution, loading,
Test Studio tests — extracted from `pp-runtimes/canvas/engine/src` and consumed by
**pp-runtimes** (dynamic drive: recalc, real connectors, dev server, CLI,
single-file) and **pp-toolkit** (static drive: on-demand evaluation, headless).

One `Pp.Canvas` assembly (net10.0), with no host capability: no network, no
port, no disk — hosts provide all of it through the ports (`RunContext`,
`ITableStore`, `IConnectorService`, `IChoiceValues`). Dependencies: the
[Pp.PowerFx](https://forgejo.gdelaunay.fr/gdelaunay/pp-power-fx) fork (internals
opened by `InternalsVisibleTo`) and YamlDotNet.

| Folder | For |
|---|---|
| `src/` | the library: `Model`, `Typing`, `Loading`, `Data` (ports), `Execution`, `Testing` |
| `tests/` | the engine suite (462 tests) and its app fixtures |
| `docs/{fr,en}/` | the semantics documentation, one page per module |
| `reference/` | control catalog, theme anchoring, icons (embedded) |
| `scripts/` | translation test (`node scripts/i18n-test.mjs`) |

The French documentation is the reference; `docs/en/` is its translation.
Reproduced behavior and parity limits remain documented on the pp-runtimes side.
Agent instructions: [AGENTS.md](AGENTS.md). Third-party notices:
[THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md).
