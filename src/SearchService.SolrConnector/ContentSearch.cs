using SearchService.Common;
using SearchService.SolrConnector.Models;
using Serilog;
using SolrNet;
using SolrNet.Commands.Parameters;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace SearchService.SolrConnector
{
    public class ContentSearch
    {
        private readonly ISolrOperations<IndexedContent> _solr;

        public ContentSearch(ISolrOperations<IndexedContent> solr)
        {
            _solr = solr;
        }

        /// <summary>
        /// Standard Query Options.
        /// Return up to 1000 results.
        /// </summary>
        private readonly QueryOptions StandardQueryOptions = new QueryOptions()
        {
            Rows = 1000
        };

        /// <summary>
        /// Performs a query where the content ID matches <paramref name="id"/>
        /// OR the content Title contains <paramref name="title"/>.
        /// </summary>
        /// <param name="searchQuery"></param>
        /// <returns></returns>
        public async Task<IEnumerable<ContentResult>> QueryContent(string searchQuery)
        {
            // Must search for something
            if (string.IsNullOrWhiteSpace(searchQuery))
            {
                return new List<ContentResult>();
            }

            try
            {
                var trimmedQuery = searchQuery.Trim();
                var q = new SolrQuery($"article_number_t:{trimmedQuery} OR _name:*{trimmedQuery}*");
                var results = await _solr.QueryAsync(q, StandardQueryOptions);
                var contentResults = ConvertSolrResultsToContentResults(results);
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
        public async Task<IEnumerable<ContentResult>> QueryContentById(string id)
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
                var contentResults = ConvertSolrResultsToContentResults(results);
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
        public async Task<IEnumerable<ContentResult>> QueryContentByTitle(string title)
        {
            // Must search for something
            if (string.IsNullOrWhiteSpace(title))
            {
                return new List<ContentResult>();
            }

            try
            {
                var trimmedQuery = title.Trim();
                var q = new SolrQuery($"_name:*{trimmedQuery}*");
                var results = await _solr.QueryAsync(q, StandardQueryOptions);
                var contentResults = ConvertSolrResultsToContentResults(results);
                return contentResults;

            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error querying Solr");
                throw;
            }
        }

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

        private IEnumerable<ContentResult> ConvertSolrResultsToContentResults(SolrQueryResults<IndexedContent> results)
        {
            var contentResults = new List<ContentResult>();
            foreach (var result in results)
            {
                contentResults.Add(new ContentResult()
                {
                    //Author = result.Creator,
                    //ContentId = result.ArticleNumber,
                    //ContentType = result.TemplateName,
                    //Subtitle = result.Subtitle,
                    //Title = result.Name,

                    Name = result.Name,
                    GUID = result.Group,
                    Code = result.ArticleNumber,
                    Status = result.WorkflowState
                });
            }
            return contentResults;
        }

    }

}
