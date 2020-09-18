using System;
using System.Linq;

namespace Informa.Insights.SearchApi.SolrConnector.Models
{
    /// <summary>
    /// POCO representation of the JSON used in Solr
    /// </summary>
    public class ExportedAsset
    {
        public string Type { get; set; }
        public string Name { get; set; }
        public string Url { get; set; }
        public string Extension { get; set; }
        public string Size { get; set; }
        public string MimeType { get; set; }
    }

}
