using Informa.Insights.SearchApi.Models;
using Informa.Insights.SearchApi.SolrConnector;
using Serilog;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Informa.Insights.SearchApi.Controllers.Implementations
{
    internal class LookupControllerImpl
    {
        readonly ContentSearch _solrContentSearch;

        internal LookupControllerImpl(ContentSearch solrContentSearch)
        {
            _solrContentSearch = solrContentSearch;
        }

        public async Task<ContentLookupResponse> Lookup(ContentLookupQuery lookupQuery)
        {
            var response = await LookupContent(lookupQuery);
            return response;
        }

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
    }
}
