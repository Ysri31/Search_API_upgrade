using Informa.Insights.SearchApi.Models;
using Informa.Insights.SearchApi.SolrConnector;
using Microsoft.AspNetCore.Mvc;
using Serilog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Informa.Insights.SearchApi.Controllers.Implementations
{
    /// <summary>
    /// Implementation of the Search API
    /// </summary>
    public class SearchControllerImpl : ISearchControllerImpl
    {
        readonly ContentSearch _solrContentSearch;
        readonly ContentUpdater _contentUpdater;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="solrContentSearch"></param>
        /// <param name="contentUpdater"></param>
        public SearchControllerImpl(ContentSearch solrContentSearch, ContentUpdater contentUpdater)
        {
            _solrContentSearch = solrContentSearch;
            _contentUpdater = contentUpdater;
        }

        #region Public methods

        /// <summary>
        /// Implementation of the /search endpoint
        /// </summary>
        /// <param name="contentQuery"></param>
        /// <returns></returns>
        public async Task<ContentQueryResponse> Search(ContentQuery contentQuery)
        {
            //var response = await SearchSolr(contentQuery.SearchQuery);
            var response = IsContentIdQuery(contentQuery.SearchQuery)
                            ? await SearchSolrByContentId(contentQuery.SearchQuery)
                            : await SearchSolrByTitle(contentQuery.SearchQuery);
            return response;
        }

        /// <summary>
        /// Implementation of the /updateContent endpoint
        /// </summary>
        /// <param name="contentUpdates"></param>
        /// <returns></returns>
        public async Task<ContentUpdatesResponse> UpdateContents(List<ContentUpdate> contentUpdates)
        {
            try
            {
                var results = new List<ContentUpdateResult>();
                foreach (var update in contentUpdates)
                {
                    var contentUpdateResult = await UpdateSolrContentProductCodesAndAddOnCodes(update);
                    results.Add(contentUpdateResult);
                }

                var response = new ContentUpdatesResponse()
                {
                    ContentUpdateResults = results
                };
                return response;
            }
            catch (Exception ex)
            {
                Log.Error(ex, $"Error updating content. {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Implementation of the /updateContent endpoint
        /// </summary>
        /// <param name="contentUpdate"></param>
        /// <returns></returns>
        public async Task<ContentUpdateResponse> UpdateContent(ContentUpdate contentUpdate)
        {
            try
            {
                var contentUpdateResult = await UpdateSolrContentProductCodesAndAddOnCodes(contentUpdate);

                var response = new ContentUpdateResponse()
                {
                    ContentUpdateResult = contentUpdateResult
                };
                return response;
            }
            catch (Exception ex)
            {
                Log.Error(ex, $"Error updating content. {ex.Message}");
                throw;
            }
        }


        #endregion

        #region private helper methods

        /// <summary>
        /// Search both the Content ID and Title
        /// </summary>
        /// <param name="searchQuery"></param>
        /// <returns></returns>
        [Obsolete("Use SearchSolrByContentId or SearchSolrByTitle", true)]
        private async Task<ContentQueryResponse> SearchSolr(string searchQuery)
        {
            try
            {
                var searchResults = await _solrContentSearch.QueryAllContent(searchQuery);
                var response = ContentQueryResponse.SuccessfulResponse(searchResults);
                return response;
            }
            catch (Exception ex)
            {
                Log.Error(ex, $"Error querying Solr for Content. {ex.Message}");
                var exResponse = ContentQueryResponse.UnsuccessfulResponse("500", ex.Message);
                return exResponse;
            }
        }

        /// <summary>
        /// Search for an exact match on ContentID
        /// </summary>
        /// <param name="searchContentId"></param>
        /// <returns></returns>
        private async Task<ContentQueryResponse> SearchSolrByContentId(string searchContentId)
        {
            try
            {
                var searchResults = await _solrContentSearch.QueryAllContentById(searchContentId);
                var response = ContentQueryResponse.SuccessfulResponse(searchResults);

                return response;
            }
            catch (Exception ex)
            {
                Log.Error(ex, $"Error querying Solr by Content ID. {ex.Message}");
                var exResponse = ContentQueryResponse.UnsuccessfulResponse("500", ex.Message);
                return exResponse;
            }
        }

        /// <summary>
        /// Search the Title
        /// </summary>
        /// <param name="title"></param>
        /// <returns></returns>
        private async Task<ContentQueryResponse> SearchSolrByTitle(string title)
        {
            try
            {
                var searchResults = await _solrContentSearch.QueryAllContentByTitle(title);
                var response = ContentQueryResponse.SuccessfulResponse(searchResults);

                return response;
            }
            catch (Exception ex)
            {
                Log.Error(ex, $"Error querying Solr by Content Title. {ex.Message}");
                var exResponse = ContentQueryResponse.UnsuccessfulResponse("500", ex.Message);
                return exResponse;
            }
        }

        /// <param name="searchQuery"></param>
        /// <returns></returns>
        private bool IsContentIdQuery(string searchQuery)
        {
            if (string.IsNullOrEmpty(searchQuery))
            {
                return false;
            }
            //If the formate of ContentIDs will change, this Regular Expression will need to be revised.
            const string contentIDRegex = @"^[A-Za-z]{2}[0-9]{6,}";
            if (Regex.IsMatch(searchQuery, contentIDRegex))
            {
                return true;
            }
            return false;
        }

        private async Task<ContentUpdateResult> UpdateSolrContentProductCodesAndAddOnCodes(ContentUpdate update)
        {
            var contentId = update.ContentId;
            var productCodes = update.ProductCodes ?? new List<string>();
            var addOnCodes = update.AddOnCodes ?? new List<string>();

            var solrResult = await _contentUpdater.UpdateContentProductCodesAndAddOnCodes(contentId, productCodes, addOnCodes);

            var result = new ContentUpdateResult()
            {
                ContentId = solrResult.ContentId,
                Exists = solrResult.Exists,
                Updated = solrResult.Updated
            };
            Log.Debug($"Request={update.ToJson()}, Result:{result.ToJson()}");
            return result;
        }

        #endregion
    }
}
