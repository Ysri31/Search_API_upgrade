using Newtonsoft.Json;
using Serilog;
using SolrNet.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mime;

namespace Informa.Insights.SearchApi.SolrConnector.Models
{
    public class EntitlementContent
    {
        
        public EntitlementContent()
        {
            
        }
    }
    /// <summary>
    /// This is based on the documentation at
    /// https://itmebusiness.atlassian.net/wiki/spaces/IPP/pages/1927053397/Sitecore+and+Solr+Index
    /// </summary>
    public class IndexedContent
    {
        /// <summary>
        /// Sitecore ContentId
        /// </summary>
        [SolrField("article_number_t")]
        public string ArticleNumber { get; set; }

        /// <summary>
        /// This has name of article as displayed on Assetfamily page
        /// </summary>
        [SolrField("title_t")]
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
        [SolrField("actual_published_date_tdt")]
        public DateTime PublishedDate { get; set; }

        /// <summary>
        /// Taxonomy. This will get moved to Product level. Its used in Search Results for filtering.
        /// </summary>
        [SolrField("facetservicearea_sm")]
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
        /// TBD
        /// </summary>
        [SolrField("keywords_sm")]
        public List<string> Keywords { get; set; }

        ///// <summary>
        ///// The full sitecore unique ID.
        ///// </summary>
        //[SolrUniqueKey("_uniqueid")]
        //public string UniqueId { get; set; }

        /// <summary>
        /// Sitecore GUID, but with dashes removed
        /// </summary>
        [SolrUniqueKey("_group")]
        public string Group { get; set; }

        /// <summary>
        /// Name = content title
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
        /// True if all the required fields are present.
        /// </summary>
        /// <returns></returns>
        public bool IsValidContent()
        {
            // TODO: review this content
            if (string.IsNullOrEmpty(ArticleNumber) ||
                string.IsNullOrEmpty(TemplateName) ||
                string.IsNullOrEmpty(Name) ||
                string.IsNullOrEmpty(Title) ||
                Authors == null || !Authors.Any())
            {
                Log.Warning($"Invalid Solr result. {GetJson()}");
                return false;
            }
            return true;
        }
        
        /// <summary>
        /// True if all the required fields are present for a B2B result
        /// </summary>
        /// <returns></returns>
        public bool IsValidB2BContent()
        {
            // TODO: review this content
            if (string.IsNullOrEmpty(ArticleNumber) ||
                string.IsNullOrEmpty(Title))
            {
                Log.Warning($"Invalid Solr result. {GetJson()}");
                return false;
            }
            return true;
        }

        public string GetJson()
        {
            var json = JsonConvert.SerializeObject(this);
            return json;
        }
    }
}
