using SearchService.Common;
using SearchService.SolrConnector.Models;
using Serilog;
using SolrNet;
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

        public async Task<IEnumerable<ContentResult>> QueryContent(string searchQuery)
        {
            try
            {
                //_uniqueid:*ecbf8d4e-1069-438f-9b2e-866f90be3271*
                //informa_content_tech_master_index
                //cfb433e8-8df1-43f8-b6a9-e3f4cd8fd0c5
                var q = new SolrQuery($"article_number_t:{searchQuery} OR _name:*{searchQuery}*");
                var options = new SolrNet.Commands.Parameters.QueryOptions()
                {
                    Rows = 1000 // API spec says limit to 1000 results
                };
                //var query = new SolrQueryByField("_uniqueid", $"*{id}*");
                var results = await _solr.QueryAsync(q, options);
                var contentResults = ConvertSolrResultsToContentResults(results);
                return contentResults;
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error querying Solr");
                throw;
            }
        }

        public async Task<IEnumerable<ContentResult>> QueryContentById(string id)
        {
            try
            {
                //_uniqueid:*ecbf8d4e-1069-438f-9b2e-866f90be3271*
                //informa_content_tech_master_index
                //cfb433e8-8df1-43f8-b6a9-e3f4cd8fd0c5
                var q = new SolrQuery($"_uniqueid:*{id}*");
                var options = new SolrNet.Commands.Parameters.QueryOptions()
                {
                    Rows = 1000
                };
                //var query = new SolrQueryByField("_uniqueid", $"*{id}*");
                var results = await _solr.QueryAsync(q, options);
                var contentResults = ConvertSolrResultsToContentResults(results);
                return contentResults;
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error querying Solr");
                throw;
            }
        }

        public async Task<IEnumerable<ContentResult>> QueryContentByTitle(string title)
        {
            var query = new SolrQueryByField("title", title);
            var results = await _solr.QueryAsync(query);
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
                    Author = result.Creator,
                    ContentId = result.ArticleNumber,
                    ContentType = result.TemplateName,
                    Subtitle = result.Subtitle,
                    Title = result.Name,

                    GUID = result.Group,
                    Code = result.SearchPublicationCode,
                    Status = result.WorkflowState
                });
            }
            return contentResults;
        }

    }

}
