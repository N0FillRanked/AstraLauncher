using FufuLauncher.Helpers;
using Xunit;

public class LocalResourceTests : IDisposable
{
    private readonly DirectoryInfo root = Directory.CreateTempSubdirectory("LocalResources-");

    [Fact]
    public async Task NoTermsFileReturnsEmpty()
    {
        Assert.Equal("", await LocalResources.ReadAgreementAsync(root.FullName, true));
    }

    [Fact]
    public async Task AgreementUsesSelectedLanguageThenLocalFallback()
    {
        var dir = Directory.CreateDirectory(Path.Combine(root.FullName, "Agreements"));
        await File.WriteAllTextAsync(Path.Combine(dir.FullName, "EN-UserAgreement.txt"), "line 1\r\nline 2");
        Assert.Equal("line 1\nline 2", await LocalResources.ReadAgreementAsync(root.FullName, true));
        await File.WriteAllTextAsync(Path.Combine(dir.FullName, "CN-UserAgreement.txt"), "示例");
        Assert.Equal("示例", await LocalResources.ReadAgreementAsync(root.FullName, true));
        Assert.Equal("line 1\nline 2", await LocalResources.ReadAgreementAsync(root.FullName, false));
    }

    [Theory]
    [InlineData("http://example.invalid/test.png")]
    [InlineData("https://example.invalid/image.jpg")]
    [InlineData(@"\\example.invalid\share\image.png")]
    [InlineData("file://example.invalid/image.jpg")]
    [InlineData("ms-appx://other/image.png")]
    [InlineData("ftp://example.invalid/image.png")]
    public void NoExternalImage(string path) => Assert.Null(LocalResources.HelpImage(root.FullName, path));

    [Fact]
    public void LocalImagesStayBelowApplicationRoot()
    {
        var child = root.CreateSubdirectory("child");
        var path = Path.Combine(root.FullName, "sample.png");
        File.WriteAllText(path, "test");
        Assert.Equal(new Uri(path), LocalResources.HelpImage(root.FullName, "sample.png"));
        Assert.Null(LocalResources.HelpImage(child.FullName, "../sample.png"));
        Assert.NotNull(LocalResources.HelpImage(root.FullName, "ms-appx:///Assets/icon.png"));
    }

    public void Dispose() => root.Delete(true);
}
