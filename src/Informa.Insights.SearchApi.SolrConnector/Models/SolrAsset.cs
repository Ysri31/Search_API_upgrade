using System;
using System.Linq;

namespace Informa.Insights.SearchApi.SolrConnector.Models
{
    /// <summary>
    /// Base Asset, stored in JSON string as assets_t and assetimages_s in Solr
    /// </summary>
    public class SolrAsset
    {
        public string Name { get; set; }
        public string Url { get; set; }
        public string Type { get; set; }
        public string Extension { get; set; }
        public string MimeType { get; set; }
        public string DynamicName { get; set; }
    }
}
