using Guardian.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Guardian.Common.Interfaces
{
    public interface ISoftwareRepository
    {
        Task SaveApplicationsAsync(long scanSessionId,IEnumerable<InstalledApplication> applications);

        Task<List<InstalledApplication>>GetApplicationsByScanSessionAsync(long scanSessionId);
    }
}
