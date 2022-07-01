using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Serilog;
using SolrNet.Attributes;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace Informa.Insights.SearchApi.SolrConnector.Models
{
    public class EntitlementContent
    {
        /// <summary>
        /// Gets the list of fields to return when querying Solr for Entitlement content
        /// </summary>
        public static readonly ICollection<string> FieldList = new List<string>
        {
            SolrFieldNames.ExternalAppNames,
            SolrFieldNames.ContentId,
            SolrFieldNames.AssetsJson
        };

        /// <summary>
        /// This contains zero or more external application names.
        /// Typically only 1
        /// </summary>
        [SolrField(SolrFieldNames.ExternalAppNames)]
        public List<string> ExternalAppName { get; set; }

        [SolrField(SolrFieldNames.ContentId)]
        public string AssetFamilyID { get; set; }

        //public string PrimaryProductID { get; }

        /// <summary>
        /// The details of any associated assets (such as a Trax dataset link)
        /// are stored as a JSON blob.
        /// Will contain <see cref="ExternalAppAsset"/>s
        /// </summary>
        [SolrField("assets_t")]
        public string AssetsJson { get; set; }

        /// <summary>
        /// Gets all the External Assets that match <paramref name="externalAppName"/>
        /// </summary>
        /// <param name="externalAppName"></param>
        /// <returns></returns>
        public IEnumerable<ExternalAppAsset> GetExternalAssets(string externalAppName)
        {
            return ModelConverters.GetExternalAssets(AssetsJson, externalAppName);
        }

        public string GetJson()
        {
            var json = JsonConvert.SerializeObject(this);
            return json;
        }
    }
}
