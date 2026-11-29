# Pp.Canvas

Cœur canvas partagé de l'écosystème pp — modèle d'app, typage, exécution, chargement,
tests Test Studio — extrait de `pp-runtimes/canvas/engine/src` et consommé par
**pp-runtimes** (pilotage dynamique : recalcul, connecteurs réels, serveur de dev,
CLI, single-file) et **pp-toolkit** (pilotage statique : évaluation à la demande,
headless).

Un seul assembly `Pp.Canvas` (net10.0), sans capacité d'hôte : pas de réseau, pas de
port, pas de disque — les hôtes fournissent tout cela au travers des ports
(`RunContext`, `ITableStore`, `IConnectorService`, `IChoiceValues`). Dépendances :
le fork [Pp.PowerFx](https://forgejo.gdelaunay.fr/gdelaunay/pp-power-fx) (internes
ouverts par `InternalsVisibleTo`) et YamlDotNet.

| Dossier | Pour |
|---|---|
| `src/` | la lib : `Model`, `Typing`, `Loading`, `Data` (ports), `Execution`, `Testing` |
| `tests/` | la suite de l'engine (462 tests) et ses fixtures d'apps |
| `docs/{fr,en}/` | la doc de sémantique, une page par module |
| `reference/` | catalogue des contrôles, apparence du thème, icônes (embarqués) |
| `scripts/` | test de traduction (`node scripts/i18n-test.mjs`) |

La doc française fait référence ; `docs/en/` en est la traduction. Le comportement
reproduit et les limites de parité restent documentés côté pp-runtimes. Consignes
pour les agents : [AGENTS.md](AGENTS.md). Licences tierces :
[THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md).
