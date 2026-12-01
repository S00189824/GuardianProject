using Guardian.Common.Interfaces;

namespace Guardian.Scanner.Services;

public class SafeFileEnumerator
    : ISafeFileEnumerator
{
    public IEnumerable<string>
        EnumerateDirectories(
            string rootPath)
    {
        if (!Directory.Exists(rootPath))
            yield break;

        IEnumerator<string>? enumerator = null;

        try
        {
            enumerator =
                Directory
                    .EnumerateDirectories(
                        rootPath)
                    .GetEnumerator();
        }
        catch
        {
            yield break;
        }

        using (enumerator)
        {
            while (true)
            {
                string? current;

                try
                {
                    if (!enumerator.MoveNext())
                        break;

                    current =
                        enumerator.Current;
                }
                catch
                {
                    continue;
                }

                yield return current;
            }
        }
    }

    public IEnumerable<string>
        EnumerateFiles(
            string rootPath,
            string searchPattern)
    {
        if (!Directory.Exists(rootPath))
            yield break;

        IEnumerator<string>? enumerator = null;

        try
        {
            enumerator =
                Directory
                    .EnumerateFiles(
                        rootPath,
                        searchPattern)
                    .GetEnumerator();
        }
        catch
        {
            yield break;
        }

        using (enumerator)
        {
            while (true)
            {
                string? current;

                try
                {
                    if (!enumerator.MoveNext())
                        break;

                    current =
                        enumerator.Current;
                }
                catch
                {
                    continue;
                }

                yield return current;
            }
        }
    }
}