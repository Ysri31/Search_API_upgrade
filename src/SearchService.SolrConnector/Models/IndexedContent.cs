using SolrNet.Attributes;
using System;

namespace SearchService.SolrConnector.Models
{
    public class IndexedContent
    {
        [SolrUniqueKey("_uniqueid")]
        public string UniqueId { get; set; }

        [SolrField("_name")]
        public string Name { get; set; }

        [SolrField("subtitle")]
        public string Subtitle { get; set; }

        [SolrField("_creator")]
        public string Creator { get; set; }

        [SolrField("_templatename")]
        public string TemplateName { get; set; }

        [SolrField("_fullpath")]
        public string FullPath { get; set; }

        [SolrField("article_number_t")]
        public string ArticleNumber { get; set; }
    }
}
