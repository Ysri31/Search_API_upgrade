using Informa.Insights.SearchApi.Services.Sitecore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Informa.Insights.SearchApi.Services
{
    public class MockSitecoreService : ISitecoreService
    {
        public async Task<bool> TestConnectivity()
        {
            return true;
        }

        public async Task<DeletedContentResponse> GetDeletedContent(DeletedContentDateRange deletedContentDateRange)
        {
            var response = new DeletedContentResponse()
            {
                DeletedContent = new List<string>()
                {
                    "OM000010"
                }
            };
            return response;
        }
    }
}
