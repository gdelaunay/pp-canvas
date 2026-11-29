# Documentation de la lib

Sémantique canvas partagée : chaque page décrit un module de `Pp.Canvas`. Le comportement reproduit, les limites de parité et les relevés au player restent documentés côté pp-runtimes (`docs/fr/support.md` du dépôt pp-runtimes) ; cette doc y renvoie au lieu de re-décrire.

| Page | Pour |
|---|---|
| [runtime](runtime.md) | exécution d'une app : état, recalcul, publication |
| [typing](typing.md) | typage des formules : types inférés des contrôles, portée |
| [loading](loading.md) | lecture d'une app : .msapp, sources, WADL, catalogue |
| [model](model.md) | le modèle d'app et ses connecteurs |
| [tables](tables.md) | sources de données et tables en mémoire |
| [stores](stores.md) | le port ITableStore et les valeurs qu'il échange |
| [delegation](delegation.md) | requêtes déléguées à une source |
| [controls](controls.md) | contrôles : propriétés, sémantique propre à chacun |
| [connectors](connectors.md) | connecteurs d'action et le port IConnectorService |
| [hosting](hosting.md) | le contrat hôte : RunContext, ICanvasHost, capacités |
| [testing](testing.md) | types de résultat et exécution des tests Test Studio |
| [reference](reference.md) | ressources de référence embarquées (catalogue, thèmes) |

## Règles

Ces règles valent pour toute la documentation du projet (`README`, `docs/`). Les pages françaises (`docs/fr/`) font référence ; `docs/en/` en est la traduction, mise à jour avec elles.

**Une information, une maison.** Chaque fait est écrit une fois, dans la page qui en est responsable ; ailleurs, un lien.

| Fait | Maison |
|---|---|
| fonctionnement interne d'un module de la lib | la page du module ci-dessus |
| comportement reproduit, limite de parité, relevé au player | pp-runtimes, `canvas/docs/fr/support.md` |
| ce qui passe sur le fil entre le runtime et une UI | pp-runtimes, `canvas/docs/fr/protocol.md` |
| couplage à un paquet, un format, un service, un outil | pp-runtimes, `canvas/docs/fr/dependencies.md` |

**État courant, pas l'historique.** Une page décrit l'état du code, sans notes de développement, intentions ou jalons passés.

**Fait du code, pas du code.** Une page décrit ce que le code fait, avec ses termes propres ; elle ne paraphrase pas les fichiers, ne cite pas les lignes et ne propose pas de refonte.
