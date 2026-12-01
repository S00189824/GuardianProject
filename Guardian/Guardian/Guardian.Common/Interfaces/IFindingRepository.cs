using Guardian.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Guardian.Common.Interfaces
{
    public interface IFindingRepository
    {
        Task AddFindingAsync(Finding finding);
    }
}
