// Formules que Studio refuse : erreur de typage, la formule ne s'exécute pas
using Microsoft.PowerFx.Types;
using PpCanvas.Execution;
using PpCanvas.Model;
using PpCanvas.Typing;

namespace PpCanvas.Tests;

public class TypingTests
{
    [Theory]
    [InlineData("GroupBy(SousTaches, Absente, G)", "Absente")]
    [InlineData("GroupBy(SousTaches, Projet, Projet)", "Projet")]
    [InlineData("GroupBy(SousTaches, Projet, \"G\")", "identificateur")]
    [InlineData("Ungroup(SousTaches, Projet)", "Table")]
    [InlineData("Validate(SousTaches, Absente, 1)", "Absente")]
    [InlineData("Validate(SousTaches, \"Absente\", 1)", "Absente")]
    [InlineData("Validate(SousTaches, First(SousTaches), {Absente: 1})", "Absente")]
    [InlineData("Validate(SousTaches, 1, {Titre: \"x\"})", "argument")]
    [InlineData("Validate(SousTaches, First(SousTaches), \"x\")", "argument")]
    [InlineData("etqA.Absente", "Absente")] // instance d'un composant de bibliothèque : typée comme un composant local
    public async Task Rejected(string formula, string message)
    {
        var value = await new Runtime(Fixtures.Load("Runtime")).EvalAsync(null, formula, true, null);
        var error = Assert.IsType<ErrorValue>(value);
        Assert.Contains("formule invalide", Runtime.Errors(error));
        Assert.Contains(message, Runtime.Errors(error));
    }

    // Bind : la liaison pour la vérification statique d'un hôte (AppChecker du toolkit). Une formule juste se lie ;
    // une formule fausse est liée aussi — c'est l'hôte qui demande les erreurs (`ApplyErrors`), pas la lib.
    [Fact]
    public void BindLeavesReportingToTheHost()
    {
        var types = new AppTypes(Fixtures.Load("Runtime"));
        var button = types.App.Element("btnAjouter");

        Assert.NotNull(types.Bind(button, "OnSelect", new Formula("Reset(txtNom)", true)));

        var bad = types.Bind(button, "OnSelect", new Formula("Absente + 1", false));
        Assert.NotNull(bad);
        // Rien n'est signalé à la liaison : `IsSuccess` et `Errors` viennent d'`ApplyErrors`, la politique de rapport reste à l'hôte
        Assert.Empty(bad.Errors);
        bad.ApplyErrors();
        Assert.False(bad.IsSuccess);
        Assert.Contains(bad.Errors, e => e.Message.Contains("Absente"));
    }
}
