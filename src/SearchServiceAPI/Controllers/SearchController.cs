using Informa.Insights.SearchApi.Models;
using Informa.Insights.SearchApi.SolrConnector;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace IT.INS.SearchServiceAPI.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class SearchController : ControllerBase
    {
        readonly ContentSearch _solrContentSearch;

        public SearchController(ContentSearch solrContentSearch)
        {
            _solrContentSearch = solrContentSearch;
        }

        [HttpPost]
        public async Task<ContentQueryResponse> Search([FromBody] ContentQuery contentQuery)
        {
            //var response = await SearchSolr(contentQuery.SearchQuery);
            var response = IsContentIdQuery(contentQuery)
                            ? await SearchSolrByContentId(contentQuery.SearchQuery)
                            : await SearchSolrByTitle(contentQuery.SearchQuery);
            return response;
        }

        /// <summary>
        /// Search both the Content ID and Title
        /// </summary>
        /// <param name="searchQuery"></param>
        /// <returns></returns>
        private async Task<ContentQueryResponse> SearchSolr(string searchQuery)
        {
            var searchResults = await _solrContentSearch.QueryContent(searchQuery);
            var response = new ContentQueryResponse()
            { 
                ContentResults = searchResults 
            };
            return response;
        }
        
        /// <summary>
        /// Search for an exact match on ContentID
        /// </summary>
        /// <param name="searchContentId"></param>
        /// <returns></returns>
        private async Task<ContentQueryResponse> SearchSolrByContentId(string searchContentId)
        {
            var searchResults = await _solrContentSearch.QueryContentById(searchContentId);
            var response = new ContentQueryResponse()
            {
                ContentResults = searchResults
            };
            return response;
        }

        /// <summary>
        /// Search the Title
        /// </summary>
        /// <param name="title"></param>
        /// <returns></returns>
        private async Task<ContentQueryResponse> SearchSolrByTitle(string title)
        {
            var searchResults = await _solrContentSearch.QueryContentByTitle(title);
            var response = new ContentQueryResponse()
            {
                ContentResults = searchResults
            };
            return response;
        }

        /// <summary>
        /// Checks if the <paramref name="contentQuery"/>.SearchQuery matches the 
        /// format of a ContentId.
        /// Ex. AB123456
        /// </summary>
        /// <param name="contentQuery"></param>
        /// <returns></returns>
        private bool IsContentIdQuery(ContentQuery contentQuery)
        {
            //If the formate of ContentIDs will change, this Regular Expression will need to be revised.
            const string contentIDRegex = @"^[A-Za-z]{2}[0-9]{6,}";
            if (Regex.IsMatch(contentQuery.SearchQuery, contentIDRegex))
            {
                return true;
            }
            return false;
        }

    }
}
