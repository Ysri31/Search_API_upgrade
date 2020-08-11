using Informa.Insights.EntitlementsApi.Models;
using Informa.Insights.SearchApi.Models;
using Informa.Insights.SearchApi.SolrConnector.Models;
using Serilog;
using SolrNet;
using SolrNet.Commands.Parameters;
using SolrNet.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Informa.Insights.SearchApi.SolrConnector
{
    public class EntitlementSearch : IEntitlementSearch
    {

        private readonly ISolrOperations<EntitlementContent> _solr;

        public EntitlementSearch(ISolrOperations<EntitlementContent> solr)
        {
            _solr = solr;
        }

        #region Content Query

        /// <summary>
        /// Gets all the External Application Content
        /// for the <paramref name="deliverySourceId"/> app
        /// associated with <paramref name="entitlementCodes"/>.
        /// </summary>
        /// <param name="deliverySourceId">External application identifier. Ex. "Trax"</param>
        /// <param name="entitlementCodes">List of entitlement codes</param>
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
                //var addOnCodes = string.Join(", ", entitlementCodes.Select(code => $"'{code}'"));
                var trimmedAppName = deliverySourceId.Trim();
                // NOTE: This is just pseudo-code
                // q=*:*&fq=addon_code_sm:('Code1', 'Code2') AND externalAppName:('Trax', 'Forecaster')
                //var query = $"addon_code_sm:({addOnCodes}) AND externalAppName_sm:('{trimmedAppName}')";
                var query = $"{SolrFieldNames.ExternalAppNames}:({trimmedAppName})";

                var solrQuery = new SolrQuery("*:*");

                QueryOptions queryOptions = SolrConfig.FilterToAssetFamily;

                var addonQueries = string.Join(" OR ", entitlementCodes.Select(code => $"{SolrFieldNames.AddonCodes}:({code})"));
                queryOptions.FilterQueries.Add(new SolrQuery(addonQueries));

                var results = await _solr.QueryAsync(solrQuery, queryOptions);

                var contentResults = results.ConvertToExternalApplicationContent(trimmedAppName);
                return contentResults;
            }
            catch (SolrConnectionException solrEx)
            {
                Log.Error(solrEx, $"Error calling Solr. Url:{solrEx.Url}");
                throw new Exception("Error calling Solr.", solrEx);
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
