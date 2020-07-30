using Informa.Insights.SearchApi.Models;
using System;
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
    }
}
