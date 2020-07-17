using Informa.Insights.EntitlementsApi.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Informa.Insights.SearchApi.SolrConnector
{
    public interface IEntitlementSearch
    {
        /// <summary>
        /// Gets all the External Application Content
        /// for the <paramref name="deliverySourceId"/> app
        /// associated with <paramref name="entitlementCodes"/>.
        /// </summary>
        /// <param name="deliverySourceId">External application identifier. Ex. "Trax"</param>
        /// <param name="entitlementCodes">List of entitlement codes</param>
        /// <returns></returns>
        Task<List<ExternalApplicationContent>> GetEntitledExternalApplicationContent(string deliverySourceId, List<string> entitlementCodes);
    }
}
