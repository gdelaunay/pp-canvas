# Écrire les tests d'une app

Les tests sont ceux de **Test Studio** (suites, cas, étapes en Power Fx), joués localement. [Retour](README.md)

## Structure

Une app = un dossier `Src/*.pa.yaml` (sources de Studio), avec en option son `*.msapr` (sources de données, connecteurs) et un dossier `tests/` :

| Fichier | Contenu |
|---|---|
| `tests/*.yaml` | une suite par fichier |
| `tests/_app.yaml` | propriétés globales : `OnTestCaseStart`, `OnTestCaseComplete`, `OnTestSuiteComplete` |
| `tests/_runtime.yaml` | exécution locale : `User` (`FullName`, `Email`, `Image`, `EntraObjectId`), `Params` (valeurs de `Param(nom)`) |
| `tests/data/*.yaml`, `*.csv` | lignes des tables au début de chaque cas ; sans fichier, tables vides |
| `tests/connectors/*.yaml` | réponses simulées des connecteurs ; sans fichier, tout appel est en erreur |

Les fichiers commençant par `_` dans `data/` et `connectors/` sont ignorés.

Une app d'un projet pp-toolkit a ses composants de bibliothèque dans `<app>/../../libraries/<Lib>/Src/Components/*.pa.yaml`, lus comme des composants locaux (ou dans le dossier passé à `AppLoader.Load`). Bibliothèque introuvable : ses instances ne sont pas typées ([support](support.md#composants)).

## Suites et cas

```yaml
Suite: Projets
Description: …          # facultatif
Id: projets             # facultatif, à défaut le nom
Cases:
  - Name: Création
    Steps:
      - Select(btnNouveau)
      - Description: Saisie du nom
        Formula: SetProperty(txtNom.Text, "Alpha")
      - Assert(lblTitre.Text = "Alpha", "Titre attendu")
```

- Étape : formule seule, ou `{ Description, Formula }`. Une formule contenant `:` se met entre guillemets ou en bloc `|-`.
- Chaque cas part d'une app neuve : `OnStart`, écran de départ, variables et collections vides, tables rechargées, aucune saisie, horloge à 0.
- Un cas s'arrête à la première erreur ou au premier `Assert` faux. Un cas sans étape est ignoré.
- `OnTestCaseComplete` voit `TestCaseResult`, `OnTestSuiteComplete` voit `TestSuiteResult` (champs de la doc Microsoft). Une erreur de `OnTestCaseComplete` fait échouer le cas, celle de `OnTestSuiteComplete` est signalée sur la suite.

## Données de test

Un fichier par table (YAML ou CSV), pour les tables Dataverse et celles des connecteurs tabulaires (SharePoint, SQL Server, Excel).

```yaml
# tests/data/projets.yaml
Table: Projets pp        # facultatif, à défaut le nom du fichier
Records:
  - Id: 7c1d…            # facultatif : clé primaire, générée sinon
    pptst_nom: Alpha
    pptst_statut: En cours
    pptst_client: Contoso   # lookup : GUID, nom principal ou { colonne: valeur }
```

- **Table** : nom dans l'app, nom logique ou jeu d'entités.
- **Colonne** : nom dans les formules, nom logique, nom d'affichage, ou nom logique sans préfixe d'éditeur (`Code` → `pptst_code`).
- **Valeurs** : choix par libellé ou valeur (Oui/Non : aussi `true` / `false`) ; choix multiple en liste (CSV : `A;C`) ; date-heure sans fuseau telle quelle.
- **Lookup** : la ligne visée doit être dans les données de test.
- **Liste SharePoint** : colonnes par nom interne (`field_2`) ou d'affichage ; clé `ID` (nombre ; à défaut, numéro suivant le plus grand) ; colonne record (choix, personne) par sa valeur (`cr96f_moteur: Diesel`, champ `Value`) ou `{ champ: valeur }`.
- **CSV** : séparateur `,` ou `;` (détecté), UTF-8 ; cellule vide : colonne absente ; `null` : vide.
- Colonnes image, fichier et non typées : non prises en charge.
- Toutes les erreurs de données sont levées avant l'exécution, avec fichier et ligne.

## Réponses simulées des connecteurs

Un fichier par connecteur, vérifié d'après sa description dans le `.msapr` (opérations, paramètres, types des réponses). Chaque opération a un cas ou une liste de cas : le premier dont `Args` correspond aux arguments passés (sans `Args` : tout appel) donne sa réponse (`Response`, absente : réponse vide) ou une erreur (`Error`). Un appel sans cas est en erreur, avec ses arguments.

```yaml
# tests/connectors/Office365Users.yaml
Connector: office365users          # nom dans l'app, ou de l'API ; défaut : nom du fichier
Operations:
  MyProfileV2:
    Response: { displayName: Alice Martin, mail: alice@contoso.com }
  UserProfileV2:
    - Args: { id: bob@contoso.com }
      Response: { displayName: Bob Durand }
    - Error: Utilisateur introuvable
```

## Exécution

`TestLoader.Load(appDir, app.Data)` lit le dossier `tests/` en `AppTests` (suites, propriétés globales et `RunContext` pré-rempli avec `MemoryStore` et `SimulatedConnectors`), puis `new TestRunner(app, tests).RunAsync()` exécute les suites et produit un `SuiteReport` par suite ([testing](testing.md)). L'hôte peut remplacer les stores ou les connecteurs dans `RunContext` pour exécuter les mêmes suites contre un environnement en direct, et sérialise les rapports (console, JUnit, JSON).
