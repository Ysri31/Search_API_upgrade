using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SearchService.Common;
using SearchService.SolrConnector;

namespace IT.INS.SearchServiceAPI.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class SearchController : ControllerBase
    {
        ContentSearch _solrContentSearch;

        public SearchController(ContentSearch solrContentSearch)
        {
            _solrContentSearch = solrContentSearch;
        }

        [HttpPost]
        public async Task<ContentQueryResponse> Search([FromBody] ContentQuery contentQuery)
        {
            var response = await SearchSolr(contentQuery.SearchQuery);
            //var response = IsContentIdQuery(contentQuery)
            //                ? await SearchSolrByContentId(contentQuery.SearchQuery)
            //                : await SearchSolrByTitle(contentQuery.SearchQuery);
            return response;
        }

        private async Task<ContentQueryResponse> SearchSolr(string searchQuery)
        {
            var searchResults = await _solrContentSearch.QueryContent(searchQuery);
            var response = new ContentQueryResponse(searchResults);
            return response;
        }
        
        private async Task<ContentQueryResponse> SearchSolrByContentId(string searchContentId)
        {
            var searchResults = await _solrContentSearch.QueryContentById(searchContentId);
            var response = new ContentQueryResponse(searchResults);
            return response;
        }

        private async Task<ContentQueryResponse> SearchSolrByTitle(string title)
        {
            var searchResults = await _solrContentSearch.QueryContentByTitle(title);
            var response = new ContentQueryResponse(searchResults);
            return response;
        }

        private bool IsContentIdQuery(ContentQuery contentQuery)
        {
            if (Guid.TryParse(contentQuery.SearchQuery, out _))
            {
                return true;
            }
            return false;
        }

        private ContentQueryResponse GetTestSearchByContentId(ContentQuery contentQuery)
        {
            var searchContentId = ParseSearchContentId(contentQuery);

            var contentResults = new List<SearchService.Common.ContentResult>();
            contentResults.Add(new SearchService.Common.ContentResult()
            {
                ContentId = searchContentId.ToString(),
                Author = "Test Author",
                Title = $"Test Title {contentQuery.SearchQuery}"
            });
            var response = new ContentQueryResponse(contentResults);
            return response;

        }

        static int ParseSearchContentId(ContentQuery contentQuery)
        {
            if (int.TryParse(contentQuery.SearchQuery, out int searchContentId))
            {
                return searchContentId;
            }
            else
            {
                return -1;
            }
        }

        private static ContentQueryResponse GetTestSearchByString(ContentQuery contentQuery)
        {
            var contentResults = new List<SearchService.Common.ContentResult>();
            contentResults.Add(new SearchService.Common.ContentResult()
            {
                Author = "Test Author",
                Title = $"Test Title {contentQuery.SearchQuery}"
            });
            var response = new ContentQueryResponse(contentResults);
            return response;
        }
    }
}
