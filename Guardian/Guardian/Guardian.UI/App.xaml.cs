using System.Windows;
using Guardian.Storage.Database;

namespace Guardian.UI;

public partial class App : Application
{
    protected override void OnStartup(
        StartupEventArgs e)
    {
        base.OnStartup(e);

        var databaseInitializer =
            new DatabaseInitializer();

        databaseInitializer.Initialize();
    }
}