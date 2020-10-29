using SolrNet.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Informa.Insights.SearchApi.SolrConnector.Models
{
    /// <summary>
    /// Solr DTO for checking if a content ID exists
    /// </summary>
    public class LookupContent
    {
        /// <summary>
        /// Gets the list of fields to return when querying Solr for Legacy Content
        /// </summary>
        public static readonly ICollection<string> FieldList = new List<string>
        {
            SolrFieldNames.ContentId,
            SolrFieldNames.Title,
            SolrFieldNames.ContentType,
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
        /// Facet is used on Search page for filtering. 
        /// </summary>
        [SolrField(SolrFieldNames.ContentType)]
        public string ContentType { get; set; }

        /// <summary>
        /// Free content
        /// </summary>
        [SolrField(SolrFieldNames.Free)]
        public bool Free { get; set; }

        /// <summary>
        /// Free content with registration
        /// </summary>
        [SolrField(SolrFieldNames.FreeWithRegistration)]
        public bool FreeWithRegistration { get; set; }

    }
}
