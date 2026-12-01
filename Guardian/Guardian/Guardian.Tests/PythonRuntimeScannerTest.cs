using Guardian.Common.Interfaces;
using Guardian.Common.Models;
using Guardian.Scanner.Helpers;
using Guardian.Scanner.RuntimeScanners;
using Microsoft.Extensions.Logging;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Guardian.Tests
{
    public class PythonRuntimeScannerTest
    {
        [Fact]
        public async Task ScanAsync_ReturnsPythonRuntime_WhenPythonExists()
        {
            var logger =
                new Mock<ILogger<PythonRuntimeScanner>>();

            var processRunner =
                new Mock<IProcessRunner>();

            var fileEnumerator =
                new Mock<ISafeFileEnumerator>();

            processRunner
                .Setup(x => x.ExecuteAsync(
                    It.IsAny<string>(),
                    It.IsAny<string>()))
                .ReturnsAsync(new ProcessResult
                {
                    Success = true,
                    StandardOutput = "Python 3.12.5"
                });

            var scanner =
                new PythonRuntimeScanner(
                    logger.Object,
                    processRunner.Object,
                    fileEnumerator.Object);

            var result =
                await scanner.ScanAsync();

            Assert.NotEmpty(result);

            Assert.Contains(
                result,
                x => x.RunTimeType == "Python");
        }

        [Fact]
        public async Task ScanAsync_ReturnsEmptyList_WhenPythonNotInstalled()
        {
            var logger =
                new Mock<ILogger<PythonRuntimeScanner>>();

            var processRunner =
                new Mock<IProcessRunner>();

            var fileEnumerator =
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
                new PythonRuntimeScanner(
                    logger.Object,
                    processRunner.Object,
                    fileEnumerator.Object);

            var result =
                await scanner.ScanAsync();

            Assert.Empty(result);
        }
        [Fact]
        public async Task ScanAsync_ParsesPythonVersionCorrectly()
        {
            var logger =
                new Mock<ILogger<PythonRuntimeScanner>>();

            var processRunner =
                new Mock<IProcessRunner>();

            var fileEnumerator =
                new Mock<ISafeFileEnumerator>();

            processRunner
                .Setup(x => x.ExecuteAsync(
                    It.IsAny<string>(),
                    It.IsAny<string>()))
                .ReturnsAsync(new ProcessResult
                {
                    Success = true,
                    StandardOutput = "Python 3.12.5"
                });

            var scanner =
                new PythonRuntimeScanner(
                    logger.Object,
                    processRunner.Object,
                    fileEnumerator.Object);

            var result =
                await scanner.ScanAsync();

            Assert.Equal(
                "3.12.5",
                result.First().Version);
        }
        [Fact]
        public async Task ScanAsync_CallsProcessRunner()
        {
            var logger =
                new Mock<ILogger<PythonRuntimeScanner>>();

            var processRunner =
                new Mock<IProcessRunner>();

            var fileEnumerator =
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
                new PythonRuntimeScanner(
                    logger.Object,
                    processRunner.Object,
                    fileEnumerator.Object);

            await scanner.ScanAsync();

            processRunner.Verify(
                x => x.ExecuteAsync(
                    It.IsAny<string>(),
                    It.IsAny<string>()),
                Times.AtLeastOnce);
        }

        [Theory]
        [InlineData("Python 3.12.5","3.12.5")]

        [InlineData("Python 3.13.0","3.13.0")]
        public void ParsePythonVersion_ReturnsVersion(string input,string expected)
        {
            var result =
                RuntimeVersionParser
                    .ParsePythonVersion(
                        input);

            Assert.Equal(
                expected,
                result);
        }
    }
}
