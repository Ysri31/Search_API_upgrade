using SolrNet.Attributes;
using System;

namespace SearchService.SolrConnector.Models
{
    public class IndexedContent
    {
        /// <summary>
        /// The full sitecore unique ID.
        /// </summary>
        [SolrUniqueKey("_uniqueid")]
        public string UniqueId { get; set; }
        
        /// <summary>
        /// GUID but with dashes removed
        /// </summary>
        [SolrUniqueKey("_group")]
        public string Group { get; set; }

        /// <summary>
        /// Name = content title
        /// </summary>
        [SolrField("_name")]
        public string Name { get; set; }

        [SolrField("sub_title_t_en")]
        public string Subtitle { get; set; }

        /// <summary>
        /// Creator = Author?
        /// </summary>
        [SolrField("_creator")]
        public string Creator { get; set; }


        [SolrField("_templatename")]
        public string TemplateName { get; set; }

        [SolrField("_fullpath")]
        public string FullPath { get; set; }

        [SolrField("article_number_t")]
        public string ArticleNumber { get; set; }

        [SolrField("__workflow_state")]
        public string WorkflowState { get; set; }

        [SolrField("searchpublicationcode_s")]
        public string SearchPublicationCode { get; set; }

    }
}
