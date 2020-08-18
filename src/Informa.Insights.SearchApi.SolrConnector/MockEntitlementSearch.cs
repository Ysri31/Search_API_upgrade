using Informa.Insights.EntitlementsApi.Models;
using Informa.Insights.SearchApi.SolrConnector.Models;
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
        /// <summary>
        /// Gets MOCK External Application Content
        /// for the <paramref name="deliverySourceId"/> app
        /// and IGNORES <paramref name="entitlementCodes"/>.
        /// </summary>
        /// <param name="deliverySourceId">External application identifier. Ex. "Trax"</param>
        /// <param name="entitlementCodes">List of entitlement codes</param>
        /// <returns></returns>
        public async Task<List<ExternalApplicationContent>> GetEntitledExternalApplicationContent(string deliverySourceId, List<string> entitlementCodes)
        {
            List<ExternalApplicationContent> mockContent = null;
            switch (ExternalApps.GetSafeAppName(deliverySourceId))
            {
                case ExternalApps.TRAX:
                    mockContent = GetMockTraxResponse();
                    break;
                case ExternalApps.FORECASTER:
                    mockContent = GetMockForecasterResponse();
                    break;
            }

            return mockContent ?? new List<ExternalApplicationContent>();
        }

        private static List<ExternalApplicationContent> GetMockTraxResponse()
        {
            var sillyList = new Dictionary<string, string>()
            {
                { "148174", "OM344404" },
                { "148200", "OM344398" },
                { "148213", "OM344399" },
                { "148214", "OM592163" },
                { "148225", "OM579788" },
            };

            var betterList = sillyList.Select(a =>
                new ExternalApplicationContent()
                {
                    ExternalApplicationContentId = a.Key,
                    InsightsAssetFamilyId = a.Value
                }
            ).ToList();
            return betterList;
        }

        private static List<ExternalApplicationContent> GetMockForecasterResponse()
        {
            var sillyList = new List<string>()
            {
                "PT0106",
                "PT0107",
                "PT0108",
                "PT0110",
                "PT0115",
                "PT0120"
            };

            var betterList = sillyList.Select(a =>
                new ExternalApplicationContent()
                {
                    InsightsAssetFamilyId = a
                }
            ).ToList();
            return betterList;
        }
    }
}
