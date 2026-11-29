# Sources de lignes

Fournissent les lignes d'une table typée et reçoivent ses écritures. `Data/` ne dépend que de [model](model.md) ; la sémantique de table (cache, clé, contraintes) est dans le runtime ([tables](tables.md)), et les adaptateurs réseau (Dataverse, connecteurs tabulaires) restent chez l'hôte (`RunContext.Store`). [Retour](README.md)

## Fichiers

| Fichier | Rôle |
|---|---|
| `Data/ITableStore.cs` | contrat `ITableStore`, `SourceAttachment`, `Page`, `RejectedException` |
| `Data/IChoiceValues.cs` | port `IChoiceValues` : valeurs d'une colonne de choix d'une liste SharePoint (`__Choices`), implémenté par le store de l'hôte |
| `Data/Associations.cs` | `SeedAssociation` (association d'une donnée de test) ; suivi des associations N-N en mémoire, partagé entre les deux tables d'un rapport |
| `Data/TableQuery.cs` | requête déléguée : `TableQuery`, `Condition`, `Order`, `Aggregate`, `Op` |
| `Data/MemoryStore.cs` | lignes en mémoire (données de test) |

## Contrat `ITableStore`

| Membre | Rôle |
|---|---|
| `Read(limite)` | premières lignes, jusqu'à la limite de lignes de données de l'app (`AppData.RowLimit`) : lecture non déléguée |
| `QueryAsync(TableQuery, taille, jeton?)` | `Page` de la requête, triée : `taille` lignes au plus, la première (jeton nul) ou la suivante (`Page.Next` de la précédente ; nul : dernière page) ; nombre de lignes fixé (`Top`) : toutes d'une page |
| `AggregateAsync(query, aggregate, colonne?)` | `Count`, `Sum`, `Average`, `Min`, `Max` ; aucune valeur : 0 ; colonne vide ignorée ; moyenne d'une colonne entière tronquée ; `MaxAggregateRows` (50 000), sauf le comptage d'une table entière (Dataverse : `RetrieveTotalRecordCount`) |
| `InsertAsync(valeurs)` | ligne telle que la source l'a enregistrée (clé générée) |
| `UpdateAsync(clé, changements)` | `null` vide la colonne ; ligne absente : créée avec sa clé (upsert) |
| `DeleteAsync(clé)` | `false` : la ligne est absente de la source |
| `RelatedKeys(navigation, clé, limite)` | relations N-N : clés des lignes de l'autre table associées (navigation = `Column.Name` d'une colonne `ManyToMany`), jusqu'à la limite de lignes |
| `RelateAsync(navigation, clé, cléLiée)` | associer deux lignes ; déjà associée : `RejectedException` (Dataverse 412) |
| `UnrelateAsync(navigation, clé, cléLiée)` | dissocier ; non associée : sans effet |
| `ImageAsync(clé, colonne, full)` | octets de l'image d'une ligne dont la colonne vaut `SourceImage` (miniature, ou format réel) ; `null` : pas d'image. Dataverse seulement |
| `Attachments(clé)` | pièces jointes d'une ligne (`SourceAttachment` : `Id`, nom, `AbsoluteUri`, `Reference` : adresse du contenu par le connecteur, liste SharePoint), dans l'ordre de la source |
| `AttachAsync(clé, nom, type, octets)` | joindre un fichier à une ligne |
| `DetachAsync(clé, id)` | retirer une pièce jointe d'une ligne |

**Format des lignes** (aussi celui des données de test) : colonne (`Column.Name`) → `string`, `double`, `bool`, `DateTime`, `Guid`, liste de libellés (choix multiple), dictionnaire des champs (colonne record), liste de dictionnaires (colonne table). Choix en libellé, lookup en `Guid` de la ligne visée, colonne absente : vide. Clé : `Guid` (Dataverse), `double` (SharePoint), texte (Excel).

`RejectedException` : écriture ou lecture refusée par la source ; le runtime la rend en erreur Power Fx.

`Condition` : `Comparison(colonne, Op, valeur)` (`Eq`/`Ne` nul : vide ou non), `StartsWith`, `Contains`, `All`, `Any` (vide : aucune ligne), `Not`. `TableQuery(Where, OrderBy, Top)`.

## MemoryStore

Copie des lignes de test. Reproduit la sémantique mesurée en direct :

- lecture plafonnée à la limite, pages d'une requête repérées par leur position (jeton), agrégat refusé au-delà de `MaxAggregateRows` (`AggregateQueryRecordLimit exceeded`) ;
- textes comparés sans tenir compte de la casse ; Dataverse : ni des accents (`IgnoreNonSpace`) ; connecteurs tabulaires : accents significatifs ;
- colonne vide : différente de toute valeur, ni inférieure ni supérieure, triée avant les valeurs (après en décroissant) ; choix Dataverse trié sur la valeur de l'option (`OptionValues`), pas le libellé ;
- clé générée à l'ajout (Dataverse : `Guid` ; liste : numéro suivant ; Excel texte : `Guid` en `N`), jamais modifiée ; modification d'une ligne absente : créée avec sa clé (upsert, comme Dataverse), propriétaire compris, refusée pour un connecteur tabulaire (`RejectedException`, comme le service) ; suppression d'une ligne absente : `false` ;
- propriétaire (`ownerid`, table Dataverse qui l'a) : l'utilisateur courant, pour les lignes qui n'en ont pas et à l'ajout.
- pièces jointes : par ligne, dans l'ordre d'ajout ; `AbsoluteUri` : `memory:<id>`.

**Relations N-N** : `MemoryStore` ne stocke pas les associations (elles portent sur deux tables) ; il les lit et écrit dans un `Associations` partagé entre les `MemoryStore` d'une app (créé au `Reset` de `Runtime`, peuplé des `SeedAssociation` des données de test). La paire est rangée sous sa forme canonique (clé Entity1, clé Entity2) par table d'intersection, lue des deux côtés. Sémantique du player : `RelateAsync` d'une association déjà présente et `UnrelateAsync` d'une association absente ne font rien.

## Contrat `IChoiceValues`

Port optionnel implémenté par le store d'un connecteur tabulaire côté hôte : `ValuesAsync(entity)` renvoie les choix d'une colonne de liste SharePoint (`Column.Values` du `.msapr`), lus par `__Choices` ([tables](tables.md)). Sans ce port (ex. `MemoryStore`), `__Choices` retombe sur `Choices` ou une table vide.

## Étendre

- Nouvelle source : implémenter `ITableStore` (et `IChoiceValues` au besoin) côté hôte, branchée par `RunContext.Store`.
- Nouvelle condition : `Condition` + traduction dans `MemoryStore.Matches` (et dans les stores de l'hôte).
- Nouveau type de colonne : conversion lecture / écriture dans `MemoryStore` (et dans les stores de l'hôte).
