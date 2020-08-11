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
        [SolrField("sub_title_t")]
        public string Subtitle { get; set; }

        /// <summary>
        /// List of all the Authors.
        /// Search page has facets to filter data on authors. 
        /// </summary>
        [SolrField("facetauthornames_sm")]
        public List<string> Authors { get; set; }

        /// <summary>
        /// Summary is displayed on AssetFamily pages and also for Features listing component
        /// </summary>
        [SolrField("summary_t")]
        public string Summary { get; set; }

        /// <summary>
        /// Body of Asset Family. This is the main content of Assetfamily
        /// </summary>
        [SolrField("body_t")]
        public string Body { get; set; }

        /// <summary>
        /// Facet is used on Search page for filtering. 
        /// </summary>
        [SolrField("facetcontenttype_s")]
        public string ContentType { get; set; }
        
        /// <summary>
        /// Content subtype
        /// </summary>
        [SolrField("Contentsubtype_s")]
        public string ContentSubtype { get; set; }

        //Contentsubtype_s

        /// <summary>
        /// Taxonomy. To be used for filtering search results
        /// </summary>
        [SolrField("facetregions_sm")]
        public List<string> Regions { get; set; }

        /// <summary>
        /// Taxonomy. Not in use on Search filtering as of now
        /// </summary>
        [SolrField("facetcompanies_sm")]
        public List<string> Companies { get; set; }

        /// <summary>
        /// Used for Date based filtering on Search page
        /// </summary>
        [SolrField("actual_publish_date_tdt")]
        public DateTime PublishedDate { get; set; }

        /// <summary>
        /// Taxonomy. This will get moved to Product level. Its used in Search Results for filtering.
        /// </summary>
        [SolrField("facetservicearea_sm")] // will change to facetproducts_sm
        public List<string> ServiceAreas { get; set; }

        /// <summary>
        /// Taxonomy. Specific to France Telecom
        /// </summary>
        [SolrField("facetfrancetelecom_sm")]
        public List<string> FranceTelecomFacets { get; set; }

        /// <summary>
        /// This has the JSON with assets links and its metadata. 
        /// Used to display search results. 
        /// JSON contains media-id, displayname, actual size in kb , mime/type
        /// </summary>
        [SolrField("assets_s")]
        public string AssetsJson { get; set; }

        [SolrField("isparentarticle_b")]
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
        [SolrUniqueKey("_uniqueid")]
        public string UniqueId { get; set; }

        /// <summary>
        /// Sitecore GUID, but with dashes removed
        /// </summary>
        [SolrField("_group")]
        public string Group { get; set; }

        /// <summary>
        /// Name = content title (sometimes)
        /// </summary>
        [SolrField("_name")]
        public string Name { get; set; }

        /// <summary>
        /// Creator = Sitecore Creator (not necessarily the published author)
        /// </summary>
        [SolrField("_creator")]
        public string Creator { get; set; }

        // All of the following fields are not documented

        [SolrField("_templatename")]
        public string TemplateName { get; set; }

        [SolrField("_fullpath")]
        public string FullPath { get; set; }

        /// <summary>
        /// Sitecore Workflow State GUID.
        /// Will need to be looked up for real name
        /// </summary>
        [SolrField("__workflow_state")]
        public string WorkflowState { get; set; }

        //[SolrField("searchpublicationcode_s")]
        //public string SearchPublicationCode { get; set; }

        [SolrField("modified_date_tdt")]
        public DateTime ModifiedDate { get; set; }

        [SolrField("__smallupdateddate_tdt")]
        public DateTime UpdateDate { get; set; }

        /// <summary>
        /// List of Hot Topics
        /// </summary>
        [SolrField("facethottopics_sm")]
        public List<string> HotTopics { get; set; }

        /// <summary>
        /// List of Product Types
        /// </summary>
        [SolrField("facetproducttype_sm")]
        public List<string> ProductTypes { get; set; }

        /// <summary>
        /// Legacy Content ID - escenic_id_t
        /// </summary>
        [SolrField("escenic_id_t")]
        public string LegacyContentId { get; set; }

        /// <summary>
        /// List of product codes
        /// </summary>
        [SolrField(SolrFieldNames.ProductCodes)]
        public List<string> ProductCodes { get; set; }

        /// <summary>
        /// List of products
        /// </summary>
        //TODO: this needs to be updated to have a valid mapping
        //[SolrField("product_code_sm")]
        public List<string> Products { get; }

        /// <summary>
        /// List of add-on codes (aka entitlement codes)
        /// </summary>
        [SolrField(SolrFieldNames.AddonCodes)]
        public List<string> AddOnCodes { get; set; }

        /// <summary>
        /// Relative URL to the Asset Family page
        /// </summary>
        [SolrField("articlenumberurl_s")]
        public string CanonicalUrl { get; set; }

        /// <summary>
        /// List of External app names
        /// </summary>
        [SolrField(SolrFieldNames.ExternalAppNames)]
        public List<string> ExternalAppNames { get; set; }
    }
}

