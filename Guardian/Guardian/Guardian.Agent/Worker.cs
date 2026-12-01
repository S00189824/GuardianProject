using Guardian.Common.Extensions;
using Guardian.Common.Interfaces;
using Guardian.Common.Models;
using Guardian.Scanner.Comparison;
using Guardian.Scanner.Security;
using Guardian.Storage.Repositories;
using Guardian.VulnerabilityFeeds.Providers;
using Guardian.VulnerabilityFeeds.Services;
using System.Collections.Generic;


namespace Guardian.Agent
{
    public class Worker : BackgroundService
    {
        private readonly ILogger<Worker> _logger;
        private readonly ISoftwareScanner _softwareScanner;
        private readonly ISoftwareRepository _repository;
        private readonly IScanSessionRepository _scanSessionRepository;
        private readonly IFindingRepository _findingRepository;
        private readonly SoftwareComparer _softwareComparer;
        private readonly RuntimeComparer _runtimeComparer;
        private readonly IEnumerable<IRuntimeScanner>_runtimeScanners;
        private readonly IRuntimeRepository _runtimeRepository;
        private readonly IDependencyDiscoveryService _dependencyDiscoveryService;
        private readonly IEmbeddedDependencyRepository _embeddedDependencyRepository;
        private readonly IVulnerabilityRepository _vulnerabilityRepository;
        private readonly VulnerabilityMatcher _vulnerabilityMatcher;
        private readonly VulnerabilitySyncService _vulnerabilitySyncService;
        private readonly IVulnerabilityProvider _vulnerabilityProvider;

        public Worker(
    ILogger<Worker> logger,
    ISoftwareScanner softwareScanner,
    ISoftwareRepository repository,
    IScanSessionRepository scanSessionRepository,
    IFindingRepository findingRepository,
    SoftwareComparer softwareComparer,
    RuntimeComparer runtimeComparer,
    IEnumerable<IRuntimeScanner> runtimeScanners,
    IRuntimeRepository runtimeRepository,
    IDependencyDiscoveryService dependencyDiscoveryService,
    IEmbeddedDependencyRepository embeddedDependencyRepository,
    IVulnerabilityRepository vulnerabilityRepository,
    VulnerabilityMatcher vulnerabilityMatcher,
    VulnerabilitySyncService vulnerabilitySyncService,
    IVulnerabilityProvider vulnerabilityProvider)
        {
            _logger = logger;
            _softwareScanner = softwareScanner;
            _repository = repository;
            _scanSessionRepository = scanSessionRepository;
            _findingRepository = findingRepository;
            _softwareComparer = softwareComparer;
            _runtimeComparer = runtimeComparer;
            _runtimeScanners = runtimeScanners;
            _runtimeRepository = runtimeRepository;
            _dependencyDiscoveryService = dependencyDiscoveryService;
            _embeddedDependencyRepository = embeddedDependencyRepository;
            _vulnerabilityRepository = vulnerabilityRepository;
            _vulnerabilityMatcher = vulnerabilityMatcher;
            _vulnerabilitySyncService = vulnerabilitySyncService;
            _vulnerabilityProvider = vulnerabilityProvider;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation(
                "Guardian Agent Started");

            try
            {
                var sessionId =
                    await _scanSessionRepository
                        .CreateScanSessionAsync();

                _logger.LogInformation(
                    "Created Scan Session {Id}",
                    sessionId);

                // ----------------------------------------------------
                // SOFTWARE INVENTORY
                // ----------------------------------------------------

                var applications =
                    await _softwareScanner.ScanAsync();

                await _repository.SaveApplicationsAsync(
                    sessionId,
                    applications);

                await _scanSessionRepository
                    .UpdateApplicationsFoundAsync(
                        sessionId,
                        applications.Count);

                var previousSessionId =
                    await _scanSessionRepository
                        .GetPreviousScanSessionAsync(
                            sessionId);

                if (previousSessionId != null)
                {
                    var previousApplications =
                        await _repository
                            .GetApplicationsByScanSessionAsync(
                                previousSessionId.Value);

                    var findings =
                        _softwareComparer.Compare(
                            sessionId,
                            previousApplications,
                            applications);

                    foreach (var finding in findings)
                    {
                        _logger.LogInformation(
                            "Finding: {Type} - {Description}",
                            finding.FindingType,
                            finding.Description);

                    }
                    await SaveFindingsAsync(findings);

                    _logger.LogInformation(
                        "Generated {Count} software findings",
                        findings.Count);
                }

                _logger.LogInformation(
                    "Found {Count} applications",
                    applications.Count);

                // ----------------------------------------------------
                // RUNTIME INVENTORY
                // ----------------------------------------------------

                var currentRuntimes =
                    new List<RuntimeInventory>();

                foreach (var scanner in _runtimeScanners)
                {
                    _logger.LogInformation(
                        "Running runtime scanner {Scanner}",
                        scanner.GetType().Name);

                    var runtimes =
                        await scanner.ScanAsync();

                    _logger.LogInformation(
                        "{Scanner} found {Count} runtimes",
                        scanner.GetType().Name,
                        runtimes.Count);

                    currentRuntimes.AddRange(
                        runtimes);

                    await _runtimeRepository
                        .SaveRuntimesAsync(
                            sessionId,
                            runtimes);
                }

                // ----------------------------------------------------
                // RUNTIME COMPARISON
                // ----------------------------------------------------

                if (previousSessionId != null)
                {
                    var previousRuntimes =
                        await _runtimeRepository
                            .GetRuntimesByScanSessionAsync(
                                previousSessionId.Value);

                    var runtimeFindings =
                        _runtimeComparer.Compare(
                            sessionId,
                            previousRuntimes,
                            currentRuntimes);

                    foreach (var finding in runtimeFindings)
                    {
                        _logger.LogInformation(
                            "Runtime Finding: {Type} - {Description}",
                            finding.FindingType,
                            finding.Description);

                    }
                    await SaveFindingsAsync(runtimeFindings);

                    _logger.LogInformation(
                        "Generated {Count} runtime findings",
                        runtimeFindings.Count);
                }

                // ----------------------------------------------------
                // DEPENDENCY DISCOVERY
                // ----------------------------------------------------

                var dependencies =
                    _dependencyDiscoveryService
                        .Discover(currentRuntimes);


                await _embeddedDependencyRepository
                    .SaveDependenciesAsync(
                        sessionId,
                        dependencies);

                _logger.LogInformation(
                    "Discovered {Count} embedded dependencies",
                    dependencies.Count);

                var dependencyGroups = dependencies.GroupBy(d => d.ParentApplication);

                foreach (var group in dependencyGroups)
                {
                    _logger.LogInformation(
                        "Application: {Application}",
                        group.Key);

                    foreach (var dependency in group)
                    {
                        _logger.LogInformation(
                            "    -> Product={Product} Version={Version} File={File}",
                            dependency.DependencyType,
                            dependency.Version,
                            dependency.Name);
                    }
                }

                // ----------------------------------------------------
                // UNIQUE DEPENDENCY TARGETS
                // ----------------------------------------------------

                var targets =
                    dependencies
                        .Where(d =>
                            !string.IsNullOrWhiteSpace(
                                d.DependencyType))
                        .Select(d => new
                        {
                            Product =
                                d.DependencyType,

                            Version =
                                d.Version
                        })
                        .Distinct()
                        .ToList();

                _logger.LogInformation(
                    "Unique dependency targets detected: {Count}",
                    targets.Count);

                foreach (var target in targets)
                {
                    _logger.LogInformation(
                        "Target: {Product} {Version}",
                        target.Product,
                        target.Version);
                }

                // ----------------------------------------------------
                // TARGETED NVD ACQUISITION
                // ----------------------------------------------------

                var discoveredVulnerabilities =
                    new List<Vulnerability>();

                foreach (var target in targets)
                {
                    try
                    {
                        _logger.LogInformation(
                            "Querying NVD for {Product} {Version}",
                            target.Product,
                            target.Version);

                        var productVulnerabilities =
                            await _vulnerabilityProvider
                                .GetVulnerabilitiesForProductVersionAsync(
                                    target.Product,
                                    target.Version,
                                    stoppingToken);

                        _logger.LogInformation(
                            "{Product} {Version} returned {Count} vulnerabilities",
                            target.Product,
                            target.Version,
                            productVulnerabilities.Count);

                        foreach (var vulnerability in
                                 productVulnerabilities.Take(5))
                        {
                            _logger.LogInformation(
                                "Candidate: {Product} {Version} -> {Cve}",
                                vulnerability.Product,
                                vulnerability.Version,
                                vulnerability.CveId);
                        }

                        discoveredVulnerabilities.AddRange(
                            productVulnerabilities);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogWarning(
                            ex,
                            "Failed querying NVD for {Product} {Version}",
                            target.Product,
                            target.Version);
                    }
                }

                _logger.LogInformation(
                    "Retrieved {Count} targeted vulnerabilities",
                    discoveredVulnerabilities.Count);

                await _vulnerabilityRepository
                    .SaveAsync(
                        discoveredVulnerabilities);

                // ----------------------------------------------------
                // VULNERABILITY MATCHING
                // ----------------------------------------------------

                var vulnerabilityFindings =
                    _vulnerabilityMatcher.Match(
                        sessionId,
                        dependencies,
                        discoveredVulnerabilities);



                foreach (var finding in vulnerabilityFindings)
                {
                    _logger.LogInformation(
                        "Vulnerability Finding: {Description}",
                        finding.Description);

                }
                await SaveFindingsAsync(vulnerabilityFindings);

                _logger.LogInformation(
                    "Generated {Count} vulnerability findings",
                    vulnerabilityFindings.Count);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Guardian scan failed");
            }

            while (!stoppingToken.IsCancellationRequested)
            {
                await Task.Delay(
                    TimeSpan.FromMinutes(5),
                    stoppingToken);
            }


        }

        private async Task SaveFindingsAsync(IEnumerable<Finding> findings)
        {
            var uniqueFindings =
                findings
                    .RemoveDuplicates();

            foreach (var finding in uniqueFindings)
            {
                await _findingRepository
                    .AddFindingAsync(finding);
            }

            _logger.LogInformation(
                "Saved {Count} unique findings",
                uniqueFindings.Count);
        }
    }
}