using Informa.Insights.SearchApi.Config;
using Informa.Insights.SearchApi.Controllers.Implementations;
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
            serviceCollection.AddSingleton<ContentSearch>();
            serviceCollection.AddSingleton<ContentUpdater>();

            ServiceProvider = serviceCollection
                .BuildServiceProvider();

        }

        #endregion

    }
}
