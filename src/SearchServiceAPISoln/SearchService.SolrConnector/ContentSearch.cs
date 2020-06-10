using SearchService.Common;
using SearchService.SolrConnector.Models;
using SolrNet;
using System;
using System.Collections.Generic;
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

        public async Task<IEnumerable<ContentResult>> QueryContentById(string id)
        {
            var query = new SolrQueryByField("id", id);
            var results = await _solr.QueryAsync(query);
            var contentResults = ConvertSolrResultsToContentResults(results);
            return contentResults;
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
                    Author = result.Author,
                    ContentId = result.ContentId,
                    ContentType = result.ContentType,
                    Subtitle = result.Subtitle,
                    Title = result.Title
                });
            }
            return contentResults;
        }

    }

}
