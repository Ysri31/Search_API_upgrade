namespace Informa.Insights.SearchApi.SolrConnector
{
    /// <summary>
    /// Constants for Solr Field names
    /// </summary>
    public static class SolrFieldNames
    {
        public const string AddonCodes = "addon_code_sm";

        public const string ArticlePath = "_fullpath";

        public const string AssetFamilyExportJson = "af_downloadable_s";

        public const string AssetImagesJson = "assetimages_s";

        public const string AssetsJson = "assets_t";

        public const string SecureVideosJson = "assetsecurevideos_s";

        public const string Authors = "facetauthornames_sm";

        // IPP-5740 - Body is now downloaded as HTML
        // Removing because it is enormous, and unused
        //public const string Body = "body_t";

        // IPP-5673 Canonical URL no longer exists in Solr
        //public const string CanonicalUrl = "articlenumberurl_s";

        public const string Companies = "facetcompanies_sm";

        public const string ContentId = "article_number_t";

        public const string ContentSubtype = "contentsubtype_s";

        public const string ContentType = "facetcontenttype_s";

        // Restriction for Assets
        public const string DonotExport = "do_not_export_b";

        // Not needed - this can be removed
        public const string Creator = "_creator";

        public const string ExternalAppNames = "externalappname_sm";

        public const string FranceTelecomFacets = "facetfrancetelecom_sm";

        public const string Free = "free_b";

        public const string FreeWithRegistration = "free_with_registration_b";

        // Guid - not needed?
        public const string Group = "_group";

        public const string HotTopics = "facethottopics_sm";

        // Can be removed
        public const string IsParentArticle = "isparentarticle_b";

        public const string LatestVersion = "_latestversion";

        public const string LegacyContentId = "escenic_id_lc";

        // Not used
        public const string ModifiedDate = "modified_date_tdt";

        public const string Name = "_name";

        /// <summary>
        /// On an Asset Family, this is a comma-separated string of 0:many product codes.
        /// On a Product Page, this should be a discrete value.
        /// </summary>
        public const string ProductCode = "productcode_t";

        public const string ProductCodes = "product_code_sm";

        /// <summary>
        /// Only applicable for Product Pages (_templatename:"Product Page")
        /// </summary>
        public const string ProductEntitlementCode = "product_entitlement_code_t_en";

        public const string ProductTypes = "facetproducttype_sm";

        // Not used? All 
        public const string PublishedDate = "actual_publish_date_tdt";

        public const string Regions = "facetregions_sm";

        public const string ServiceAreasAndProducts = "facetproducts_sm";

        public const string Subtitle = "sub_title_t";

        public const string Summary = "summary_t";

        public const string TemplateName = "_templatename";

        public const string Title = "title_t";

        // Only needed when saving an update to Solr
        public const string UniqueId = "_uniqueid";

        public const string UpdateDate = "__smallupdateddate_tdt";

        public const string TopicTaxonomies = "facettopic_sm"; // Added for ISW-11495 to add Topics

    }
}
