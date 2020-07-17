using Informa.Insights.EntitlementsApi.Models;
using Informa.Insights.SearchApi.SolrConnector;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Informa.Insights.SearchApi.Controllers.Implementations
{
    /// <summary>
    /// Implementation for <see cref="EntitlementsApi"/>
    /// </summary>
    public class EntitlementsControllerImpl
    {
        readonly IEntitlementSearch _entitlementsSearch;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entitlementsSearch"></param>
        public EntitlementsControllerImpl(IEntitlementSearch entitlementsSearch)
        {
            _entitlementsSearch = entitlementsSearch;
        }

        /// <summary>
        /// Gets all the External Application Content
        /// for the <paramref name="deliverySourceId"/> app
        /// associated with <paramref name="entitlementCodes"/>.
        /// </summary>
        /// <param name="deliverySourceId">External application identifier. Ex. "Trax"</param>
        /// <param name="entitlementCodes">List of entitlement codes</param>
        /// <returns></returns>
        public async Task<GetEntitledContentResponse> GetEntitledContent(string deliverySourceId, List<string> entitlementCodes)
        {
            var searchResults = await _entitlementsSearch.GetEntitledExternalApplicationContent(deliverySourceId, entitlementCodes);
            var response = new GetEntitledContentResponse()
            {
                AllowedEntitlements = searchResults
            };
            return response;
        }


    }
}
