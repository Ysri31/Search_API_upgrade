using SolrNet.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Informa.Insights.SearchApi.SolrConnector.Models
{
    /// <summary>
    /// Solr DTO for searching for content
    /// </summary>
    public class BasicSearchContent
    {
        /// <summary>
        /// Gets the list of fields to return when querying Solr for B2B Assets
        /// </summary>
        public static readonly ICollection<string> FieldList = new List<string>
        {
            SolrFieldNames.ContentId,
            SolrFieldNames.Authors,
            SolrFieldNames.ContentType,
            SolrFieldNames.Free,
            SolrFieldNames.FreeWithRegistration,
            SolrFieldNames.Title,
            SolrFieldNames.TemplateName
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
        /// List of all the Authors.
        /// Search page has facets to filter data on authors. 
        /// </summary>
        [SolrField(SolrFieldNames.Authors)]
        public List<string> Authors { get; set; }

        /// <summary>
        /// Facet is used on Search page for filtering. 
        /// </summary>
        [SolrField(SolrFieldNames.ContentType)]
        public string ContentType { get; set; }

        /// <summary>
        /// The type of template.
        /// "Asset Family", "Product Page", etc.
        /// </summary>
        [SolrField(SolrFieldNames.TemplateName)]
        public string TemplateName { get; set; }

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
