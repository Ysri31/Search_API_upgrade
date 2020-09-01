using Newtonsoft.Json;
using Serilog;
using SolrNet.Attributes;
using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Linq;
using System.Net.Mime;

namespace Informa.Insights.SearchApi.SolrConnector.Models
{
    /// <summary>
    /// Used to access published content in the Web index
    /// </summary>
    public class PublishedContent : IndexedContent
    {
    }

    /// <summary>
    /// Used to access all content, published, draft, etc. From the master index
    /// </summary>

    public class AllContent : IndexedContent
    {

    }

    /// <summary>
    /// This is based on the documentation at
    /// https://itmebusiness.atlassian.net/wiki/spaces/IPP/pages/1927053397/Sitecore+and+Solr+Index
    /// </summary>
    public abstract class IndexedContent
    {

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

        /// <summary>
        /// Body of Asset Family. This is the main content of Assetfamily
        /// </summary>
        [SolrField(SolrFieldNames.Body)]
        public string Body { get; set; }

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

        //Contentsubtype_s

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
        /// Taxonomy. Service Areas and Product names.
        /// Needs to be parsed.
        /// ex. [service area1, service area1|Product1, service area1|Product2, service area2, service area2|Product1]        /// </summary>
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

        [SolrField(SolrFieldNames.IsParentArticle)]
        public bool IsParentArticle { get; set; }

        /// <summary>
        /// This is the temporary field created to index PRODCODE.ENTITLEMENTCODE.
        /// This will be removed when EPMP starts indexing the data
        /// </summary>
        [SolrField("tbd_entitlementcodes_t")]
        public string TempEntitlementCodes { get; set; }

        /// <summary>
        /// TBD - Will probably be removed (2020-08-05)
        /// </summary>
        [SolrField("keywords_sm")]
        public List<string> Keywords { get; set; }

        /// <summary>
        /// The full sitecore unique ID.
        /// </summary>
        [SolrUniqueKey(SolrFieldNames.UniqueId)]
        public string UniqueId { get; set; }

        /// <summary>
        /// Sitecore GUID, but with dashes removed
        /// </summary>
        [SolrField(SolrFieldNames.Group)]
        public string Group { get; set; }

        /// <summary>
        /// Name = content title (sometimes)
        /// </summary>
        [SolrField(SolrFieldNames.Name)]
        public string Name { get; set; }

        /// <summary>
        /// Creator = Sitecore Creator (not necessarily the published author)
        /// </summary>
        [SolrField(SolrFieldNames.Creator)]
        public string Creator { get; set; }

        /// <summary>
        /// The type of template.
        /// "Asset Family", "Product Page", etc.
        /// </summary>
        [SolrField(SolrFieldNames.TemplateName)]
        public string TemplateName { get; set; }

        // All of the following fields are not documented

        [SolrField("_fullpath")]
        public string FullPath { get; set; }

        /// <summary>
        /// Sitecore Workflow State GUID.
        /// Will need to be looked up for real name
        /// </summary>
        [SolrField("__workflow_state")]
        public string WorkflowState { get; set; }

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

        /// <summary>
        /// Legacy Content ID - escenic_id_t
        /// </summary>
        [SolrField(SolrFieldNames.LegacyContentId)]
        public string LegacyContentId { get; set; }

        /// <summary>
        /// List of product codes
        /// </summary>
        [SolrField(SolrFieldNames.ProductCodes)]
        public List<string> ProductCodes { get; set; }

        /// <summary>
        /// List of add-on codes (aka entitlement codes)
        /// </summary>
        [SolrField(SolrFieldNames.AddonCodes)]
        public List<string> AddOnCodes { get; set; }

        /// <summary>
        /// Relative URL to the Asset Family page
        /// </summary>
        [SolrField(SolrFieldNames.CanonicalUrl)]
        public string CanonicalUrl { get; set; }

        /// <summary>
        /// List of External app names
        /// </summary>
        [SolrField(SolrFieldNames.ExternalAppNames)]
        public List<string> ExternalAppNames { get; set; }
    }
}

