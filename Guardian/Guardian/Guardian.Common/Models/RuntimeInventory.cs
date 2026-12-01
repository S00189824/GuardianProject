using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Guardian.Common.Models
{
    public class RuntimeInventory
    {
        public string RunTimeType { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Version { get; set; } = string.Empty;
        public string path { get; set; } = string.Empty;
        public DateTime ScanDate { get; set; }
        public string Identity =>$"{RunTimeType}|{Name}|{path}";
    }
}
