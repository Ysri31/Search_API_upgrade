using SolrNet.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Informa.Insights.SearchApi.SolrConnector.Models
{
    /// <summary>
    /// Solr DTO for looking up content by Legacy ID
    /// </summary>
    public class LegacyLookupContent
    {
        /// <summary>
        /// Gets the list of fields to return when querying Solr for Legacy Content
        /// </summary>
        public static readonly ICollection<string> FieldList = new List<string>
        {
            SolrFieldNames.ContentId,
            SolrFieldNames.Title,
            SolrFieldNames.LegacyContentId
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
        /// Legacy Content ID - escenic_id_t
        /// </summary>
        [SolrField(SolrFieldNames.LegacyContentId)]
        public string LegacyContentId { get; set; }

    }
}
