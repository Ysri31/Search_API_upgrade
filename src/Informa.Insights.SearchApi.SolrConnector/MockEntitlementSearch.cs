using Informa.Insights.EntitlementsApi.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Informa.Insights.SearchApi.SolrConnector
{
    /// <summary>
    /// Use this until Solr is ready
    /// </summary>
    public class MockEntitlementSearch : IEntitlementSearch
    {
        public async Task<List<ExternalApplicationContent>> GetEntitledExternalApplicationContent(string deliverySourceId, List<string> entitlementCodes)
        {
            var mockContent = new List<ExternalApplicationContent>()
            {
                new ExternalApplicationContent()
                {
                    ExternalApplicationContentId = "10001",
                    InsightsAssetFamilyId = "OM500000",
                    InsightsAssetId = "OM500001"
                },
                new ExternalApplicationContent()
                {
                    ExternalApplicationContentId = "10005",
                    InsightsAssetFamilyId = "OM500005",
                    InsightsAssetId = "OM500006"
                },
                new ExternalApplicationContent()
                {
                    ExternalApplicationContentId = "10010",
                    InsightsAssetFamilyId = "OM500010",
                    InsightsAssetId = "OM500011"
                },
                new ExternalApplicationContent()
                {
                    ExternalApplicationContentId = "10020",
                    InsightsAssetFamilyId = "OM500020",
                    InsightsAssetId = "OM500021"
                },
            };
            return mockContent;
        }
    }
}
