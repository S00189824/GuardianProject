using Guardian.Common.Models;

namespace Guardian.Common.Interfaces;

public interface IDependencyDiscoveryService
{
    List<EmbeddedDependency> Discover(
        IEnumerable<RuntimeInventory> runtimes);
}