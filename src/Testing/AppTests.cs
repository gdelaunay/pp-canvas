// Tests Test Studio d'une app : types du résultat (suites, cas, étapes) portés par la lib ; la lecture des fichiers
// tests/<suite>.yaml (hôte : format du runtimes) produit ces types. Sans Id, une suite ou un cas est identifié par son nom.
using PpCanvas.Execution;

namespace PpCanvas.Testing;

sealed record AppTests(IReadOnlyDictionary<string, string> Properties, IReadOnlyList<TestSuite> Suites, RunContext Context);
sealed record TestSuite(string Id, string Name, string? Description, IReadOnlyList<TestCase> Cases);
sealed record TestCase(string Id, string Name, string? Description, IReadOnlyList<TestStep> Steps);
sealed record TestStep(string? Description, string Formula);
