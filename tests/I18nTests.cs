// Langue des messages (I18n) : français par défaut pour toute la suite, quelle que soit la langue de la machine (les tests
// vérifient les textes de référence) ; anglais par le catalogue embarqué. Langue du navigateur : côté hôte (runtime de dev).
using System.Globalization;
using System.Runtime.CompilerServices;
using Microsoft.PowerFx.Types;
using PpCanvas.Execution;
using static PpCanvas.I18n;

namespace PpCanvas.Tests;

public class I18nTests
{
    [ModuleInitializer]
    internal static void French() => CultureInfo.DefaultThreadCurrentUICulture = CultureInfo.CurrentUICulture = new("fr-FR");

    static readonly CultureInfo English = new("en-US");

    [Fact]
    public void FrenchIsTheReference()
    {
        var name = "Label1";
        Assert.Equal("Label1 : cible inconnue", T($"{name} : cible inconnue"));
    }

    [Fact]
    public void EnglishFromCatalog()
    {
        var name = "Label1";
        Assert.Equal("Label1: unknown target", T($"{name} : cible inconnue", English));
        Assert.Equal("{ field: value } expected", T($"{{ champ: valeur }} attendu", English));
    }

    [Fact]
    public void MissingTranslationFallsBackToFrench() => Assert.Equal("texte absent du catalogue", T($"texte absent du catalogue", English));

    // Session en anglais : messages du moteur et de Power Fx dans cette langue
    [Fact]
    public async Task RuntimeMessagesFollowTheCurrentLanguage()
    {
        CultureInfo.CurrentUICulture = English;
        try
        {
            var runtime = new Runtime(Fixtures.Load("Carre"));
            var error = Assert.IsType<ErrorValue>(await runtime.EvalAsync(null, "Inconnue + 1", false, null));
            Assert.StartsWith("invalid formula: ", error.Errors[0].Message);
            Assert.Contains("Inconnue", error.Errors[0].Message);
            Assert.DoesNotContain("formule", error.Errors[0].Message);
        }
        finally { CultureInfo.CurrentUICulture = new("fr-FR"); }
    }

    // Locale de l'app : évaluation de Power Fx (Language, Text, Calendar) ; la syntaxe reste en-US (virgules)
    [Theory]
    [InlineData("fr-FR", "fr-FR|1234,5|15/03/2026|janvier")]
    [InlineData("en-US", "en-US|1234.5|3/15/2026|January")]
    public async Task AppLocale(string culture, string expected)
    {
        var runtime = new Runtime(Fixtures.Load("Carre")) { Culture = new(culture) };
        var value = await runtime.EvalAsync(null,
            "Concat([Language(), Text(1234.5), Text(Date(2026, 3, 15)), First(Calendar.MonthsLong()).Value], Value, \"|\")", false, null);
        Assert.Equal(expected, Assert.IsType<StringValue>(value).Value);
    }

}
