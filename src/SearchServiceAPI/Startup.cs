using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using IT.Common.AWS.Serilog;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using SearchService.Config;
using SearchService.SolrConnector;
using SearchService.SolrConnector.Models;
using Serilog;
using SolrNet;

namespace SearchServiceAPI
{
    public class Startup
    {
        private IConfiguration Configuration { get; }
        private AppSecrets AppSecrets { get; set; }


        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
            AppSecrets = AppSecrets.Initialize(Configuration);

            SetupLogging();
            Log.Information("Starting Search Service API");
        }

        // This method gets called by the runtime. Use this method to add services to the container.
        // For more information on how to configure your application, visit https://go.microsoft.com/fwlink/?LinkID=398940
        public void ConfigureServices(IServiceCollection services)
        {
            services.AddAntiforgery();
            services.AddSingleton(AppSecrets);
            //services.AddSolrNet(AppSecrets.SolrBaseUri);
            services.AddSolrNet<IndexedContent>(AppSecrets.SolrBaseUri);
            services.AddScoped<ContentSearch>();
            services.AddControllers();
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }

            app.UseRouting();

            app.UseEndpoints(endpoints =>
            {
                endpoints
                .MapDefaultControllerRoute();
            });
        }

        /// <summary>
        /// Setup logging AFTER Configuration and AppSecrets have been setup
        /// </summary>
        /// <param name="env"></param>
        private void SetupLogging()
        {
            var appSecrets = AppSecrets.Instance;
            string logGroupName = appSecrets.CloudWatchLogSettings.LogGroupName;
            string logStreamPrefix = $"{appSecrets.CloudWatchLogSettings.LogStreamPrefix}{appSecrets.EnvironmentName}";
            string region = appSecrets.CloudWatchLogSettings.Region;
            Log.Logger = new LoggerConfiguration()
                .ReadFrom.Configuration(Configuration)
                .AddInformaAWSSerilog(logGroupName, logStreamPrefix, region)
                .WriteTo.Console()
                .CreateLogger().ForContext<Program>();
        }

    }
}
