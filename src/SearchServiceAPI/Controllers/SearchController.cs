using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SearchService.Common;

namespace IT.INS.SearchServiceAPI.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class SearchController : ControllerBase
    {
        [HttpPost]
        public async Task<ContentQueryResponse> Search([FromBody] ContentQuery contentQuery)
        {
            ContentQueryResponse response;
            if (IsContentIdQuery(contentQuery))
            {
                response = GetTestSearchByContentId(contentQuery);
            }
            else
            {
                response = GetTestSearchByString(contentQuery);
            }
            return response;
        }

        private bool IsContentIdQuery(ContentQuery contentQuery)
        {
            if (int.TryParse(contentQuery.SearchQuery, out int searchContentId))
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
