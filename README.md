<div align="center">

<img src="pp-canvas.svg" alt="Pp.Canvas" width="96" height="96" />

# Pp.Canvas

**Moteur sémantique des canvas apps — chargement, typage, évaluation réactive, Test Studio.**

[![CI](https://forgejo.gdelaunay.fr/gdelaunay/pp-canvas/actions/workflows/ci.yml/badge.svg)](https://forgejo.gdelaunay.fr/gdelaunay/pp-canvas/actions)
[![Release workflow](https://forgejo.gdelaunay.fr/gdelaunay/pp-canvas/actions/workflows/release.yml/badge.svg)](https://forgejo.gdelaunay.fr/gdelaunay/pp-canvas/releases)
[![Paquet](https://img.shields.io/badge/dynamic/json?url=https%3A%2F%2Fforgejo.gdelaunay.fr%2Fapi%2Fv1%2Fpackages%2Fgdelaunay%3Ftype%3Dnuget%26q%3DPp.Canvas&query=%24%5B0%5D.version&label=Pp.Canvas&logo=nuget&color=C93C71)](https://forgejo.gdelaunay.fr/gdelaunay/-/packages/nuget/pp.canvas)
[![Power Fx](https://img.shields.io/badge/Power%20Fx-1.8.1-7E2159)](https://forgejo.gdelaunay.fr/gdelaunay/pp-power-fx)
[![License: MIT](https://img.shields.io/badge/license-MIT-green)](LICENSE)

[**English**](README.en.md) · [**Documentation**](docs/fr/README.md) · [**Support et limites**](docs/fr/support.md) · [**Modules**](#modules) · [**Build et tests**](#build-et-tests) · [**Publication**](#publication) · [**Notices tierces**](THIRD-PARTY-NOTICES.md)

</div>

---

`Pp.Canvas` (.NET 10) charge une canvas app exportée (`.msapp`, dossier dépaqueté `Src/*.pa.yaml` + `.msapr`, export `.zip`), infère ses types comme Studio sur [`Pp.PowerFx`](https://forgejo.gdelaunay.fr/gdelaunay/pp-power-fx), évalue l'état réactif des contrôles et des tables, et exécute les suites Test Studio.

Bibliothèque sans capacité d'hôte (ni réseau, ni serveur, ni format de sortie) : les consommateurs branchent leurs sources de données et connecteurs via les ports (`RunContext`, `ITableStore`, `IConnectorService`, `IChoiceValues`).

## Modules

| Dossier | Rôle | Doc |
|---|---|---|
| `src/Model` | modèle d'app et connecteurs | [model](docs/fr/model.md) |
| `src/Loading` | lecture d'une app : `.msapp`, `Src/*.pa.yaml`, `.msapr`, WADL, catalogue | [loading](docs/fr/loading.md) |
| `src/Typing` | inférence des types, portée des formules, règles de Studio, thème Fluent | [typing](docs/fr/typing.md) |
| `src/Data` | ports de données (`ITableStore`, `IConnectorService`, `IChoiceValues`) et `MemoryStore` | [stores](docs/fr/stores.md), [connectors](docs/fr/connectors.md) |
| `src/Execution` | `Runtime` : état, réactivité, publication, contrôles, tables, délégation | [runtime](docs/fr/runtime.md), [controls](docs/fr/controls.md), [tables](docs/fr/tables.md), [delegation](docs/fr/delegation.md) |
| `src/Testing` | Test Studio : lecture de `tests/`, données simulées, `TestRunner` | [testing](docs/fr/testing.md), [tests](docs/fr/tests.md) |
| `reference/` | catalogue des contrôles et table d'ancrage du thème Fluent (embarqués) | [reference](docs/fr/reference.md), [thème Fluent](docs/fr/fluent-theme-calcul.md) |
| `tests/` | suite de tests du moteur et fixtures d'apps | [support](docs/fr/support.md) |

## Build et tests

Prérequis : SDK .NET 10 (`global.json`), Node.js 24 pour le test de traduction.

```bash
dotnet test tests
node scripts/i18n-test.mjs
```

## Publication

Sur tag `v*` ([release.yml](.github/workflows/release.yml)) : vérification que le tag correspond à `<Version>` dans les csproj et passage des tests, puis `dotnet pack`, publication de **deux paquets** sur le [feed NuGet Forgejo](https://forgejo.gdelaunay.fr/gdelaunay/-/packages) et création de la release avec les `.nupkg` en assets :

- **`Pp.Canvas`** — la lib. Elle livre aussi le catalogue en fichiers libres (`contentFiles/any/any/reference/controls.json`, `reference/app-screen.json`, plus `reference/studio/insert-pane.json`), copiés dans le dossier de sortie : c'est la voie des consommateurs hors .NET, l'embarquement restant celle du runtime.
- **`Pp.Canvas.Fixtures`** — les fixtures des tests (`fixtures/apps`, `fixtures/libraries`) en paquet de contenu pur : les consommateurs (pp-runtimes) exécutent leurs tests hôtes contre la source unique, via un simple `PackageReference` — les fichiers arrivent copiés dans le dossier de sortie (`AppContext.BaseDirectory/fixtures/apps/…`).

---

<sub>Projet indépendant, non affilié à Microsoft ni approuvé par Microsoft. Les formats et comportements de Power Apps qu'il prend en charge ont été relevés par observation, pour l'interopérabilité. Microsoft, Power Platform, Power Apps, Power Fx et Dataverse sont des marques du groupe Microsoft.</sub>
