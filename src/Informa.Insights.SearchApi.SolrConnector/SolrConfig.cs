using SolrNet;
using SolrNet.Commands.Parameters;
using System;
using System.Collections.Generic;
using System.Text;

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
        public static readonly QueryOptions StandardQueryOptions = new QueryOptions()
        {
            Rows = 1000
        };

        /// <summary>
        /// Filter to only return Asset Families
        /// Return up to 1000 results.
        /// </summary>
        public static QueryOptions FilterToAssetFamily
        {
            get
            {
                var options = StandardQueryOptions;
                //&fq={TemplateNameField}:{AssetFamilyTemplateName}
                options.FilterQueries = new List<ISolrQuery>()
                {
                    new SolrQuery($"{SolrFieldNames.TemplateName}:\"{AssetFamilyTemplateName}\"")
                };
                return options;
            }
        }
    }
}
