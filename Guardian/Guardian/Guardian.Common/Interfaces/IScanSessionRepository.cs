using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Guardian.Common.Interfaces
{
    public interface IScanSessionRepository
    {
        Task<long> CreateScanSessionAsync();

        Task<long?> GetPreviousScanSessionAsync(long currentSessionId);

        Task UpdateApplicationsFoundAsync(long scanSessionId,int applicationsFound);
    }
}
