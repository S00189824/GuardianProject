namespace Guardian.Common.Configuration;

public static class GuardianSettings
{
    public static IReadOnlyList<string>
    RuntimeScanLocations =>
[
    @"C:\Program Files",
    @"C:\Program Files (x86)"
];
}