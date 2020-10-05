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
