using Informa.Insights.SearchApi.Config;
using Informa.Insights.SearchApi.Controllers;
using Informa.Insights.SearchApi.Controllers.Implementations;
using Informa.Insights.SearchApi.Services;
using Informa.Insights.SearchApi.SolrConnector;
using Informa.Insights.SearchApi.SolrConnector.Models;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Serilog;
using SolrNet;
using System;
using System.IO;

namespace Informa.Insights.SearchApi.Tests
{
    public class TestBase
    {
        protected IServiceProvider ServiceProvider { get; set; }
        protected IConfigurationRoot Configuration { get; set; }
        protected AppSecrets AppSecrets { get; set; }

        #region Initialization

        protected void InitializeTest()
        {
            SetupConfiguration();
        }

        protected SearchApiController GetSearchApiController()
        {
            var solrContentSearch = ServiceProvider.GetService<ContentSearch>();
            var contentUpdater = ServiceProvider.GetService<ContentUpdater>();
            var sitecoreService = ServiceProvider.GetService<ISitecoreService>();
            var searchImpl = new SearchControllerImpl(solrContentSearch, contentUpdater);
            var lookupImpl = new LookupControllerImpl(solrContentSearch);
            var b2BImpl = new B2BControllerImpl(solrContentSearch, sitecoreService);
            var searchController = new SearchApiController(searchImpl, lookupImpl, b2BImpl);
            return searchController;
        }

        /// <summary>
        /// Initializes the Configuration and AppSecrets objects
        /// </summary>
        private void SetupConfiguration()
        {
            var environmentName = AppSecrets.GetEnvironmentName();
            // For Windows services, the default Current Directory is C:\Windows\System32
            Directory.SetCurrentDirectory(AppDomain.CurrentDomain.BaseDirectory);
            var appsettingsFile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "appsettings.json");
            var appsettingsEnvFile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, $"appsettings.{environmentName}.json");
            Log.Information("Configuration files: {appsettingsFile}, {appsettingsEnvFile}", appsettingsFile, appsettingsEnvFile);
            //Log.Information("Content of {appsettingsFile}: {content}", appsettingsFile, File.ReadAllText(appsettingsFile));
            //Log.Information("Content of {appsettingsEnvFile}: {content}", appsettingsEnvFile, File.ReadAllText(appsettingsEnvFile));

            var builder = new ConfigurationBuilder()
                .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .AddJsonFile($"appsettings.{environmentName}.json", optional: true, reloadOnChange: true)
                .AddEnvironmentVariables();

            Configuration = builder.Build();

            AppSecrets = AppSecrets.Initialize(Configuration);

            var serviceCollection = new ServiceCollection();
            serviceCollection.AddSolrNet<PublishedContent>(AppSecrets.WebSolrBaseUri);
            serviceCollection.AddSolrNet<AllContent>(AppSecrets.MasterSolrBaseUri);
            
            serviceCollection.AddSolrNet<PublishedUpdatableContent>(AppSecrets.WebSolrBaseUri);
            serviceCollection.AddSolrNet<AllUpdatableContent>(AppSecrets.MasterSolrBaseUri);
            
            serviceCollection.AddSolrNet<BasicSearchContent>(AppSecrets.MasterSolrBaseUri);
            serviceCollection.AddSolrNet<DeletedContent>(AppSecrets.MasterSolrBaseUri);

            serviceCollection.AddSolrNet<B2BIndexedContent>(AppSecrets.WebSolrBaseUri);
            serviceCollection.AddSolrNet<B2BAssetContent>(AppSecrets.WebSolrBaseUri);

            serviceCollection.AddSolrNet<LegacyLookupContent>(AppSecrets.MasterSolrBaseUri);
            serviceCollection.AddSolrNet<LookupContent>(AppSecrets.MasterSolrBaseUri);

            // Entitlements needs to query the WEB index, not MASTER
            serviceCollection.AddSolrNet<EntitlementContent>(AppSecrets.WebSolrBaseUri);

            serviceCollection.AddSingleton<ContentSearch>();
            serviceCollection.AddSingleton<ContentUpdater>();
            serviceCollection.AddSingleton<ISitecoreService, SitecoreService>();

            ServiceProvider = serviceCollection
                .BuildServiceProvider();

        }

        #endregion

    }
}
