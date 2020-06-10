using SolrNet.Attributes;
using System;

namespace SearchService.SolrConnector.Models
{
    public class IndexedContent
    {
        [SolrUniqueKey("id")]
        public string Id { get; set; }

        [SolrField("title")]
        public string Title { get; set; }

        [SolrField("subtitle")]
        public string Subtitle { get; set; }

        [SolrField("author")]
        public string Author { get; set; }

        [SolrField("content_type")]
        public string ContentType { get; set; }

        [SolrField("content_id")]
        public string ContentId { get; set; }
    }
}
