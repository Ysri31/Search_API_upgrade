using Informa.Insights.SearchApi.Services.Sitecore;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace Informa.Insights.SearchApi.Services
{
    /// <summary>
    /// Service to call the Sitecore API.
    /// This is for getting Deleted content, and possibly to handle asset downloads
    /// </summary>
    public interface ISitecoreService
    {
        /// <summary>
        /// Gets the list of deleted asset families from sitecore
        /// </summary>
        /// <param name="deletedContentRequest"></param>
        /// <returns></returns>
        Task<DeletedContentResponse> GetDeletedContent(DeletedContentRequest deletedContentRequest);
    }
}
