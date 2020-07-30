using Informa.Insights.SearchApi.Models;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Informa.Insights.SearchApi.Controllers.Implementations
{
    /// <summary>
    /// Implementation of the B2B Search API
    /// </summary>
    public interface IB2BControllerImpl
    {
        /// <summary>
        /// Implementation of the B2B Content Assets API endpoint
        /// </summary>
        /// <param name="b2BContentAssetQuery"></param>
        /// <returns></returns>
        Task<B2BContentAssetQueryResponse> B2bContentAssets(B2BContentAssetQuery b2BContentAssetQuery);

        /// <summary>
        /// Implementation of the B2B Search API endpoint
        /// </summary>
        /// <param name="b2BContentQuery"></param>
        /// <returns></returns>
        Task<B2BContentQueryResponse> B2BSearch(B2BContentQuery b2BContentQuery);
    }
}
