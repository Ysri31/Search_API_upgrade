using Informa.Insights.SearchApi.Models;
using Informa.Insights.SearchApi.SolrConnector.Config;
using Informa.Insights.SearchApi.SolrConnector.Models;
using Serilog;
using SolrNet;
using SolrNet.Commands;
using SolrNet.Commands.Parameters;
using SolrNet.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Informa.Insights.SearchApi.SolrConnector
{
    public class ContentSearch
    {
        private readonly ISolrOperations<B2BIndexedContent> _solrPublishedContent_B2B;
        private readonly ISolrOperations<DeletedContent> _solrAllContent_Deleted;
        private readonly ISolrOperations<BasicSearchContent> _solrAllContent_BasicSearch;
        private readonly ISolrOperations<LegacyLookupContent> _solrAllContent_LegacyLookup;
        private readonly ISolrOperations<LookupContent> _solrAllContent_Lookup;
        private readonly ISolrOperations<B2BAssetContent> _solrAllContent_B2BAssets;
        private readonly string _baseOmdiaUrl;
        private readonly string _ignoreAddOnCodes;

        public ContentSearch(ISolrOperations<LegacyLookupContent> solrAllContent_LegacyLookup,
            ISolrOperations<LookupContent> solrAllContent_Lookup,
            ISolrOperations<B2BIndexedContent> solrPublishedContent_B2B,
            ISolrOperations<B2BAssetContent> solrAllContent_B2BAssets,
            ISolrOperations<BasicSearchContent> solrAllContent_BasicSearch,
            ISolrOperations<DeletedContent> solrAllContent_Deleted, SolrConnectorConfig config)
        {
            _solrAllContent_LegacyLookup = solrAllContent_LegacyLookup;
            _solrAllContent_Lookup = solrAllContent_Lookup;
            _solrPublishedContent_B2B = solrPublishedContent_B2B;
            _solrAllContent_B2BAssets = solrAllContent_B2BAssets;
            _solrAllContent_BasicSearch = solrAllContent_BasicSearch;
            _solrAllContent_Deleted = solrAllContent_Deleted;
            _baseOmdiaUrl = config.BaseOmdiaUrl;
            _ignoreAddOnCodes = config.IgnoreAddOnCodes;
        }


        #region Ping

        public async Task<Tuple<bool, string>> PingAsync()
        {
            try
            {
                var response = await _solrAllContent_BasicSearch.PingAsync();
                if (response.Status == 0)
                {
                    return new Tuple<bool, string>(true, $"OK QTime={response.QTime} ms");
                }
                else
                {
                    return new Tuple<bool, string>(false, $"Not OK QTime={response.QTime} ms");
                }
            }
            catch (Exception ex)
            {
                return new Tuple<bool, string>(false, $"Really Not OK. {ex.Message}");
            }
        }

        #endregion

        #region Content Query

        /// <summary>
        /// Performs a query where the content ID matches <paramref name="id"/>
        /// OR the content Title contains <paramref name="title"/>.
        /// </summary>
        /// <param name="searchQuery"></param>
        /// <returns></returns>
        [Obsolete("Use QueryAllContentById or QueryAllContentByTitle instead", true)]
        public async Task<List<ContentResult>> QueryAllContent(string searchQuery)
        {
            // Must search for something
            if (string.IsNullOrWhiteSpace(searchQuery))
            {
                return new List<ContentResult>();
            }

            try
            {
                var trimmedQuery = searchQuery.Trim();
                var query = $"{SolrFieldNames.ContentId}:{trimmedQuery} OR {SolrFieldNames.Title}:(*{trimmedQuery}*)";
                var contentResults = await QuerySolrForAllContentResults(query);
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

        /// <summary>
        /// Performs a query where the content ID matches <paramref name="id"/>.
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<List<ContentResult>> QueryAllContentById(string id)
        {
            // Must search for something
            if (string.IsNullOrWhiteSpace(id))
            {
                return new List<ContentResult>();
            }

            try
            {
                var trimmedQuery = id.Trim();
                var q = new SolrQueryByField(SolrFieldNames.ContentId, trimmedQuery);
                var results = await _solrAllContent_BasicSearch.QueryAsync(q, SolrConfig.BasicSearchQueryOptions);
                LogSolrResults(results);
                var contentResults = results.ConvertToContentResults();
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

        /// <summary>
        /// Performs a search where the content Title contains <paramref name="title"/>.
        /// </summary>
        /// <param name="title"></param>
        /// <returns></returns>
        public async Task<List<ContentResult>> QueryAllContentByTitle(string title)
        {
            // Must search for something
            if (string.IsNullOrWhiteSpace(title))
            {
                return new List<ContentResult>();
            }

            try
            {
                var trimmedQuery = title.Trim();
                var query = $"{SolrFieldNames.Title}:(*{trimmedQuery}*)";
                var contentResults = await QuerySolrForAllContentResults(query);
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

        ///// <summary>
        ///// Sends the <paramref name="query"/> to Solr,
        ///// filters to only return Asset Families,
        ///// and converts to <see cref="ContentResult"/>.
        ///// </summary>
        ///// <param name="query"></param>
        ///// <returns></returns>
        //private async Task<List<ContentResult>> QuerySolrForPublishedContentResults(string query)
        //{
        //    var solrQuery = new SolrQuery(query);
        //    // Only looking for Asset Families - use filter query on template name
        //    var results = await _solrPublishedContent.QueryAsync(solrQuery, SolrConfig.FilterToAssetFamily);
        //    var contentResults = results.ConvertToContentResults();
        //    return contentResults;
        //}

        /// <summary>
        /// Sends the <paramref name="query"/> to Solr,
        /// filters to only return Asset Families,
        /// and converts to <see cref="ContentResult"/>.
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        private async Task<List<ContentResult>> QuerySolrForAllContentResults(string query)
        {
            var solrQuery = new SolrQuery(query);
            // Only looking for Asset Families - use filter query on template name
            var results = await _solrAllContent_BasicSearch.QueryAsync(solrQuery, SolrConfig.BasicSearchQueryOptions);
            LogSolrResults(results);
            var contentResults = results.ConvertToContentResults();
            return contentResults;
        }

        #endregion


        #region Content Lookup

        /// <summary>
        /// Finds all content in the MASTER index that has a matching Content ID
        /// </summary>
        /// <param name="contentIds"></param>
        /// <returns></returns>
        public async Task<List<ContentLookupResult>> LookupContentByIds(List<string> contentIds)
        {
            // Must search for something
            if (contentIds == null)
            {
                return new List<ContentLookupResult>();
            }

            // clean up the input
            var trimmedContentIds = contentIds?.Select(s => s.Trim()).Where(s => !string.IsNullOrEmpty(s));
            if (!trimmedContentIds.Any())
            {
                return new List<ContentLookupResult>();
            }

            try
            {
                // OLD was
                // article_number_t:"OM123456" OR article_number_t:"OM222222"
                // NEW is
                // article_number_t:("OM123456" "OM222222")
                // because Solr will OR between
                var queryList = trimmedContentIds.Select(id => $"\"{id}\"");
                var joinedList = string.Join(" ", queryList);
                var query = $"{SolrFieldNames.ContentId}:({joinedList})";

                var solrQuery = new SolrQuery(query);
                var results = await _solrAllContent_Lookup.QueryAsync(solrQuery, SolrConfig.ContentLookupQueryOptions);
                LogSolrResults(results);
                var contentResults = results.ConvertToContentLookupResults();
                AddMissingContentIds(contentResults, trimmedContentIds);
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

        /// <summary>
        /// Any Content ID in <paramref name="contentIds"/>
        /// that does not already exist in <paramref name="contentResults"/>
        /// will be added with Exists = false.
        /// </summary>
        /// <param name="contentResults"></param>
        /// <param name="contentIds"></param>
        private void AddMissingContentIds(List<ContentLookupResult> contentResults, IEnumerable<string> contentIds)
        {
            // extract the found ContentIds
            var foundIds = contentResults.Select(a => a.ContentId).Distinct().ToList();

            foreach (var contentId in contentIds)
            {
                if (!foundIds.Contains(contentId))
                {
                    contentResults.Add(new ContentLookupResult()
                    {
                        ContentId = contentId,
                        Title = string.Empty,
                        Exists = false
                    });
                    foundIds.Add(contentId); // Just in case someone asked for the same id twice, note that we've added it already
                }
            }
        }

        /// <summary>
        /// Finds all content in the MASTER index that has a matching Legacy Content ID
        /// </summary>
        /// <param name="legacyContentIds"></param>
        /// <returns></returns>
        public async Task<List<LegacyContentLookupResult>> LookupContentByLegacyIds(List<string> legacyContentIds)
        {
            if (legacyContentIds == null || !legacyContentIds.Any())
            {
                return new List<LegacyContentLookupResult>();
            }

            try
            {
                var trimmedLegacyContentIds = legacyContentIds.Select(id => id.Trim()).Distinct();
                // OLD was
                // escenic_id_t:"CES003-000727" OR escenic_id_t:"CES003-000714"
                // NEW is
                // escenic_id_t:("CES003-000727" "CES003-000714")
                // because Solr will OR between

                var queryList = trimmedLegacyContentIds.Select(id => $"\"{id}\"");
                var joinedList = string.Join(" ", queryList);
                var query = $"{SolrFieldNames.LegacyContentId}:({joinedList})";
                var solrQuery = new SolrQuery(query);
                // Always look for Legacy ID in the Master index
                var results = await _solrAllContent_LegacyLookup.QueryAsync(solrQuery, SolrConfig.LegacyContentLookupQueryOptions);
                LogSolrResults(results);
                var legacyContentResults = results.ConvertToLegacyContentLookupResults();
                AddMissingLegacyContentIds(legacyContentResults, trimmedLegacyContentIds);
                return legacyContentResults;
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

        /// <summary>
        /// Any Content ID in <paramref name="legacyContentIds"/>
        /// that does not already exist in <paramref name="legacyContentResults"/>
        /// will be added with Exists = false.
        /// </summary>
        /// <param name="legacyContentResults"></param>
        /// <param name="legacyContentIds"></param>
        private void AddMissingLegacyContentIds(List<LegacyContentLookupResult> legacyContentResults, IEnumerable<string> legacyContentIds)
        {
            // extract the found ContentIds
            var foundIds = legacyContentResults.Select(a => a.LegacyContentId).Distinct().ToList();

            foreach (var contentId in legacyContentIds)
            {
                if (!foundIds.Contains(contentId))
                {
                    legacyContentResults.Add(new LegacyContentLookupResult()
                    {
                        LegacyContentId = contentId,
                        ContentId = string.Empty,
                        Title = string.Empty,
                        Exists = false
                    });
                    foundIds.Add(contentId); // Just in case someone asked for the same id twice, note that we've added it already
                }
            }
        }

        public async Task<List<B2BContentAssetResult>> LookupContentAssets(string contentId, List<string> entitlementCodes)
        {
            // Must search for something
            if (contentId == null)
            {
                return new List<B2BContentAssetResult>();
            }

            try
            {
                var query = $"{SolrFieldNames.ContentId}:{contentId.Trim()}";
                var solrQuery = new SolrQuery(query);
               Console.WriteLine(solrQuery);
                // Filter to only include Asset Family records
                var queryOptions = SolrConfig.B2BAssetQueryOptions;

                // master User is applied for ISW-11605, If ignoreAddOnCodes is assigned to a user's entitlement, Entitlements check should be open.
                var masterUser = !string.IsNullOrWhiteSpace(_ignoreAddOnCodes) ? entitlementCodes.Intersect(_ignoreAddOnCodes.Split(',').Select(s => s.Trim()).ToList()).Any() : false;
                Console.WriteLine("solrQuery");
                Console.WriteLine(solrQuery);
        ;
                /// REM: Added If condiotion for a workaround to bypass entiltelments in FL
                /// can be removed when proper solution is developed. and also for Master User (Owner)
                if (!masterUser && entitlementCodes.Count() <= 500)
                {
                    var filterByAddonCodes = SolrConfig.FilterByAddonCodes(entitlementCodes);
                    queryOptions.FilterQueries.Add(filterByAddonCodes);
                }

                var results = await _solrAllContent_B2BAssets.QueryAsync(solrQuery, queryOptions);
                LogSolrResults(results);
                Console.Write(_solrAllContent_B2BAssets.ToString());
                var searchResults = results.ConvertToB2BContentAssetResults();
                return searchResults;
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

        #region B2B

        private B2BContentResults GetEmptyB2BContentResults()
        {
            var results = new B2BContentResults()
            {
                DeletedContent = new List<B2BDeletedContent>(),
                UpdatedContent = new List<B2BUpdatedContent>()
            };
            return results;
        }
        public async Task<B2BContentResults> QueryB2BContent(string startDate,
            string endDate,
            List<EntitlementCode> entitlements,
            bool searchByPublishedDate,
            List<string> deletedContentIds)
        {
            // check for query validity
            if (!DateTime.TryParse(startDate, out DateTime startDateValue))
            {
                return GetEmptyB2BContentResults();
            }
            if (!DateTime.TryParse(endDate, out DateTime endDateValue))
            {
                return GetEmptyB2BContentResults();
            }
            if (entitlements == null || !entitlements.Any())
            {
                return GetEmptyB2BContentResults();
            }

            try
            {
                // pull out just the code
                var entitlementCodes = entitlements.Select(e => e.Code);

                var updatedContent = await QuerySolrForUpdatedB2BContent(startDateValue, endDateValue, entitlementCodes, searchByPublishedDate);

                // Just return all the deleted Content IDs
                var deletedContent = deletedContentIds.Select(id => new B2BDeletedContent() { ContentId = id }).ToList();

                // NOTE: If we ever want to query for deleted content within a subscription, put this back in
                //var deletedContent = await QuerySolrForDeletedB2BContent(entitlementCodes, deletedContentIds);

                var b2bContentResults = new B2BContentResults()
                {
                    DeletedContent = deletedContent,
                    UpdatedContent = updatedContent
                };
                return b2bContentResults;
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

        private async Task<List<B2BUpdatedContent>> QuerySolrForUpdatedB2BContent(DateTime startDateValue,
            DateTime endDateValue,
            IEnumerable<string> entitlementCodes,
            bool searchByPublishedDate)
        {
            var formattedStartDate = startDateValue.ToISO8601Zulu();
            // because we add 00:00:00 as the time, add 1 day to the end date to make this inclusive
            var formattedEndDate = endDateValue.AddDays(1).ToISO8601Zulu();

            // check based on update date by default
            var searchDateField = searchByPublishedDate ? SolrFieldNames.PublishedDate : SolrFieldNames.UpdateDate;
            var query = $"{searchDateField}:[{formattedStartDate} TO {formattedEndDate}]";
            var solrQuery = new SolrQuery(query);

            // Filter to only include Asset Family records
            var queryOptions = SolrConfig.B2BQueryOptions;

            // master User is applied for ISW-11605, If ignoreAddOnCodes is assigned to a user's entitlement, Entitlements check should be open.
            var masterUser = !string.IsNullOrWhiteSpace(_ignoreAddOnCodes) ? entitlementCodes.Intersect(_ignoreAddOnCodes.Split(',').Select(s => s.Trim()).ToList()).Any() : false;
            
            // then filter to only the entitlements
            /// REM: Added If condiotion for a workaround to bypass entiltelments in FL
            /// can be removed when proper solution is developed.
            if (!masterUser && entitlementCodes.Count() <= 500)
            {
                var filterByAddonCodes = SolrConfig.FilterByAddonCodes(entitlementCodes);
                queryOptions.FilterQueries.Add(filterByAddonCodes);
            }

            var solrUpdatedResults = await _solrPublishedContent_B2B.QueryAsync(solrQuery, queryOptions);
            LogSolrResults(solrUpdatedResults);
            var updatedContent = solrUpdatedResults.ConvertToB2BUpdatedContent(_baseOmdiaUrl);
            return updatedContent;
        }

        /// <summary>
        /// Write to the log details about the results of the solr query
        /// </summary>
        /// <param name="solrResults"></param>
        private static void LogSolrResults<T>(SolrQueryResults<T> solrResults)
        {
            Log.Information($"Solr results: Count={solrResults.Count}, NumFound={solrResults.NumFound}, Start={solrResults.Start}");
            if (solrResults.NumFound > solrResults.Count)
            {
                Log.Warning($"Results were truncated. Only {solrResults.Count} of {solrResults.NumFound} returned, starting at {solrResults.Start}");
            }
        }

        [Obsolete("This was not a reliable method for finding deleted content (because it may no longer exist).")]
        private async Task<List<B2BDeletedContent>> QuerySolrForDeletedB2BContent(IEnumerable<string> entitlementCodes,
            List<string> deletedContentIds)
        {
            // the deleted Content IDs are already filtered by the date range.
            // just look them up
            var query = string.Join(" OR ", deletedContentIds.Select(id => $"{SolrFieldNames.ContentId}:{id}"));
            var solrQuery = new SolrQuery(query);

            // Filter to only include Asset Family records
            var queryOptions = SolrConfig.DeletedContentQueryOptions;
            // then filter to only the entitlements
            var filterByAddonCodes = SolrConfig.FilterByAddonCodes(entitlementCodes);
            queryOptions.FilterQueries.Add(filterByAddonCodes);

            // Check the MASTER content
            var solrDeletedResults = await _solrAllContent_Deleted.QueryAsync(solrQuery, queryOptions);
            LogSolrResults(solrDeletedResults);
            var updatedContent = solrDeletedResults.ConvertToB2BDeletedContent();
            return updatedContent;
        }

        #endregion

    }
}
