using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Guardian.Common.Models
{
    public class ScanSession
    {
        public long Id { get; set; }

        public DateTime ScanStartUtc { get; set; }

        public int ApplicationsFound { get; set; }
    }
}
