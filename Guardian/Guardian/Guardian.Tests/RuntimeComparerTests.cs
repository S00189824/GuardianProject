using Guardian.Common.Models;
using Guardian.Scanner.Comparison;

namespace Guardian.Tests;

public class RuntimeComparerTests
{
    [Fact]
    public void Compare_ReturnsRuntimeAdded()
    {
        var comparer =
            new RuntimeComparer();

        var previous =
            new List<RuntimeInventory>();

        var current =
            new List<RuntimeInventory>
            {
                new()
                {
                    RunTimeType = "OpenSSL",
                    Name = "libssl-3-x64.dll",
                    Version = "3.5.4"
                }
            };

        var findings =
            comparer.Compare(
                1,
                previous,
                current);

        Assert.Single(findings);

        Assert.Equal(
            "Runtime Added",
            findings[0].FindingType);
    }
    [Fact]
    public void Compare_ReturnsRuntimeRemoved()
    {
        var comparer =
            new RuntimeComparer();

        var previous =
            new List<RuntimeInventory>
            {
            new()
            {
                RunTimeType = "Java",
                Name = "Java Runtime",
                Version = "21.0.8"
            }
            };

        var current =
            new List<RuntimeInventory>();

        var findings =
            comparer.Compare(
                1,
                previous,
                current);

        Assert.Single(findings);

        Assert.Equal(
            "Runtime Removed",
            findings[0].FindingType);
    }
    [Fact]
    public void Compare_ReturnsRuntimeUpdated()
    {
        var comparer =
            new RuntimeComparer();

        var previous =
            new List<RuntimeInventory>
            {
            new()
            {
                RunTimeType = "PHP",
                Name = "PHP CLI",
                Version = "8.3.20"
            }
            };

        var current =
            new List<RuntimeInventory>
            {
            new()
            {
                RunTimeType = "PHP",
                Name = "PHP CLI",
                Version = "8.3.21"
            }
            };

        var findings =
            comparer.Compare(
                1,
                previous,
                current);

        Assert.Single(findings);

        Assert.Equal(
            "Runtime Updated",
            findings[0].FindingType);
    }
    [Fact]
    public void Compare_ReturnsNoFindings_WhenNothingChanges()
    {
        var comparer =
            new RuntimeComparer();

        var previous =
            new List<RuntimeInventory>
            {
            new()
            {
                RunTimeType = ".NET",
                Name = "Microsoft.NETCore.App",
                Version = "9.0.2"
            }
            };

        var current =
            new List<RuntimeInventory>
            {
            new()
            {
                RunTimeType = ".NET",
                Name = "Microsoft.NETCore.App",
                Version = "9.0.2"
            }
            };

        var findings =
            comparer.Compare(
                1,
                previous,
                current);

        Assert.Empty(findings);
    }
}