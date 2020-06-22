using Informa.Insights.SearchApi.Models;
using Informa.Insights.SearchApi.SolrConnector;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace IT.INS.SearchServiceAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LookupController : ControllerBase
    {
        readonly ContentSearch _solrContentSearch;

        public LookupController(ContentSearch solrContentSearch)
        {
            _solrContentSearch = solrContentSearch;
        }

        [HttpPost]
        public async Task<ContentLookupResponse> Lookup([FromBody] ContentLookupQuery lookupQuery)
        {
            var response = await LookupContent(lookupQuery);
            return response;
        }

        private async Task<ContentLookupResponse> LookupContent(ContentLookupQuery lookupQuery)
        {
            var lookupResults = await _solrContentSearch.LookupContentByIds(lookupQuery.ContentIds);
            var response = new ContentLookupResponse()
            {
                ContentLookupResults = lookupResults
            };
            return response;
        }

    }
}
