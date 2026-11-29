# Row sources

Provide the rows of a typed table and receive its writes. `Data/` depends only on [model](model.md); the table semantics (cache, key, constraints) are in the runtime ([tables](tables.md)), and network adapters (Dataverse, tabular connectors) stay with the host (`RunContext.Store`). [Back](README.md)

## Files

| File | Role |
|---|---|
| `Data/ITableStore.cs` | `ITableStore` contract, `SourceAttachment`, `Page`, `RejectedException` |
| `Data/IChoiceValues.cs` | `IChoiceValues` port: values of a SharePoint list choice column (`__Choices`), implemented by the host's store |
| `Data/Associations.cs` | `SeedAssociation` (association from test data); in-memory tracking of N-N associations, shared between the two tables of a link |
| `Data/TableQuery.cs` | delegated query: `TableQuery`, `Condition`, `Order`, `Aggregate`, `Op` |
| `Data/MemoryStore.cs` | in-memory rows (test data) |

## `ITableStore` contract

| Member | Role |
|---|---|
| `Read(limit)` | first rows, up to the app's data row limit (`AppData.RowLimit`): non-delegated read |
| `QueryAsync(TableQuery, size, token?)` | `Page` of the query, sorted: `size` rows at most, the first one (null token) or the next one (`Page.Next` of the previous one; null: last page); fixed number of rows (`Top`): all in one page |
| `AggregateAsync(query, aggregate, column?)` | `Count`, `Sum`, `Average`, `Min`, `Max`; no value: 0; blank column ignored; average of an integer column truncated; `MaxAggregateRows` (50,000), except the count of a whole table (Dataverse: `RetrieveTotalRecordCount`) |
| `InsertAsync(values)` | row as the source saved it (generated key) |
| `UpdateAsync(key, changes)` | `null` clears the column; absent row: created with its key (upsert) |
| `DeleteAsync(key)` | `false`: the row is absent from the source |
| `RelatedKeys(navigation, key, limit)` | N-N relationships: keys of the associated rows of the other table (navigation = `Column.Name` of a `ManyToMany` column), up to the row limit |
| `RelateAsync(navigation, key, linkedKey)` | associate two rows; already associated: `RejectedException` (Dataverse 412) |
| `UnrelateAsync(navigation, key, linkedKey)` | disassociate; not associated: no effect |
| `ImageAsync(key, column, full)` | bytes of the image of a row whose column is `SourceImage` (thumbnail, or full size); `null`: no image. Dataverse only |
| `Attachments(key)` | attachments of a row (`SourceAttachment`: `Id`, name, `AbsoluteUri`, `Reference`: content address through the connector, SharePoint list), in the source's order |
| `AttachAsync(key, name, type, bytes)` | attach a file to a row |
| `DetachAsync(key, id)` | remove an attachment of a row |

**Row format** (also that of the test data): column (`Column.Name`) → `string`, `double`, `bool`, `DateTime`, `Guid`, list of labels (multiple choice), dictionary of fields (record column), list of dictionaries (table column). Choice as label, lookup as the `Guid` of the target row, absent column: blank. Key: `Guid` (Dataverse), `double` (SharePoint), text (Excel).

`RejectedException`: write or read refused by the source; the runtime turns it into a Power Fx error.

`Condition`: `Comparison(column, Op, value)` (`Eq`/`Ne` null: blank or not), `StartsWith`, `Contains`, `All`, `Any` (empty: no row), `Not`. `TableQuery(Where, OrderBy, Top)`.

## MemoryStore

Copy of the test rows. Reproduces the semantics measured live:

- read capped at the limit, pages of a query marked by their position (token), aggregate refused beyond `MaxAggregateRows` (`AggregateQueryRecordLimit exceeded`);
- texts compared ignoring case; Dataverse: also accents (`IgnoreNonSpace`); tabular connectors: accents significant;
- blank column: different from any value, neither lower nor greater, sorted before the values (after when descending); Dataverse choice sorted on the option's value (`OptionValues`), not the label;
- key generated on insertion (Dataverse: `Guid`; list: next number; Excel text: `Guid` as `N`), never changed; update of an absent row: created with its key (upsert, like Dataverse), owner included, refused for a tabular connector (`RejectedException`, like the service); deletion of an absent row: `false`;
- owner (`ownerid`, Dataverse table that has it): the current user, for the rows that have none and on insertion.
- attachments: per row, in insertion order; `AbsoluteUri`: `memory:<id>`.

**N-N relationships**: `MemoryStore` does not store the associations (they span two tables); it reads and writes them in an `Associations` shared between an app's `MemoryStore`s (created at the `Runtime`'s `Reset`, filled with the `SeedAssociation`s of the test data). The pair is stored in its canonical form (Entity1 key, Entity2 key) per intersect table, read from both sides. Player semantics: `RelateAsync` of an association already present and `UnrelateAsync` of an absent association do nothing.

## `IChoiceValues` contract

Optional port implemented by a tabular connector store on the host side: `ValuesAsync(entity)` returns the choices of a SharePoint list column (`Column.Values` from the `.msapr`), read by `__Choices` ([tables](tables.md)). Without this port (e.g. `MemoryStore`), `__Choices` falls back to `Choices` or an empty table.

## Extending

- New source: implement `ITableStore` (and `IChoiceValues` if needed) on the host side, wired through `RunContext.Store`.
- New condition: `Condition` + translation in `MemoryStore.Matches` (and in the host's stores).
- New column type: read / write conversion in `MemoryStore` (and in the host's stores).
