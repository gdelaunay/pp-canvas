<div align="center">

<img src="pp-canvas.svg" alt="Pp.Canvas" width="96" height="96" />

# Pp.Canvas

**Cœur canvas partagé de l'écosystème pp — modèle d'app, typage, exécution, chargement, tests.**

[![CI](https://forgejo.gdelaunay.fr/gdelaunay/pp-canvas/actions/workflows/ci.yml/badge.svg)](https://forgejo.gdelaunay.fr/gdelaunay/pp-canvas/actions)
[![Release workflow](https://forgejo.gdelaunay.fr/gdelaunay/pp-canvas/actions/workflows/release.yml/badge.svg)](https://forgejo.gdelaunay.fr/gdelaunay/pp-canvas/releases)
[![Release](https://img.shields.io/badge/dynamic/json?url=https%3A%2F%2Fforgejo.gdelaunay.fr%2Fapi%2Fv1%2Frepos%2Fgdelaunay%2Fpp-canvas%2Freleases%2Flatest&query=%24.tag_name&label=release&color=C93C71)](https://forgejo.gdelaunay.fr/gdelaunay/pp-canvas/releases)
[![Paquet](https://img.shields.io/badge/dynamic/json?url=https%3A%2F%2Fforgejo.gdelaunay.fr%2Fapi%2Fv1%2Fpackages%2Fgdelaunay%3Ftype%3Dnuget%26q%3DPp.Canvas&query=%24%5B0%5D.version&label=Pp.Canvas&logo=nuget&color=C93C71)](https://forgejo.gdelaunay.fr/gdelaunay/-/packages/nuget/pp.canvas)
[![Socle](https://img.shields.io/badge/socle-Pp.PowerFx%201.8.1--pp.2-7E2159)](https://forgejo.gdelaunay.fr/gdelaunay/pp-power-fx)

[**Documentation**](docs/fr/README.md) · [**Frontière hôte / lib**](#frontière-hôte--lib) · [**Consommateurs**](#consommateurs) · [**Build et tests**](#build-et-tests) · [**Publication**](#publication)

</div>

---

La sémantique canvas, écrite **une seule fois** : un assemblage `Pp.Canvas`
(net10.0) extrait du moteur de pp-runtimes, sans aucune capacité d'hôte — pas de
réseau, pas de port, pas de disque. Les hôtes branchent leurs capacités au
travers des ports (`RunContext`, `ITableStore`, `IConnectorService`,
`IChoiceValues`) et consomment des valeurs brutes ; l'empaquetage (JSON, JUnit,
formats d'outils) reste chez eux.

| | |
|---|---|
| **Assembly** | `Pp.Canvas`, namespaces `PpCanvas.*`, net10.0 |
| **Socle** | le fork [`Pp.PowerFx`](https://forgejo.gdelaunay.fr/gdelaunay/pp-power-fx) (`1.8.1-pp.2`), internes ouverts par `InternalsVisibleTo` |
| **Dépendances** | Pp.PowerFx + YamlDotNet, rien d'autre |
| **Tests** | 462 tests, verts sur Windows et Linux ([CI](https://forgejo.gdelaunay.fr/gdelaunay/pp-canvas/actions)) |
| **Documentation** | bilingue : `docs/fr/` (référence), `docs/en/` (traduction) |
| **Consignes pour les agents** | [AGENTS.md](AGENTS.md) · licences tierces : [THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md) |

## Frontière hôte / lib

Le critère est la **capacité**, pas le dossier. Trois anneaux :

1. **Sémantique pure** — modèle, typage, exécution, chargement, tests : aucun
   réseau, port, horloge ou disque. → la lib.
2. **Ports** — `RunContext`, `ITableStore`, `IConnectorService`, `IChoiceValues`,
   `MemoryStore` : interfaces et implémentations neutres. → la lib.
3. **Adaptateurs** — connecteurs réels, serveur de dev, CLI, empaquetage. → les
   hôtes.

La contrainte qui fait le tri : **la lib compile sans**
`FrameworkReference Microsoft.AspNetCore.App`, sans `Azure.Identity` et sans
accès disque hors des ports. Sinon le CLI npm du toolkit embarque Kestrel et
Azure, et le trimming du single-file du runtimes saute.

## Consommateurs

| Hôte | Pilotage | Ce qu'il garde |
|---|---|---|
| **pp-runtimes** | dynamique — recalcul, propagation, connecteurs réels, rendu | l'exe `pp-canvas test/dev`, le serveur de dev, le single-file trimmé, les relevés Studio |
| **pp-toolkit** | statique — évaluation à la demande, sur un instantané | `AppChecker`/`FormulaColumnChecker`, son hôte JSON, son i18n CLI, sa distribution npm |

Un modèle, deux pilotages : ce qui change selon le consommateur, c'est la
profondeur d'hôte et la conduite du calcul, pas le périmètre du code. Le recalcul
est pilotable (`Runtime.OnUpdate`, timers), pas indissociable de l'exécution.

## Modules

| Dossier | Rôle | Doc |
|---|---|---|
| `src/Model` | le modèle d'app et ses connecteurs | [model](docs/fr/model.md) |
| `src/Typing` | types inférés des contrôles, portée des formules, règles de Studio | [typing](docs/fr/typing.md) |
| `src/Loading` | lecture d'une app : `.msapp`, sources, WADL, catalogue | [loading](docs/fr/loading.md) |
| `src/Data` | les ports : `ITableStore`, `IConnectorService`, `IChoiceValues`, `MemoryStore` | [stores](docs/fr/stores.md) |
| `src/Execution` | `Runtime` : état, recalcul, publication, contrôles, tables | [runtime](docs/fr/runtime.md) |
| `src/Testing` | Test Studio : chargement, exécution, types de résultat | [testing](docs/fr/testing.md) |
| `tests/` | la suite de l'engine (462 tests) et ses fixtures d'apps | [support](docs/fr/support.md) |
| `reference/` | catalogue des contrôles, thèmes, icônes — embarqués | [reference](docs/fr/reference.md) |

## Build et tests

Prérequis : SDK .NET 10 (`global.json`), Node 24 pour le test de traduction.

```bash
dotnet test tests                        # la suite (critère de fin : 462 verts)
node scripts/i18n-test.mjs               # chaque texte à traduire a son en.json
```

## Publication

Sur étiquette `v*` ([release.yml](.github/workflows/release.yml)) : gate
(étiquette == version du csproj + suite de tests), pack de `Pp.Canvas`, push vers
le [feed NuGet Forgejo](https://forgejo.gdelaunay.fr/gdelaunay/-/packages),
release du tag avec le `.nupkg` en asset. Bumper `<Version>` du csproj avant de
tagger.
