using SolrNet.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Informa.Insights.SearchApi.SolrConnector.Models
{
    /// <summary>
    /// Solr DTO for searching for B2B content
    /// </summary>
    public class B2BIndexedContent
    {
        /// <summary>
        /// Gets the list of fields to return when querying Solr for B2B Content
        /// </summary>
        public static readonly ICollection<string> FieldList = new List<string>
        {
            SolrFieldNames.ContentId,
            SolrFieldNames.Title,
            SolrFieldNames.Subtitle,
            SolrFieldNames.Authors,
            SolrFieldNames.Summary,
            //SolrFieldNames.Body,
            SolrFieldNames.ContentType,
            SolrFieldNames.Regions,
            SolrFieldNames.Companies,
            SolrFieldNames.PublishedDate,
            SolrFieldNames.ServiceAreasAndProducts,
            SolrFieldNames.FranceTelecomFacets,
            SolrFieldNames.AssetsJson,
            SolrFieldNames.SecureVideosJson,
            SolrFieldNames.AssetImagesJson,
            SolrFieldNames.AssetFamilyExportJson,
            SolrFieldNames.ModifiedDate,
            SolrFieldNames.TemplateName,
            SolrFieldNames.UpdateDate,
            SolrFieldNames.HotTopics,
            SolrFieldNames.TopicTaxonomies,
            SolrFieldNames.ProductTypes,
            SolrFieldNames.DonotExport,
            //SolrFieldNames.CanonicalUrl, // IPP-5673 Canonical URL no longer exists in Solr
            SolrFieldNames.ContentSubtype,
            SolrFieldNames.Free,
            SolrFieldNames.FreeWithRegistration
        };

      
        /// <summary>
        /// Sitecore ContentId
        /// </summary>
        [SolrField(SolrFieldNames.ContentId)]
        public string ArticleNumber { get; set; }

        /// <summary>
        /// This has name of article as displayed on Assetfamily page
        /// </summary>
        [SolrField(SolrFieldNames.Title)]
        public string Title { get; set; }

        /// <summary>
        /// Displayed on Hero banner of the AssetFamily page
        /// </summary>
        [SolrField(SolrFieldNames.Subtitle)]
        public string Subtitle { get; set; }

        /// <summary>
        /// List of all the Authors.
        /// Search page has facets to filter data on authors. 
        /// </summary>
        [SolrField(SolrFieldNames.Authors)]
        public List<string> Authors { get; set; }

        /// <summary>
        /// Summary is displayed on AssetFamily pages and also for Features listing component
        /// </summary>
        [SolrField(SolrFieldNames.Summary)]
        public string Summary { get; set; }

        ///// <summary>
        ///// Body of Asset Family. This is the main content of Asset Family
        ///// </summary>
        //[SolrField(SolrFieldNames.Body)]
        //public string Body { get; set; }

        /// <summary>
        /// Facet is used on Search page for filtering. 
        /// </summary>
        [SolrField(SolrFieldNames.ContentType)]
        public string ContentType { get; set; }

        /// <summary>
        /// Content subtype
        /// </summary>
        [SolrField(SolrFieldNames.ContentSubtype)]
        public string ContentSubtype { get; set; }

        /// <summary>
        /// Taxonomy. To be used for filtering search results
        /// </summary>
        [SolrField(SolrFieldNames.Regions)]
        public List<string> Regions { get; set; }

        /// <summary>
        /// Taxonomy. Not in use on Search filtering as of now
        /// </summary>
        [SolrField(SolrFieldNames.Companies)]
        public List<string> Companies { get; set; }

        /// <summary>
        /// Used for Date based filtering on Search page
        /// </summary>
        [SolrField(SolrFieldNames.PublishedDate)]
        public DateTime PublishedDate { get; set; }

        /// <summary>
        /// Used for ExportAsset filtering on Search page
        /// </summary>
        [SolrField(SolrFieldNames.DonotExport)]
        public Boolean DonotExport { get; set; }

        /// <summary>
        /// Taxonomy. Service Areas and Product names.
        /// Needs to be parsed.
        /// ex. [service area1, service area1|Product1, service area1|Product2, service area2, service area2|Product1]
        /// </summary>
        [SolrField(SolrFieldNames.ServiceAreasAndProducts)]
        public List<string> ServiceAreasAndProducts { get; set; }

        /// <summary>
        /// Taxonomy. Specific to France Telecom
        /// </summary>
        [SolrField(SolrFieldNames.FranceTelecomFacets)]
        public List<string> FranceTelecomFacets { get; set; }

        /// <summary>
        /// This has the JSON with assets links and its metadata. 
        /// Used to display search results. 
        /// JSON contains media-id, displayname, actual size in kb , mime/type
        /// </summary>
        [SolrField(SolrFieldNames.AssetsJson)]
        public string AssetsJson { get; set; }

        /// <summary>
        /// This has the JSON with Word and PDF exports.
        /// JSON contains media-id, displayname, actual size in kb , mime/type
        /// </summary>
        [SolrField(SolrFieldNames.AssetFamilyExportJson)]
        public string AssetFamilyExportJson { get; set; }

        /// <summary>
        /// This has the JSON with for HTML image assets links and its metadata. 
        /// </summary>
        [SolrField(SolrFieldNames.AssetImagesJson)]
        public string AssetImagesJson { get; set; }

        /// <summary>
        /// This has the JSON with for HTML image assets links and its metadata. 
        /// </summary>
        [SolrField(SolrFieldNames.SecureVideosJson)]
        public string SecureVideosJson { get; set; }

        /// <summary>
        /// The type of template.
        /// "Asset Family", "Product Page", etc.
        /// </summary>
        [SolrField(SolrFieldNames.TemplateName)]
        public string TemplateName { get; set; }

        /// <summary>
        /// Date when the content was modified
        /// </summary>
        [SolrField(SolrFieldNames.ModifiedDate)]
        public DateTime ModifiedDate { get; set; }

        /// <summary>
        /// Date when the content was last updated.
        /// </summary>
        [SolrField(SolrFieldNames.UpdateDate)]
        public DateTime UpdateDate { get; set; }

        /// <summary>
        /// List of Hot Topics
        /// </summary>
        [SolrField(SolrFieldNames.HotTopics)]
        public List<string> HotTopics { get; set; }

        /// <summary>
        /// List of Product Types
        /// </summary>
        [SolrField(SolrFieldNames.ProductTypes)]
        public List<string> ProductTypes { get; set; }

        // IPP-5673 Canonical URL no longer exists in Solr
        ///// <summary>
        ///// Relative URL to the Asset Family page
        ///// </summary>
        //[SolrField(SolrFieldNames.CanonicalUrl)]
        //public string CanonicalUrl { get; set; }

        /// <summary>
        /// Topic Taxanomy
        /// </summary>
        [SolrField(SolrFieldNames.TopicTaxonomies)]
        public List<string> Topics { get; set; }

        [SolrField(SolrFieldNames.Free)]
        public Boolean Free { get; set; }

        [SolrField(SolrFieldNames.FreeWithRegistration)]
        public Boolean FreeWithRegistration { get; set; }

    }
}
