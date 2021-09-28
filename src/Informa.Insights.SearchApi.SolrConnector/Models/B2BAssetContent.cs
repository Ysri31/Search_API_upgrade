using SolrNet.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Informa.Insights.SearchApi.SolrConnector.Models
{
    /// <summary>
    /// Solr DTO for searching for B2B content assets
    /// </summary>
    public class B2BAssetContent
    {
        /// <summary>
        /// Gets the list of fields to return when querying Solr for B2B Assets
        /// </summary>
        public static readonly ICollection<string> FieldList = new List<string>
        {
            SolrFieldNames.ContentId,
            SolrFieldNames.ArticlePath,
            SolrFieldNames.AssetsJson,
            SolrFieldNames.AssetImagesJson,
            SolrFieldNames.AssetFamilyExportJson,
            SolrFieldNames.SecureVideosJson,
            SolrFieldNames.DonotExport
        };

        /// <summary>
        /// Sitecore ContentId
        /// </summary>
        [SolrField(SolrFieldNames.ContentId)]
        public string ArticleNumber { get; set; }

        /// <summary>
        /// Full path to the article in Sitecore - used to download the rendered HTML
        /// </summary>
        [SolrField(SolrFieldNames.ArticlePath)]
        public string ArticlePath { get; set; }

        /// <summary>
        /// This has the JSON with assets links and its metadata. 
        /// Used to display search results. 
        /// JSON contains media-id, displayname, actual size in kb , mime/type
        /// </summary>
        [SolrField(SolrFieldNames.AssetsJson)]
        public string AssetsJson { get; set; }

        /// <summary>
        /// This has the JSON with Word and PDF exports.
        /// JSON contains media-id, displayname, actual size in kb , mime/type
        /// </summary>
        [SolrField(SolrFieldNames.AssetFamilyExportJson)]
        public string AssetFamilyExportJson { get; set; }

        /// <summary>
        /// This has the JSON with assets links and its metadata. 
        /// Used to display search results. 
        /// JSON contains media-id, displayname, actual size in kb , mime/type
        /// </summary>
        [SolrField(SolrFieldNames.AssetImagesJson)]
        public string AssetImagesJson { get; set; }

        /// <summary>
        /// This has the JSON with Secure Video assets links and its metadata. 
        /// JSON contains media-id, displayname, actual size in kb , mime/type
        /// </summary>
        [SolrField(SolrFieldNames.SecureVideosJson)]
        public string SecureVideosJson { get; set; }

        /// <summary>
        /// Used for ExportAsset filtering on Search page
        /// </summary>
        [SolrField(SolrFieldNames.DonotExport)]
        public Boolean DonotExportb { get; set; }

    }
}
