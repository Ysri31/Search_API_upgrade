using System;
using System.Collections.Generic;
using System.Linq;

namespace Informa.Insights.SearchApi.SolrConnector.Models
{
    /// <summary>
    /// Details for a link to an external app asset, such as a Trax Dataset.
    /// This is parsed from the Assets field
    /// </summary>
    public class ExternalAppAsset : SolrAsset
    {
        public string ExternalAppName { get; set; }
        //public string ExternalAppUrlTemplate { get; set; }
        public string ExternalAppID => this.ParseTraxDatasetId();
    }

    /// <summary>
    /// Base Asset, stored in JSON string as assets_s and assetimages_s in Solr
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

    /// <summary>
    /// The blob of JSON stored in the assets_s field
    /// </summary>
    public class AssetJson
    {
        /// <summary>
        /// Because someone wanted to name an array 'asset' and not 'assets'
        /// </summary>
        public List<ExternalAppAsset> Asset { get; set; }
    }
}
