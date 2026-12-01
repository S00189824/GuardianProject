using Guardian.Scanner.Services;

public class SafeFileEnumeratorTests
{
    [Fact]
    public void ReturnsEmptyForMissingDirectory()
    {
        var enumerator =
            new SafeFileEnumerator();

        var result =
            enumerator.EnumerateDirectories(
                @"C:\DefinitelyDoesNotExist")
            .ToList();

        Assert.Empty(result);
    }
}