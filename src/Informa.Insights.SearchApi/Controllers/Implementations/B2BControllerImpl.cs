using Informa.Insights.SearchApi.Models;
using Informa.Insights.SearchApi.SolrConnector;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Informa.Insights.SearchApi.Controllers.Implementations
{
    internal class B2BControllerImpl
    {
        readonly ContentSearch _solrContentSearch;
        public B2BControllerImpl(ContentSearch solrContentSearch)
        {
            _solrContentSearch = solrContentSearch;
        }
        public async Task<B2BContentQueryResponse> B2BSearch(B2BContentQuery b2BContentQuery)
        {
            var response = await QueryB2BContent(b2BContentQuery);
            return response;
        }
        private async Task<B2BContentQueryResponse> QueryB2BContent(B2BContentQuery b2BContentQuery)
        {
            var contentResults = await _solrContentSearch.QueryB2BContent(b2BContentQuery.StartDate, 
                                           b2BContentQuery.EndDate, 
                                           b2BContentQuery.Entitlements);
            var response = new B2BContentQueryResponse()
            {
                B2bContentResults = contentResults
            };
            return response;
        }
    }
}
