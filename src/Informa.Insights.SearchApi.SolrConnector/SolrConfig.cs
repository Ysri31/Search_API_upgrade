using Informa.Insights.SearchApi.SolrConnector.Models;
using SolrNet;
using SolrNet.Commands.Parameters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;

namespace Informa.Insights.SearchApi.SolrConnector
{
    public static class SolrConfig
    {
        /// <summary>
        /// "Asset Family" is the template name
        /// </summary>
        public const string AssetFamilyTemplateName = "Asset Family";

        /// <summary>
        /// "Product Page" is the template name
        /// </summary>
        public const string ProductPageTemplateName = "Product Page";

        /// <summary>
        /// Standard Query Options.
        /// Return up to 1000 results.
        /// </summary>
        private static QueryOptions StandardQueryOptions => new QueryOptions()
        {
            Rows = 1000,
            FilterQueries = new List<ISolrQuery>()
            {
                OnlyLatestVersion
            }
        };
        

        /// <summary>
        /// Filter to only return Asset Families
        /// Return up to 1000 results.
        /// </summary>
        private static QueryOptions FilterToAssetFamily
        {
            get
            {
                var options = StandardQueryOptions;
                options.FilterQueries.Add(TemplateNameEqualsAssetFamily);
                return options;
            }
        }

        public static QueryOptions LegacyContentLookupQueryOptions
        {
            get
            {
                var options = FilterToAssetFamily;

                // We only need 3 fields
                options.Fields = LegacyLookupContent.FieldList;

                return options;
            }
        }

        public static QueryOptions ContentLookupQueryOptions
        {
            get
            {
                var options = FilterToAssetFamily;

                // We only need 2 fields
                options.Fields = LookupContent.FieldList;

                return options;
            }
        }

        /// <summary>
        /// B2B Query Options allows up to 10,000 rows to be returned
        /// </summary>
        public static QueryOptions B2BQueryOptions
        {
            get
            {
                var options = FilterToAssetFamily;
                // overrider number of results
                options.Rows = 10000;
                // We only need the B2B fields
                options.Fields = B2BIndexedContent.FieldList;

                return options;
            }
        }

        public static QueryOptions B2BAssetQueryOptions
        {
            get
            {
                var options = FilterToAssetFamily;

                // We only need the B2B fields
                options.Fields = B2BAssetContent.FieldList;

                return options;
            }
        }

        public static QueryOptions BasicSearchQueryOptions
        {
            get
            {
                var options = FilterToAssetFamily;

                // We only need the returned fields
                options.Fields = BasicSearchContent.FieldList;

                return options;
            }
        }

        public static QueryOptions DeletedContentQueryOptions
        {
            get
            {
                var options = FilterToAssetFamily;

                // We only need the deleted fields
                options.Fields = BasicSearchContent.FieldList;

                return options;
            }
        }

        public static QueryOptions EntitlementQueryOptions
        {
            get
            {
                var options = FilterToAssetFamily;

                // We only need the entitlement fields
                options.Fields = EntitlementContent.FieldList;

                return options;
            }
        }

        public static QueryOptions UpdatableContentQueryOptions
        {
            get
            {
                var options = FilterToAssetFamily;

                // We only need the entitlement fields
                options.Fields = UpdatableContent.FieldList;

                return options;
            }
        }

        /// <summary>
        /// Solr Query: _templatename:"Asset Family"
        /// </summary>
        public static SolrQuery TemplateNameEqualsAssetFamily => new SolrQuery($"{SolrFieldNames.TemplateName}:\"{AssetFamilyTemplateName}\"");

        /// <summary>
        /// Solr Query: _latestversion:true
        /// </summary>
        public static SolrQuery OnlyLatestVersion => new SolrQuery($"{SolrFieldNames.LatestVersion}:true");

        /// <summary>
        /// Solr Query: *:*
        /// </summary>
        public static SolrQuery QueryEverything => new SolrQuery("*:*");

        /// <summary>
        /// Solr Query: addon_code_sm:(code1 code2)
        /// </summary>
        /// <param name="entitlementCodes"></param>
        /// <returns></returns>
        public static SolrQuery FilterByAddonCodes(IEnumerable<string> entitlementCodes)
        {
            // Need to OR individual queries
            // A space creates an OR query in Solr. ", " would create an AND query.
            var joinedCodes = string.Join(" OR ", entitlementCodes.Distinct());
            var addonQueries = $"{SolrFieldNames.AddonCodes}:({joinedCodes})";
            var filterByAddonCodes = new SolrQuery(addonQueries);
            return filterByAddonCodes;
        }

    }
}
