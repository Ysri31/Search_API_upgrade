using Informa.Insights.SearchApi.Models;
using Informa.Insights.SearchApi.SolrConnector;
using Serilog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Informa.Insights.SearchApi.Controllers.Implementations
{
    /// <summary>
    /// Implementation of the Lookup API
    /// </summary>
    public class LookupControllerImpl : ILookupControllerImpl
    {
        readonly ContentSearch _solrContentSearch;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="solrContentSearch"></param>
        public LookupControllerImpl(ContentSearch solrContentSearch)
        {
            _solrContentSearch = solrContentSearch;
        }

        #region Public methods

        /// <summary>
        /// Implementation of the Lookup API endpoint
        /// </summary>
        /// <param name="lookupQuery"></param>
        /// <returns></returns>
        public async Task<ContentLookupResponse> Lookup(ContentLookupQuery lookupQuery)
        {
            var response = await LookupContent(lookupQuery);
            return response;
        }

        /// <summary>
        /// Implementation of the Lookup Legacy Content API endpoint
        /// </summary>
        /// <param name="legacyContentId"></param>
        /// <returns></returns>
        public async Task<LegacyContentLookupResponse> LookupLegacyContentId(string legacyContentId)
        {
            if (string.IsNullOrEmpty(legacyContentId))
            {
                return null;
            }
            var lookupQuery = new LegacyContentLookupQuery()
            {
                LegacyContentIds = new List<string>() { legacyContentId }
            };

            var response = await LookupLegacyContent(lookupQuery);
            return response;
        }

        /// <summary>
        /// Implementation of the Lookup Legacy Content IDs API endpoint
        /// </summary>
        /// <param name="lookupQuery"></param>
        /// <returns></returns>
        public async Task<LegacyContentLookupResponse> LookupLegacyContentIds(LegacyContentLookupQuery lookupQuery)
        {
            var response = await LookupLegacyContent(lookupQuery);
            return response;
        }
        #endregion

        #region Private helper methods

        private async Task<ContentLookupResponse> LookupContent(ContentLookupQuery lookupQuery)
        {
            try
            {
                var lookupResults = await _solrContentSearch.LookupContentByIds(lookupQuery.ContentIds);
                var response = ContentLookupResponse.SuccessfulResponse(lookupResults);
                return response;
            }
            catch (Exception ex)
            {
                Log.Error(ex, $"Error Looking up Content in Solr. {ex.Message}");
                var exResponse = ContentLookupResponse.UnsuccessfulResponse("500", ex.Message);
                return exResponse;
            }
        }

        private async Task<LegacyContentLookupResponse> LookupLegacyContent(LegacyContentLookupQuery lookupQuery)
        {
            try
            {
                var lookupResults = await _solrContentSearch.LookupContentByLegacyIds(lookupQuery.LegacyContentIds);
                var response = LegacyContentLookupResponse.SuccessfulResponse(lookupResults);
                return response;
            }
            catch (Exception ex)
            {
                Log.Error(ex, $"Error Looking up Content in Solr. {ex.Message}");
                var exResponse = LegacyContentLookupResponse.UnsuccessfulResponse("500", ex.Message);
                return exResponse;
            }
        }

        #endregion

    }
}
