using Informa.Insights.SearchApi.Models;
using Informa.Insights.SearchApi.SolrConnector;
using Serilog;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Informa.Insights.SearchApi.Controllers.Implementations
{
    /// <summary>
    /// Implementation of the B2B API implementation
    /// </summary>
    public class B2BControllerImpl : IB2BControllerImpl
    {
        readonly ContentSearch _solrContentSearch;
        /// <summary>
        /// 
        /// </summary>
        /// <param name="solrContentSearch"></param>
        public B2BControllerImpl(ContentSearch solrContentSearch)
        {
            _solrContentSearch = solrContentSearch;
        }

        #region public methods

        /// <summary>
        /// Implementation of the B2B Search API endpoint
        /// </summary>
        /// <param name="b2BContentQuery"></param>
        /// <returns></returns>
        public async Task<B2BContentQueryResponse> B2BSearch(B2BContentQuery b2BContentQuery)
        {
            var response = await QueryB2BContent(b2BContentQuery);
            return response;
        }

        /// <summary>
        /// Implementation of the B2B Content Assets API endpoint
        /// </summary>
        /// <param name="b2BContentAssetQuery"></param>
        /// <returns></returns>
        public async Task<B2BContentAssetQueryResponse> B2bContentAssets(B2BContentAssetQuery b2BContentAssetQuery)
        {
            var response = await LookupContentAssets(b2BContentAssetQuery);
            return response;
        }

        #endregion

        #region private helper methods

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

        #endregion
    }
}
