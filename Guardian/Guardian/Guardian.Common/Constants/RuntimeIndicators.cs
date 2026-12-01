namespace Guardian.Common.Constants;

public static class RuntimeIndicators
{
    public static readonly string[] PhpIndicators =
    [
        "php.exe",
        "php-cgi.exe",
        "php8ts.dll",
        "php7ts.dll"
    ];

    public static readonly string[] PythonIndicators =
    [
        "python.exe",
        "python3.dll"
    ];

    public static readonly string[] OpenSslIndicators =
    [
        "libssl*.dll",
        "libcrypto*.dll"
    ];
}