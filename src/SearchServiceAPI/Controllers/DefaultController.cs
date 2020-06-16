using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SearchService.Config;
using SearchService.SolrConnector;
using Serilog;

namespace IT.INS.SearchServiceAPI.Controllers
{
    public class DefaultController : ControllerBase
    {
        private readonly string _solrBaseUri;
        private readonly string _solrTestUri;

        private readonly ContentSearch _solrContentSearch;

        public DefaultController(AppSecrets appSecrets, ContentSearch solrContentSearch)
        {
            _solrBaseUri = appSecrets.SolrBaseUri;
            _solrTestUri = appSecrets.SolrTestUri;
            _solrContentSearch = solrContentSearch;
        }

        [HttpGet]
        [Route("~/")]
        public async Task<string> Get()
        {
            try
            {
                bool solrConnectivityResult = await TestSolrConnectivity();
                var healthy = solrConnectivityResult ? "Alive." : "Mostly Alive.";
                var healthMessage = $"{healthy}\n" +
                    $"SolrTestUri={_solrTestUri}\n" +
                    $"SolrBaseUri={_solrBaseUri}\n" +
                    $"Solr Connectivity = {solrConnectivityResult}";
                Log.Information(healthMessage);
                return healthMessage;
            }
            catch (Exception ex)
            {
                var healthMessage = $"Dead.\n" +
                    $"SolrTestUri={_solrTestUri}\n" +
                    $"SolrBaseUri={_solrBaseUri}\n" +
                    $"{ex.Message} {ex.StackTrace}";
                Log.Error(healthMessage);
                return healthMessage;
            }
        }

        private async Task<bool> TestSolrConnectivity()
        {
            try
            {
                // Only wait 5 seconds for Solr to respond
                using var httpClient = new HttpClient() { Timeout = new TimeSpan(0, 0, 5) };
                var request = new HttpRequestMessage(HttpMethod.Get, _solrTestUri);
                var pingResponse = await httpClient.SendAsync(request);
                if (pingResponse.StatusCode == HttpStatusCode.OK)
                {
                    var searchResults = await _solrContentSearch.QueryContent("test");
                    return searchResults != null;
                }
                else
                {
                    return false;
                }

            }
            catch (Exception ex)
            {
                Log.Error(ex, $"Failed to connect to Solr. {ex.Message}");
                return false;
            }

        }
    }
}
