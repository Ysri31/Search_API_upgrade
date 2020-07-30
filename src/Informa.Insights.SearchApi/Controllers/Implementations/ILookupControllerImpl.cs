using Informa.Insights.SearchApi.Models;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Informa.Insights.SearchApi.Controllers.Implementations
{
    /// <summary>
    /// Implementation of the Lookup API
    /// </summary>
    public interface ILookupControllerImpl
    {
        /// <summary>
        /// Implementation of the Lookup API endpoint
        /// </summary>
        /// <param name="lookupQuery"></param>
        /// <returns></returns>
        Task<ContentLookupResponse> Lookup(ContentLookupQuery lookupQuery);

        /// <summary>
        /// Implementation of the Lookup Legacy Content API endpoint
        /// </summary>
        /// <param name="legacyContentId"></param>
        /// <returns></returns>
        Task<LegacyContentLookupResponse> LookupLegacyContentId(string legacyContentId);

        /// <summary>
        /// Implementation of the Lookup Legacy Content IDs API endpoint
        /// </summary>
        /// <param name="lookupQuery"></param>
        /// <returns></returns>
        Task<LegacyContentLookupResponse> LookupLegacyContentIds(LegacyContentLookupQuery lookupQuery);
    }
}
