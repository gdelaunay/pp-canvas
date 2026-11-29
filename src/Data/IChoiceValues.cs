// Valeurs d'une colonne de choix d'une liste SharePoint, lues par le connecteur tabulaire de l'hôte (Execution/Runtime.Functions :
// __Choices). Port : l'hôte l'implémente sur son store réel (TabularStore), la lib n'appelle aucun réseau. Sans lui, aucune valeur
// connue ({Value} par choix, relevé) : cas hors connecteur du moteur.
namespace PpCanvas.Data;

interface IChoiceValues
{
    // Valeurs de la colonne de choix (entité du .msapr), dans l'ordre de la liste
    Task<IReadOnlyList<string>> ValuesAsync(string entity);
}
