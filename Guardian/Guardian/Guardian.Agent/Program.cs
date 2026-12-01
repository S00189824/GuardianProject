using Guardian.Agent;
using Guardian.Common.Interfaces;
using Guardian.Scanner.Comparison;
using Guardian.Scanner.Discovery;
using Guardian.Scanner.RegistryScanner;
using Guardian.Scanner.RuntimeScanners;
using Guardian.Scanner.Security;
using Guardian.Scanner.Services;
using Guardian.Storage.Database;
using Guardian.Storage.Repositories;
using Guardian.VulnerabilityFeeds.Providers;
using Guardian.VulnerabilityFeeds.Services;
using Microsoft.Extensions.Hosting;

var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddHostedService<Worker>();
builder.Services.AddTransient<ISoftwareScanner, RegistrySoftwareScanner>();
builder.Services.AddSingleton<DatabaseInitializer>();
builder.Services.AddTransient<ISoftwareRepository,SoftwareRepository>();
builder.Services.AddTransient<IScanSessionRepository,ScanSessionRepository>();
builder.Services.AddTransient<IFindingRepository,FindingRepository>();
builder.Services.AddTransient<SoftwareComparer>();
builder.Services.AddTransient<IRuntimeScanner,DotNetRuntimeScanner>();
builder.Services.AddTransient<IRuntimeScanner,JavaRuntimeScanner>();
builder.Services.AddTransient<IRuntimeRepository,RuntimeRepository>();
builder.Services.AddSingleton<IProcessRunner,ProcessRunner>();
builder.Services.AddTransient<IRuntimeScanner,PythonRuntimeScanner>();
builder.Services.AddTransient<IRuntimeScanner,PhpRuntimeScanner>();
builder.Services.AddTransient<IRuntimeScanner,EmbeddedPhpRuntimeScanner>();
builder.Services.AddSingleton<ISafeFileEnumerator,SafeFileEnumerator>();
builder.Services.AddTransient<IRuntimeScanner,OpenSslRuntimeScanner>();
builder.Services.AddSingleton<RuntimeComparer>();
builder.Services.AddSingleton<IEmbeddedDependencyRepository,EmbeddedDependencyRepository>();
builder.Services.AddSingleton<IDependencyDiscoveryService,DependencyDiscoveryService>();
builder.Services.AddSingleton<IVulnerabilityRepository,VulnerabilityRepository>();
builder.Services.AddSingleton<VulnerabilityMatcher>();
builder.Services.AddHttpClient<NvdVulnerabilityProvider>();
//builder.Services.AddSingleton<IVulnerabilityProvider,LocalJsonVulnerabilityProvider>();
builder.Services.AddSingleton<IFeedSyncStateRepository, FeedSyncStateRepository>();
builder.Services.AddSingleton<VulnerabilitySyncService>();
builder.Services.AddHttpClient();
builder.Services.AddHttpClient<NvdVulnerabilityProvider>();
builder.Services.AddSingleton<IVulnerabilityProvider,NvdVulnerabilityProvider>();


builder.Services.AddWindowsService(options =>
{
    options.ServiceName = "Guardian Agent";
});

var host = builder.Build();

using var scope =
    host.Services.CreateScope();

var databaseInitializer =
    new DatabaseInitializer();

databaseInitializer.Initialize();

Console.WriteLine("Guardian database initialised successfully.");

host.Run();
