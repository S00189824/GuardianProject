using Guardian.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Guardian.Common.Interfaces
{
    public interface IRuntimeRepository
    {
        Task SaveRuntimesAsync(long scanSessionId, IEnumerable<RuntimeInventory> runtimes);
        Task<List<RuntimeInventory>>GetRuntimesByScanSessionAsync(long scanSessionId);
    }
}
