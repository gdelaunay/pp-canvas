# Documentation de la lib

Sémantique canvas partagée : chaque page décrit un module de `Pp.Canvas`. Le rendu et le protocole d'une UI restent des préoccupations d'hôte : cette doc ne les décrit pas.

| Page | Pour |
|---|---|
| [support](support.md) | ce que le moteur prend en charge, comportement par comportement, avec ses limites |
| [runtime](runtime.md) | exécution d'une app : état, recalcul, publication |
| [typing](typing.md) | typage des formules : types inférés des contrôles, portée |
| [loading](loading.md) | lecture d'une app : .msapp, sources, WADL, catalogue |
| [model](model.md) | le modèle d'app et ses connecteurs |
| [tables](tables.md) | sources de données et tables en mémoire |
| [stores](stores.md) | le port ITableStore et les valeurs qu'il échange |
| [delegation](delegation.md) | requêtes déléguées à une source |
| [controls](controls.md) | contrôles : propriétés, sémantique propre à chacun |
| [connectors](connectors.md) | connecteurs d'action et le port IConnectorService |
| [testing](testing.md) | types de résultat et exécution des tests Test Studio |
| [tests](tests.md) | écrire les tests d'une app : suites, données, connecteurs simulés |
| [reference](reference.md) | ressources de référence embarquées (catalogue, thèmes) |
| [calcul du thème Fluent](fluent-theme-calcul.md) | le calcul du Theme Designer de Fluent UI v9 que la lib porte (`BrandPalette`) |

## Flux

```
Src/*.pa.yaml + libraries/<Lib> + *.msapr ──Loading──▶ CanvasApp (Model)
tests/                  ──Testing──▶ AppTests : suites, RunContext (données, connecteurs, utilisateur)
CanvasApp + scripts     ──Typing (AppTypes)──▶ Config, Globals, Contexts, Tables
Runtime(app, scripts, RunContext)  : évalue chaque formule, valeurs en cache avec leurs dépendances (Execution)
                                     ◀── Data : ITableStore, IConnectorService, IChoiceValues
TestRunner ──▶ SuiteReport ──▶ sérialisé par l'hôte (console, JUnit, format d'entrée d'un outil)
L'hôte construit RunContext et consomme Publication (valeurs brutes ; empaquetage JSON à lui)
```

## Conventions

- Modèle en `record` immuables ; noms logiques partout, noms d'affichage résolus au typage.
- Formules en syntaxe en-US (sources `pa.yaml`), quelle que soit la locale.
- Locale de l'app (`Runtime.Culture`) : celle de l'évaluation (`Language()`, `Text`, `Value`, `Calendar.*`) et des valeurs converties en texte ; sans hôte, fr-FR, la locale des relevés.
- Messages en français ou en anglais (`I18n.cs`) : `T($"…")`, dont la clé est le texte français écrit dans le code, l'anglais venant de `en.json` (embarqué) ; messages de Power Fx dans la même langue (`ErrorCulture`). Langue : `CultureInfo.CurrentUICulture`, française ou sinon anglaise ; `PP_LANG` (`fr`, `en`) appliqué par la lib dès le premier message, sinon celle du système. Restent en français, quelle que soit la langue, les textes relevés dans Power Apps que l'app lit (« Le champ « X » est obligatoire. », erreurs réseau notifiées). `node scripts/i18n-test.mjs` vérifie que chaque texte est traduit (`--write` ajoute les manquants à `en.json`).
- Fonctions du runtime seulement : préfixe `__` (`__Set`, `__Track`, `__Query`, `__Aggregate`).
- Erreur d'une source (écriture refusée, appel de connecteur) : `RejectedException`, rendue en erreur Power Fx par le runtime, comme une panne du réseau. Toute autre exception est une panne du moteur : rendue elle aussi en erreur pour ne pas arrêter l'app, mais gardée dans `Runtime.Faults` (typage compris, `AppTypes.Faults`).
- Chargement : toutes les erreurs de données de test levées ensemble, avec fichier et ligne (`InvalidDataException`) ; pour les réponses simulées des connecteurs, la liste par entrée est dans `Data["Errors"]`.

## Où toucher pour…

| Besoin | Endroit |
|---|---|
| Fonction canvas | `Typing/CanvasLibrary.Functions` (signature), `Runtime.InvokeAsync` / `InvokeMoreAsync` (effet) |
| Propriété d'un contrôle | `reference/controls.json` (type, défaut), `Runtime.ComputePropertyAsync` (valeur calculée) |
| État lu par une propriété (cache, dépendances, UI à l'écoute) | `Runtime.Recalc` : atome lu (`Track`) et écrit (`Invalidate`) |
| Comportement d'un contrôle de saisie ou de liste | tables `Inputs` et `Selections` de `Runtime.Controls` |
| Formule acceptée par Studio, refusée par le moteur | `FormulaRewriter` (exécution), `StudioEngine` (typage) |
| Type de colonne | `Model.Column`, `Msapr.ColumnType` / `Cdp.Column`, `Types.Record`, `Runtime.Data` (`Value`, `Raw`), `TestData.Convert`, stores |
| Fonction déléguée | `Runtime.Delegation` : `Rewriter.Visit`, `Builder` |
| Nouvelle source de lignes | `ITableStore` + un adaptateur côté hôte, branché par `RunContext.Store` |
| Valeurs d'une colonne de choix | port `IChoiceValues`, implémenté par le store réel de l'hôte |
| Format de `tests/` | `TestLoader`, `TestData`, `ConnectorData` |

## Règles

Ces règles valent pour toute la documentation du projet (`README`, `docs/`). Les pages françaises (`docs/fr/`) font référence ; `docs/en/` en est la traduction, mise à jour avec elles.

**Une information, une maison.** Chaque fait est écrit une fois, dans la page qui en est responsable ; ailleurs, un lien.

| Fait | Maison |
|---|---|
| fonctionnement interne d'un module de la lib | la page du module ci-dessus |
| comportement reproduit, limite | [support](support.md) |
| couplage à un paquet, un format, un service | la page du module concerné |

**État courant, pas l'historique.** Une page décrit l'état du code, sans notes de développement, intentions ou jalons passés.

**Fait du code, pas du code.** Une page décrit ce que le code fait, avec ses termes propres ; elle ne paraphrase pas les fichiers, ne cite pas les lignes et ne propose pas de refonte.

**Format d'une page de module** : le rôle en tête, suivi de `[Retour]` vers la page qui l'indexe ; **Fichiers** (sauf quand le module tient dans un seul fichier, déjà nommé en tête) ; une section par sujet ; **Étendre** en fin de page.
