// Langue des messages (I18n) : français par défaut pour toute la suite, quelle que soit la langue de la machine (les tests
// vérifient les textes de référence) ; anglais par le catalogue embarqué. Langue du navigateur : côté hôte (runtime de dev).
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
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

    // Catalogue additionnel d'un hôte (I18n.AddCatalog) : traduction en anglais, priorité au plus récent,
    // repli sur celui de la lib, ignoré en français. Clés propres à chaque test : Extra est global à l'assembly.
    static MemoryStream Catalog(params (string Key, string En)[] texts)
    {
        var json = JsonSerializer.Serialize(texts.ToDictionary(t => t.Key, t => t.En));
        return new MemoryStream(Encoding.UTF8.GetBytes(json));
    }

    [Fact]
    public void HostCatalogTranslatesInEnglish()
    {
        AddCatalog(Catalog(("{0} : relevé de l'hôte", "{0}: host reading")));
        var name = "Capteur1";
        Assert.Equal("Capteur1: host reading", T($"{name} : relevé de l'hôte", English));
    }

    [Fact]
    public void HostCatalogLatestRegistrationWins()
    {
        AddCatalog(Catalog(("{0} : premier hôte", "{0}: first host")));
        AddCatalog(Catalog(("{0} : premier hôte", "{0}: second host")));
        var name = "Capteur1";
        Assert.Equal("Capteur1: second host", T($"{name} : premier hôte", English));
    }

    [Fact]
    public void HostCatalogFallsBackToTheLibraryOne()
    {
        AddCatalog(Catalog(("{0} : clé absente de la lib", "{0}: lib-unknown key")));
        var name = "Label1";
        Assert.Equal("Label1: unknown target", T($"{name} : cible inconnue", English));
    }

    [Fact]
    public void HostCatalogIsIgnoredInFrench()
    {
        AddCatalog(Catalog(("{0} : relevé de l'hôte", "{0}: host reading")));
        var name = "Capteur1";
        Assert.Equal("Capteur1 : relevé de l'hôte", T($"{name} : relevé de l'hôte", new("fr-FR")));
    }

}
