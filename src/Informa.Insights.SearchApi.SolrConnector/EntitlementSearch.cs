using Informa.Insights.EntitlementsApi.Models;
using Informa.Insights.SearchApi.Models;
using Informa.Insights.SearchApi.SolrConnector.Models;
using Serilog;
using SolrNet;
using SolrNet.Commands.Parameters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Informa.Insights.SearchApi.SolrConnector
{
    public class EntitlementSearch
    {

        private readonly ISolrOperations<EntitlementContent> _solr;

        public EntitlementSearch(ISolrOperations<EntitlementContent> solr)
        {
            _solr = solr;
        }

        #region Content Query

        /// <summary>
        /// Performs a query where the content ID matches <paramref name="id"/>
        /// OR the content Title contains <paramref name="title"/>.
        /// </summary>
        /// <param name="deliverySourceId">External application identifier. Ex. "Trax"</param>
        /// <param name="entitlementCodes"></param>
        /// <returns></returns>
        public async Task<List<ExternalApplicationContent>> GetEntitledExternalApplicationContent(string deliverySourceId, List<string> entitlementCodes)
        {
            // Must search for something
            if (string.IsNullOrWhiteSpace(deliverySourceId) || entitlementCodes == null || !entitlementCodes.Any())
            {
                return new List<ExternalApplicationContent>();
            }

            try
            {
                // wrap each code in quotes to do an equals comparison
                var addOnCodes = string.Join(", ", entitlementCodes.Select(code=> $"'{code}'"));
                var trimmedAppName = deliverySourceId.Trim();
                // q=*:*&fq=addon_code_sm:('Code1', 'Code2') AND externalAppName:('Trax', ‘Forecaster’)
                var query = $"*:*&fq=addon_code_sm:({addOnCodes}) AND externalAppName:('{trimmedAppName}')";

                var solrQuery = new SolrQuery(query);
                var results = await _solr.QueryAsync(solrQuery, SolrConfig.StandardQueryOptions);
                var contentResults = results.ConvertToExternalApplicationContent(trimmedAppName);
                return contentResults;
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error querying Solr");
                throw;
            }
        }

        #endregion

    }
}
