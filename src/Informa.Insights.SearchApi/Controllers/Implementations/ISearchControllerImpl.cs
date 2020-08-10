using Informa.Insights.SearchApi.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Informa.Insights.SearchApi.Controllers.Implementations
{
    /// <summary>
    /// Implementation of the Search API
    /// </summary>
    public interface ISearchControllerImpl
    {
        /// <summary>
        /// Implementation of the /search endpoint
        /// </summary>
        /// <param name="contentQuery"></param>
        /// <returns></returns>
        Task<ContentQueryResponse> Search(ContentQuery contentQuery);

        /// <summary>
        /// Implementation of the /updateContents endpoint
        /// </summary>
        /// <param name="contentUpdates"></param>
        /// <returns></returns>
        Task<ContentUpdatesResponse> UpdateContents(List<ContentUpdate> contentUpdates);
        
        /// <summary>
        /// Implementation of the /updateContent endpoint
        /// </summary>
        /// <param name="contentUpdate"></param>
        /// <returns></returns>
        Task<ContentUpdateResponse> UpdateContent(ContentUpdate contentUpdate);
    }
}
