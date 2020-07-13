using Informa.Insights.SearchApi.Models;
using Informa.Insights.SearchApi.SolrConnector.Models;
using Serilog;
using SolrNet;
using SolrNet.Commands.Parameters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Informa.Insights.SearchApi.SolrConnector
{
    public class ContentSearch
    {

        private readonly ISolrOperations<IndexedContent> _solr;

        /// <summary>
        /// Standard Query Options.
        /// Return up to 1000 results.
        /// </summary>
        private readonly QueryOptions StandardQueryOptions = new QueryOptions()
        {
            Rows = 1000
        };

        public ContentSearch(ISolrOperations<IndexedContent> solr)
        {
            _solr = solr;
        }


        #region Ping

        public async Task<Tuple<bool, string>> PingAsync()
        {
            try
            {
                var response = await _solr.PingAsync();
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
        public async Task<List<ContentResult>> QueryContent(string searchQuery)
        {
            // Must search for something
            if (string.IsNullOrWhiteSpace(searchQuery))
            {
                return new List<ContentResult>();
            }

            try
            {
                var trimmedQuery = searchQuery.Trim();
                // must have an article number
                var query = $"article_number_t:{trimmedQuery} OR (title_t:*{trimmedQuery}* AND article_number_t:*)";
                var contentResults = await QuerySolrForContentResults(query);
                return contentResults;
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
        public async Task<List<ContentResult>> QueryContentById(string id)
        {
            // Must search for something
            if (string.IsNullOrWhiteSpace(id))
            {
                return new List<ContentResult>();
            }

            try
            {
                var trimmedQuery = id.Trim();
                var q = new SolrQueryByField("article_number_t", trimmedQuery);
                var results = await _solr.QueryAsync(q, StandardQueryOptions);
                var contentResults = results.ConvertToContentResults();
                return contentResults;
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
        public async Task<List<ContentResult>> QueryContentByTitle(string title)
        {
            // Must search for something
            if (string.IsNullOrWhiteSpace(title))
            {
                return new List<ContentResult>();
            }

            try
            {
                var trimmedQuery = title.Trim();
                // must have an article number
                var query = $"title_t:*{trimmedQuery}* AND article_number_t:*";
                var contentResults = await QuerySolrForContentResults(query);
                return contentResults;

            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error querying Solr");
                throw;
            }
        }

        private async Task<List<ContentResult>> QuerySolrForContentResults(string query)
        {
            var solrQuery = new SolrQuery(query);
            var results = await _solr.QueryAsync(solrQuery, StandardQueryOptions);
            var contentResults = results.ConvertToContentResults();
            return contentResults;
        }

        #endregion


        #region Content Lookup

        public async Task<List<ContentLookupResult>> LookupContentByIds(List<string> contentIds)
        {
            // Must search for something
            if (contentIds == null || !contentIds.Any())
            {
                return new List<ContentLookupResult>();
            }

            try
            {
                var queryList = contentIds.Select(id => $"article_number_t:{id.Trim()}");
                var query = string.Join(" OR ", queryList);
                var solrQuery = new SolrQuery(query);
                var results = await _solr.QueryAsync(solrQuery, StandardQueryOptions);
                var contentResults = results.ConvertToContentLookupResults();
                AddMissingContentIds(contentResults, contentIds);
                return contentResults;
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
        private void AddMissingContentIds(List<ContentLookupResult> contentResults, List<string> contentIds)
        {
            // extract the found ContentIds
            var foundIds = contentResults.Select(a=>a.ContentId).Distinct().ToList();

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
        public async Task<B2BContentResults> QueryB2BContent(string startDate, string endDate, List<EntitlementCode> entitlements)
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
                var updatedContent = await QuerySolrForUpdatedB2BContent(startDateValue, endDateValue);

                var deletedContent = await QuerySolrForDeletedB2BContent(startDateValue, endDateValue);

                var b2bContentResults = new B2BContentResults()
                {
                    DeletedContent = deletedContent,
                    UpdatedContent = updatedContent
                };
                return b2bContentResults;
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error querying Solr");
                throw;
            }
        }

        private async Task<List<B2BUpdatedContent>> QuerySolrForUpdatedB2BContent(DateTime startDateValue, DateTime endDateValue)
        {
            // check based on update date
            var formattedStartDate = startDateValue.ToISO8601Zulu();
            var formattedEndDate = endDateValue.ToISO8601Zulu();
            // must have an article number
            var query = $"modified_date_tdt:[{formattedStartDate} TO {formattedEndDate}] AND article_number_t:*";
            var solrQuery = new SolrQuery(query);
            var solrUpdatedResults = await _solr.QueryAsync(solrQuery, StandardQueryOptions);
            var updatedContent = solrUpdatedResults.ConvertToB2BUpdatedContent();
            return updatedContent;
        }

        private async Task<List<B2BDeletedContent>> QuerySolrForDeletedB2BContent(DateTime startDateValue, DateTime endDateValue)
        {
            // TODO: BIG TODO: how to find deleted content
            return new List<B2BDeletedContent>();
            //// check based on update date
            //string formattedStartDate = startDateValue.ToISO8601Zulu();
            //var formattedEndDate = endDateValue.ToISO8601Zulu();
            //
            //// must have an article number
            //var q = new SolrQuery($"modified_date_tdt:[{formattedStartDate} TO {formattedEndDate}] AND article_number_t:*");
            //var solrUpdatedResults = await _solr.QueryAsync(q, StandardQueryOptions);
            //var updatedContent = solrUpdatedResults.ConvertToB2BUpdatedContent();
            //return updatedContent;
        }

        #endregion

    }

}
