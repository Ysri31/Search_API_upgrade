using System;
using System.Linq;

namespace Informa.Insights.SearchApi.SolrConnector.Models
{
    /// <summary>
    /// Details for a link to an external app asset, such as a Trax Dataset.
    /// This is parsed from the Assets field
    /// </summary>
    public class ExternalAppAsset
    {
        public string Name { get; set; }
        public string Url { get; set; }
        public string Type { get; set; }
        public string ExternalAppName { get; set; }
        public string ExternalAppUrlTemplate { get; set; }
        public string ExternalAppID { get; set; }
    }
}
