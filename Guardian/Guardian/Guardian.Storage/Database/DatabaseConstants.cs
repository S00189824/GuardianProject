using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Guardian.Storage.Database
{
    public static class DatabaseConstants
    {
        public static readonly string DatabaseDirectory =
        Path.Combine(
            Environment.GetFolderPath(
                Environment.SpecialFolder.LocalApplicationData),
            "Guardian");

        public static readonly string DatabaseFile =
            Path.Combine(
                DatabaseDirectory,
                "guardian.db");
        public const string InstalledApplicationsTableName = "InstalledApplications";
    }
}
