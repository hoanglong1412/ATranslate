using System.Runtime.CompilerServices;
using System.Xml.Linq;

namespace ATranslate.UnitTests;

public class ArchitectureTests
{
    private static readonly string _source = Path.GetFullPath(Path.Combine(Folder(), "..", "..", "src"));

    [Theory]
    [InlineData("Domain")]
    [InlineData("Application", "Domain")]
    [InlineData("Infrastructure", "Application", "Domain")]
    [InlineData("Presentation", "Application", "Domain", "Infrastructure")]
    public void ProjectReferencesPointInwards(string project, params string[] allowed)
    {
        var file = Path.Combine(_source, "ATranslate." + project, $"ATranslate.{project}.csproj");

        var references = XDocument.Load(file).Descendants("ProjectReference")
            .Select(r => Path.GetFileNameWithoutExtension(r.Attribute("Include")!.Value.Replace('\\', '/')))
            .Order();

        Assert.Equal(allowed.Select(a => "ATranslate." + a).Order(), references);
    }

    [Fact]
    public void BothThemesDefineTheSameKeys() => Assert.Equal(Keys("Dark"), Keys("Light"));

    private static List<string> Keys(string theme)
    {
        XNamespace x = "http://schemas.microsoft.com/winfx/2006/xaml";
        var file = Path.Combine(_source, "ATranslate.Presentation", "Themes", theme + ".xaml");
        return XDocument.Load(file).Root!.Elements().Select(e => e.Attribute(x + "Key")!.Value).Order().ToList();
    }

    private static string Folder([CallerFilePath] string file = "") => Path.GetDirectoryName(file)!;
}
