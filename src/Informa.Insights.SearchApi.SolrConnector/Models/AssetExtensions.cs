using Informa.Insights.SearchApi.Models;
using System;
using System.Linq;

namespace Informa.Insights.SearchApi.SolrConnector.Models
{
    public static class AssetExtensions
    {
        public static bool IsValid(this Asset asset)
        {
            if (asset == null ||
                string.IsNullOrEmpty(asset.Name) ||
                string.IsNullOrEmpty(asset.Extension) ||
                string.IsNullOrEmpty(asset.Url))
            {
                return false;
            }

            return true;
        }
    }
}
