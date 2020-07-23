using Informa.Insights.SearchApi.Models;
using Informa.Insights.SearchApi.SolrConnector;
using Serilog;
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
            try
            {
                var contentResults = await _solrContentSearch.QueryB2BContent(b2BContentQuery.StartDate,
                                               b2BContentQuery.EndDate,
                                               b2BContentQuery.Entitlements);
                var response = B2BContentQueryResponse.SuccessfulResponse(contentResults);
                return response;
            }
            catch (Exception ex)
            {
                Log.Error(ex, $"Error querying B2B Content. {ex.Message}");
                var exResponse = B2BContentQueryResponse.UnsuccessfulResponse("500", ex.Message);
                return exResponse;
            }

        }

        public async Task<B2BContentAssetQueryResponse> B2bContentAssets(B2BContentAssetQuery b2BContentAssetQuery)
        {
            var response = await LookupContentAssets(b2BContentAssetQuery);
            return response;
        }

        private async Task<B2BContentAssetQueryResponse> LookupContentAssets(B2BContentAssetQuery b2BContentAssetQuery)
        {
            try
            {
                var contentResults = await _solrContentSearch.LookupContentAssets(b2BContentAssetQuery.ContentId);
                var response = B2BContentAssetQueryResponse.SuccessfulResponse(contentResults);
                return response;
            }
            catch (Exception ex)
            {
                Log.Error(ex, $"Error querying B2B Content. {ex.Message}");
                var exResponse = B2BContentAssetQueryResponse.UnsuccessfulResponse("500", ex.Message);
                return exResponse;
            }

        }
    }
}
