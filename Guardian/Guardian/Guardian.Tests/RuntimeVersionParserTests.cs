using Guardian.Scanner.Helpers;

namespace Guardian.Tests;

public class RuntimeVersionParserTests
{
    [Theory]
    [InlineData(
        "Python 3.12.5",
        "3.12.5")]
    [InlineData(
        "Python 3.13.0",
        "3.13.0")]
    public void ParsePythonVersion_ReturnsVersion(
        string input,
        string expected)
    {
        var result =
            RuntimeVersionParser
                .ParsePythonVersion(input);

        Assert.Equal(
            expected,
            result);
    }

    [Theory]
    [InlineData(
        "java version \"21.0.8\"",
        "21.0.8")]
    [InlineData(
        "openjdk version \"17.0.16\"",
        "17.0.16")]
    public void ParseJavaVersion_ReturnsVersion(
        string input,
        string expected)
    {
        var result =
            RuntimeVersionParser
                .ParseJavaVersion(input);

        Assert.Equal(
            expected,
            result);
    }
}