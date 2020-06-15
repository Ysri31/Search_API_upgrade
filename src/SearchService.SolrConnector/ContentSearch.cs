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
            try
            {
                var q = new SolrQuery($"article_number_t:{searchQuery} OR _name:*{searchQuery}*");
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
            try
            {
                var q = new SolrQueryByField("article_number_t", id);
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
            var q = new SolrQuery($"_name:*{title}*");
            var results = await _solr.QueryAsync(q, StandardQueryOptions);
            var contentResults = ConvertSolrResultsToContentResults(results);
            return contentResults;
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
