using Informa.Insights.SearchApi.Models;
using Informa.Insights.SearchApi.Services;
using Informa.Insights.SearchApi.Services.Sitecore;
using Informa.Insights.SearchApi.SolrConnector;
using Serilog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Informa.Insights.SearchApi.Controllers.Implementations
{
    /// <summary>
    /// Implementation of the B2B API implementation
    /// </summary>
    public class B2BControllerImpl : IB2BControllerImpl
    {
        private readonly ContentSearch _solrContentSearch;
        private readonly ISitecoreService _sitecoreService;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="solrContentSearch"></param>
        /// <param name="sitecoreService"></param>
        public B2BControllerImpl(ContentSearch solrContentSearch, ISitecoreService sitecoreService)
        {
            _solrContentSearch = solrContentSearch;
            _sitecoreService = sitecoreService;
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
                var deletedContentIds = await GetDeletedContentIds(b2BContentQuery);

                var contentResults = await _solrContentSearch.QueryB2BContent(b2BContentQuery.StartDate,
                                               b2BContentQuery.EndDate,
                                               b2BContentQuery.Entitlements, 
                                               deletedContentIds);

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

        private async Task<List<string>> GetDeletedContentIds(B2BContentQuery b2BContentQuery)
        {
            try
            {
                var deletedContentRequest = new DeletedContentRequest()
                {
                    StartDate = b2BContentQuery.StartDate,
                    EndDate = b2BContentQuery.EndDate,
                    Site = "omdia"// I still don't know what to put here
                };

                var deletedContentResponse = await _sitecoreService.GetDeletedContent(deletedContentRequest);

                var deletedContentIds = deletedContentResponse.DeletedContent;
                return deletedContentIds;
            }
            catch (Exception ex)
            {
                Log.Error($"Failed to get the list of deleted content IDs. {ex.Message}");
                return new List<string>();
            }
        }

        private async Task<B2BContentAssetQueryResponse> LookupContentAssets(B2BContentAssetQuery b2BContentAssetQuery)
        {
            try
            {
                var entitlementCodes = b2BContentAssetQuery.Entitlements?.Select(code => code.Code).ToList();
                var contentResults = await _solrContentSearch.LookupContentAssets(b2BContentAssetQuery.ContentId, entitlementCodes);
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
