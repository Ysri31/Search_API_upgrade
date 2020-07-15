using Informa.Insights.SearchApi.Models;
using Informa.Insights.SearchApi.SolrConnector;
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
            var lookupResults = await _solrContentSearch.LookupContentByIds(lookupQuery.ContentIds);
            var response = new ContentLookupResponse()
            { 
                ContentLookupResults = lookupResults 
            };
            return response;
        }
    }
}
