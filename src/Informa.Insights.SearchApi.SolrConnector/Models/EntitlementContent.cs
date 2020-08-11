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
        /// This contains zero or more external application names.
        /// Typically only 1
        /// </summary>
        [SolrField(SolrFieldNames.ExternalAppNames)]
        public List<string> ExternalAppName { get; set; }

        [SolrField(SolrFieldNames.ContentId)]
        public string AssetFamilyID { get; set; }

        public string PrimaryProductID { get; }

        /// <summary>
        /// The details of any associated assets (such as a Trax dataset link)
        /// are stored as a JSON blob.
        /// Will contain <see cref="ExternalAppAsset"/>s
        /// </summary>
        [SolrField("assets_s")]
        public string AssetsJson { get; set; }

        public bool HasExternalAssets()
        {
            try
            {
                var assets = JObject.Parse(AssetsJson);
                if (assets == null)
                {
                    return false;
                }

                // TODO: implement something
                return true;
            }
            catch (Exception ex)
            {
                Log.Warning($"Unable to parse Assets Json.\nError: {ex.Message}\n AssetsJson:\n{AssetsJson}");
                return false;
            }
        }

        /// <summary>
        /// Gets all the External Assets that match <paramref name="externalAppName"/>
        /// </summary>
        /// <param name="externalAppName"></param>
        /// <returns></returns>
        public IEnumerable<ExternalAppAsset> GetExternalAssets(string externalAppName)
        {
            return ModelConverters.GetExternalAssets(AssetsJson, externalAppName);
        }

        /// <summary>
        /// True if all the required fields are present.
        /// </summary>
        /// <returns></returns>
        public bool IsValidContent()
        {
            // TODO: review this content
            if (false)
            {
                Log.Warning($"Invalid Solr result. {GetJson()}");
                return false;
            }
            return true;
        }

        public string GetJson()
        {
            var json = JsonConvert.SerializeObject(this);
            return json;
        }
    }
}
