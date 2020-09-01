using SolrNet.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Informa.Insights.SearchApi.SolrConnector.Models
{
    /// <summary>
    /// Solr DTO for searching for deleted content
    /// </summary>
    public class DeletedContent
    {
        /// <summary>
        /// Gets the list of fields to return when querying Solr for Deleted content
        /// </summary>
        public static readonly ICollection<string> FieldList = new List<string>
        {
            SolrFieldNames.ContentId
        };

        /// <summary>
        /// Sitecore ContentId
        /// </summary>
        [SolrField(SolrFieldNames.ContentId)]
        public string ArticleNumber { get; set; }

    }
}
