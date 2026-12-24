namespace AVAPHIScanner.Tests;

/// <summary>AVAPHIScanner --version (or -v): the name and version, and no window.</summary>
public sealed class VersionFlagTests
{
    [Theory]
    [InlineData("--version")]
    [InlineData("-v")]
    public void Prints_the_name_and_version_and_opens_no_window(string flag)
    {
        var before = Console.Out;
        var output = new StringWriter();
        Console.SetOut(output);
        try { Assert.Equal(0, Program.Main([flag])); }
        finally { Console.SetOut(before); }
        Assert.Matches(@"^AVAPHIScanner \d+\.\d+\.\d+\r?\n$", output.ToString());
    }
}
