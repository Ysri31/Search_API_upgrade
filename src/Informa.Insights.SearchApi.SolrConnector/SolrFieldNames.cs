using System;

namespace Informa.Insights.SearchApi.SolrConnector
{
    /// <summary>
    /// Constants for Solr Field names
    /// </summary>
    public static class SolrFieldNames
    {
        /// <summary>
        /// "_templatename"
        /// </summary>
        public const string TemplateName = "_templatename";

        /// <summary>
        /// "externalAppName_sm"
        /// </summary>
        public const string ExternalAppNames = "externalAppName_sm";

        /// <summary>
        /// "addon_code_sm"
        /// </summary>
        public const string AddonCodes = "addon_code_sm";

        /// <summary>
        /// "product_code_sm"
        /// </summary>
        public const string ProductCodes = "product_code_sm";

        /// <summary>
        /// "article_number_t"
        /// </summary>
        public const string ContentId = "article_number_t";

        /// <summary>
        /// "title_t"
        /// </summary>
        public const string Title = "title_t";

        /// <summary>
        /// "__smallupdateddate_tdt"
        /// </summary>
        public const string UpdateDate = "__smallupdateddate_tdt";
    }
}
