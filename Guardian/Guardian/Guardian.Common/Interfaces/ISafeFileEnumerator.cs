namespace Guardian.Common.Interfaces;

public interface ISafeFileEnumerator
{
    IEnumerable<string> EnumerateDirectories(
        string rootPath);

    IEnumerable<string> EnumerateFiles(
        string rootPath,
        string searchPattern);
}