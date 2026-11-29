// Réponses simulées des connecteurs (tests/connectors) : agrégation des erreurs, une par entrée
using PpCanvas.Testing;

namespace PpCanvas.Tests;

public class ConnectorDataTests
{
    // Toutes les erreurs ensemble, dans l'ordre des fichiers, chacune dans Data["Errors"] et dans le message
    [Fact]
    public void InvalidResponsesAreReportedOneEntryEach()
    {
        var dir = Directory.CreateTempSubdirectory().FullName;
        try
        {
            var connectors = Directory.CreateDirectory(Path.Combine(dir, "tests", "connectors")).FullName;
            File.WriteAllText(Path.Combine(connectors, "Office365Users.yaml"),
                "Connector: office365users\nOperations:\n  OperationAbsente:\n    Response: {}\n  MyProfileV2:\n    Réponse: {}\n");
            File.WriteAllText(Path.Combine(connectors, "Absent.yaml"), "Connector: inconnu\nOperations: {}\n");
            var e = Assert.Throws<InvalidDataException>(() => ConnectorData.Load(dir, Fixtures.Load("Connecteurs").Data));
            var errors = Assert.IsAssignableFrom<IReadOnlyList<string>>(e.Data[ConnectorData.ErrorsKey]);
            Assert.Equal(3, errors.Count);
            Assert.StartsWith("tests/connectors/Absent.yaml : connecteur inconnu absent de l'app", errors[0]);
            Assert.StartsWith("tests/connectors/Office365Users.yaml, OperationAbsente : opération inconnue de", errors[1]);
            Assert.StartsWith("tests/connectors/Office365Users.yaml, MyProfileV2 : clé(s) inconnue(s) Réponse", errors[2]);
            Assert.All(errors, error => Assert.Contains(error, e.Message));
        }
        finally { Directory.Delete(dir, true); }
    }
}
