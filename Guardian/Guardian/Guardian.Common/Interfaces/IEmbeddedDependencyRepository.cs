using Guardian.Common.Models;

namespace Guardian.Common.Interfaces;

public interface IEmbeddedDependencyRepository
{
    Task SaveDependenciesAsync(
        long scanSessionId,
        IEnumerable<EmbeddedDependency> dependencies);

    Task<List<EmbeddedDependency>>
        GetDependenciesByScanSessionAsync(
            long scanSessionId);
}
