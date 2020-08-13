using Serilog;
using System;
using System.Linq;

namespace Informa.Insights.SearchApi.SolrConnector.Models
{
    /// <summary>
    /// Constant strings for Trax and Forecaster app names.
    /// Extension method to parse Trax Dataset ID.
    /// </summary>
    public static class ExternalApps
    {
        /// <summary>
        /// "Trax"
        /// </summary>
        public const string TRAX = "Trax";

        /// <summary>
        /// "Forecaster"
        /// </summary>
        public const string FORECASTER = "Forecaster";

        public static string ParseTraxDatasetId(this ExternalAppAsset asset)
        {
            const string dsIDQueryString = "dsid=";
            // This only works for Trax assets
            string lowerUrl = asset?.Url?.ToLower() ?? string.Empty;
            if (asset == null ||
                string.IsNullOrEmpty(asset?.Url) ||
                string.IsNullOrEmpty(asset.ExternalAppName) ||
                !TRAX.Equals(asset.ExternalAppName, StringComparison.OrdinalIgnoreCase) ||
                !lowerUrl.Contains(dsIDQueryString) ||
                lowerUrl.EndsWith(dsIDQueryString))
            {
                return default;
            }

            var dsId = asset.Url.Substring(lowerUrl.IndexOf(dsIDQueryString) + dsIDQueryString.Length);
            return dsId;
        }

        internal static string GetSafeAppName(string deliverySourceId)
        {
            if (string.IsNullOrEmpty(deliverySourceId))
            {
                return string.Empty;
            }

            var trimmedAppName = deliverySourceId.Trim();
            if (TRAX.Equals(trimmedAppName, StringComparison.OrdinalIgnoreCase))
            {
                return TRAX;
            }
            else if (FORECASTER.Equals(trimmedAppName, StringComparison.OrdinalIgnoreCase))
            {
                return FORECASTER;
            }
            Log.Error($"Unknown external app name: '{deliverySourceId}'");
            return string.Empty;
        }
    }
}
