using Guardian.Common.Interfaces;
using Guardian.Common.Models;
using Guardian.Scanner.RuntimeScanners;
using Guardian.Scanner.Services;
using Microsoft.Extensions.Logging;
using Moq;

namespace Guardian.Tests;

public class JavaRuntimeScannerTests
{
    [Fact]
    public async Task ScanAsync_ReturnsEmptyList_WhenJavaNotInstalled()
    {
        // Arrange

        var logger =
            new Mock<ILogger<JavaRuntimeScanner>>();

        var processRunner =
            new Mock<IProcessRunner>();

        var safeFileEnumerator =
        new Mock<ISafeFileEnumerator>();

        processRunner
            .Setup(x => x.ExecuteAsync(
                It.IsAny<string>(),
                It.IsAny<string>()))
            .ReturnsAsync(new ProcessResult
            {
                Success = false
            });

        var scanner =
    new JavaRuntimeScanner(
        logger.Object,
        processRunner.Object,
        safeFileEnumerator.Object);

        // Act

        var result =
            await scanner.ScanAsync();

        // Assert

        Assert.Empty(result);
    }

    [Fact]
    public async Task ScanAsync_ReturnsJavaRuntime_WhenJavaExists()
    {
        // Arrange

        var logger =
            new Mock<ILogger<JavaRuntimeScanner>>();

        var processRunner =
            new Mock<IProcessRunner>();

        var safeFileEnumerator =
    new Mock<ISafeFileEnumerator>();

        processRunner
            .Setup(x => x.ExecuteAsync(
                It.IsAny<string>(),
                "-version"))
            .ReturnsAsync(new ProcessResult
            {
                Success = true,

                StandardError =
                    """
                java version "21.0.8"
                Java(TM) SE Runtime Environment
                """
            });

        var scanner =
    new JavaRuntimeScanner(
        logger.Object,
        processRunner.Object,
        safeFileEnumerator.Object);

        // Act

        var result =
            await scanner.ScanAsync();

        // Assert

        Assert.NotEmpty(result);

        var runtime = result.First();

        Assert.Equal(
            "Java",
            runtime.RunTimeType);

        Assert.Equal(
            "21.0.8",
            runtime.Version);
    }

    [Theory]
    [InlineData(
    "java version \"21.0.8\"",
    "21.0.8")]
    [InlineData(
    "openjdk version \"17.0.16\"",
    "17.0.16")]
    public async Task ScanAsync_ParsesVersionCorrectly(
    string javaOutput,
    string expectedVersion)
    {
        var logger =
            new Mock<ILogger<JavaRuntimeScanner>>();

        var processRunner =
            new Mock<IProcessRunner>();

        var safeFileEnumerator =
    new Mock<ISafeFileEnumerator>();

        processRunner
            .Setup(x => x.ExecuteAsync(
                It.IsAny<string>(),
                It.IsAny<string>()))
            .ReturnsAsync(new ProcessResult
            {
                Success = true,
                StandardError = javaOutput
            });

        var scanner =
    new JavaRuntimeScanner(
        logger.Object,
        processRunner.Object,
        safeFileEnumerator.Object);

        var result =
            await scanner.ScanAsync();

        Assert.Equal(
            expectedVersion,
            result.First().Version);
    }
    [Fact]
    public async Task ScanAsync_CallsProcessRunner()
    {
        var logger =
            new Mock<ILogger<JavaRuntimeScanner>>();

        var processRunner =
            new Mock<IProcessRunner>();
        var safeFileEnumerator =
    new Mock<ISafeFileEnumerator>();

        processRunner
            .Setup(x => x.ExecuteAsync(
                It.IsAny<string>(),
                It.IsAny<string>()))
            .ReturnsAsync(new ProcessResult
            {
                Success = false
            });

        var scanner =
    new JavaRuntimeScanner(
        logger.Object,
        processRunner.Object,
        safeFileEnumerator.Object);

        await scanner.ScanAsync();

        processRunner.Verify(
            x => x.ExecuteAsync(
                It.IsAny<string>(),
                It.IsAny<string>()),
            Times.AtLeastOnce);
    }
}