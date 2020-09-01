using Newtonsoft.Json;
using SolrNet.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Informa.Insights.SearchApi.SolrConnector.Models
{
    public class AllUpdatableContent : UpdatableContent
    {

    }
    public class PublishedUpdatableContent : UpdatableContent
    {
        

    }
    public class UpdatableContent
    {
        /// <summary>
        /// Gets the list of fields to return when querying Solr for content 
        /// to update the Product Code and/or Addon codes
        /// </summary>
        public static readonly ICollection<string> FieldList = new List<string>
        {
            SolrFieldNames.ContentId,
            SolrFieldNames.UniqueId,
            SolrFieldNames.ProductCodes,
            SolrFieldNames.AddonCodes
        };

        /// <summary>
        /// Sitecore ContentId
        /// </summary>
        [SolrField(SolrFieldNames.ContentId)]
        public string ArticleNumber { get; set; }

        /// <summary>
        /// List of product codes
        /// </summary>
        [SolrField(SolrFieldNames.ProductCodes)]
        public List<string> ProductCodes { get; set; }

        /// <summary>
        /// List of add-on codes (aka entitlement codes)
        /// </summary>
        [SolrField(SolrFieldNames.AddonCodes)]
        public List<string> AddOnCodes { get; set; }

        /// <summary>
        /// The full sitecore unique ID.
        /// </summary>
        [SolrUniqueKey(SolrFieldNames.UniqueId)]
        public string UniqueId { get; set; }

        public string GetJson()
        {
            var json = JsonConvert.SerializeObject(this);
            return json;
        }
    }
}
