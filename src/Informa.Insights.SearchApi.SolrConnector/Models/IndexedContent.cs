using SolrNet.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mime;

namespace Informa.Insights.SearchApi.SolrConnector.Models
{
    public class IndexedContent
    {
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

        //[SolrField("sub_title_t_en")]
        //public string Subtitle { get; set; }

        /// <summary>
        /// Creator = Sitecore Creator (not necessarily the published author)
        /// </summary>
        [SolrField("_creator")]
        public string Creator { get; set; }

        //facetauthornames_sm is an array - use the first
        /// <summary>
        /// List of all the Authors
        /// </summary>
        [SolrField("facetauthornames_sm")]
        public List<string> Authors { get; set; }

        [SolrField("_templatename")]
        public string TemplateName { get; set; }

        //[SolrField("_fullpath")]
        //public string FullPath { get; set; }

        /// <summary>
        /// Sitecore ContentId
        /// </summary>
        [SolrField("article_number_t")]
        public string ArticleNumber { get; set; }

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
            if (string.IsNullOrEmpty(ArticleNumber) ||
                string.IsNullOrEmpty(TemplateName) ||
                string.IsNullOrEmpty(Name) ||
                Authors == null || !Authors.Any())
            {
                return false;
            }
            return true;
        }

    }
}
