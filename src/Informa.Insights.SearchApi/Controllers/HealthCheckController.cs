using Informa.Insights.SearchApi.Config;
using Informa.Insights.SearchApi.Services;
using Informa.Insights.SearchApi.SolrConnector;
using Microsoft.AspNetCore.Mvc;
using Serilog;
using System;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;

namespace Informa.Insights.SearchApi.Controllers
{
    /// <summary>
    /// 
    /// </summary>
    public class HealthCheckController : ControllerBase
    {
        private readonly string _solrPublishedContentUri;
        private readonly string _solrAllContentUri;
        private readonly string _solrTestUri;
        private readonly string _sitecoreServicesBaseUri;
        private readonly bool _useMockEntitlementsApi;
        private readonly ContentSearch _solrContentSearch;
        private readonly ISitecoreService _sitecoreService;

        ///
        public HealthCheckController(AppSecrets appSecrets, ContentSearch solrContentSearch, ISitecoreService sitecoreService)
        {
            _solrPublishedContentUri = appSecrets.WebSolrBaseUri;
            _solrAllContentUri = appSecrets.MasterSolrBaseUri;
            _solrTestUri = appSecrets.SolrTestUri;
            _sitecoreServicesBaseUri = appSecrets.SitecoreServicesBaseUri;
            _useMockEntitlementsApi = appSecrets.UseMockEntitlementsApi;
            _sitecoreService = sitecoreService;
            _solrContentSearch = solrContentSearch;
        }

        /// <summary>
        /// Checks if the site is healthy
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("~/HealthCheck")]
        public async Task<string> Get()
        {
            try
            {
                //var solrPingResult = await _solrContentSearch.PingAsync();
                //Log.Information($"Solr Ping Result: {solrPingResult.Item2}");
                //var healthy = solrPingResult.Item1 ? "Alive." : "Mostly Dead.";
                bool solrUrlResult = await TestSolrTestUrl();
                bool solrSearchResult = solrUrlResult && await TestSolrSearch();
                bool sitecoreServicesTestResult = await TestSitecoreServices();
                var healthy = (solrUrlResult && solrSearchResult && sitecoreServicesTestResult) ? "Alive." : "Mostly Dead.";

                var environment = AppSecrets.GetEnvironmentName();

                var healthMessage = $"{healthy}\n" +
                    $"Environment={environment}\n" +
                    //$"Solr Ping Result: {solrPingResult}\n" +
                    $"SolrTestUri={_solrTestUri}\n" +
                    $"SolrPublishedContentUri={_solrPublishedContentUri}\n" +
                    $"SolrAllContentUri={_solrAllContentUri}\n" +
                    $"Solr URL test = {solrUrlResult}\n" +
                    $"Solr Search test = {solrSearchResult}\n\n" +
                    $"Sitecore Services BaseUri={_sitecoreServicesBaseUri}\n" +
                    $"Sitecore Services test = {sitecoreServicesTestResult}\n\n" +
                    $"Use Mock Entitlements Api = {_useMockEntitlementsApi}";
            Log.Information(healthMessage);

                //var dnsCheck = await CheckUris();
                //healthMessage += "\n\n" + dnsCheck;
                //Log.Information(healthMessage);
                return healthMessage;
            }
            catch (Exception ex)
            {
                var healthMessage = $"Dead.\n" +
                    $"SolrTestUri={_solrTestUri}\n" +
                    $"SolrBaseUri={_solrPublishedContentUri}\n" +
                    $"SitecoreServicesBaseUri={_sitecoreServicesBaseUri}\n" +
                    $"{ex.Message} {ex.StackTrace}";
                Log.Error(healthMessage);
                return healthMessage;
            }
        }

        /// <summary>
        /// Checks if the site is returing mock data
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("~/AreYouLyingToMe")]
        public bool AreYouLyingToMe()
        {
            return _useMockEntitlementsApi;
        }

        //private async Task<string> CheckUris()
        //{
        //    var uris = new List<string>()
        //    {
        //        "http://internal-insdevschwda1-lb-368717646.us-east-1.elb.amazonaws.com/",
        //        "https://internal-insdevschwda1-lb-368717646.us-east-1.elb.amazonaws.com/",
        //        "http://10.135.24.25/",
        //        "https://10.135.24.25/",
        //        //"http://dev93-solr.informabi.com:8983/solr",
        //        //"https://dev93-solr.informabi.com:8983/solr",
        //        "http://dev93-solr.informabi.com:8983/solr",
        //        "https://dev93-solr.informabi.com:8983/solr"
        //    };
        //    var results = new StringBuilder();
        //    foreach (var uri in uris)
        //    {
        //        var statusCode = await GetHttpStatusCode(uri);
        //        results.Append($"{uri}: {statusCode}\n"); 
        //    }
        //    return results.ToString();
        //}

        private async Task<HttpStatusCode> GetHttpStatusCode(string uri)
        {
            try
            {
                using var httpClient = new HttpClient() { Timeout = new TimeSpan(0, 0, 2) };
                var request = new HttpRequestMessage(HttpMethod.Get, uri);
                var response = await httpClient.SendAsync(request);
                return response.StatusCode;
            }
            catch
            {
                return HttpStatusCode.NotFound;
            }
        }

        private async Task<bool> TestSolrTestUrl()
        {
            try
            {
                // Only wait 5 seconds for Solr to respond
                using var httpClient = new HttpClient() { Timeout = new TimeSpan(0, 0, 2) };
                var request = new HttpRequestMessage(HttpMethod.Get, _solrTestUri);
                var testUriResponse = await httpClient.SendAsync(request);
                return testUriResponse.StatusCode == HttpStatusCode.OK;
            }
            catch (Exception ex)
            {
                Log.Error(ex, $"Failed to connect to Solr. {ex.Message}");
                return false;
            }
        }        
        
        private async Task<bool> TestSolrSearch()
        {
            try
            {
                var searchResults = await _solrContentSearch.QueryAllContentByTitle("smart");
                return searchResults != null;
            }
            catch (Exception ex)
            {
                Log.Error(ex, $"Failed to connect to Solr. {ex.Message}");
                return false;
            }
        }

        private async Task<bool> TestSitecoreServices()
        {
            try
            {
                var result = await _sitecoreService.TestConnectivity();
                return result;
            }
            catch (Exception ex)
            {
                Log.Error(ex, $"Failed to connect to Sitecore API. {ex.Message}");
                return false;
            }
        }

    }
}
