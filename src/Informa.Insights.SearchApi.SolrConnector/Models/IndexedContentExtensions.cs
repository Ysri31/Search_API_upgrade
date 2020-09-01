using Newtonsoft.Json;
using Serilog;
using System;
using System.Linq;

namespace Informa.Insights.SearchApi.SolrConnector.Models
{
    public static class IndexedContentExtensions
    {
        /// <summary>
        /// True if all the required fields are present.
        /// </summary>
        /// <returns></returns>
        public static bool IsValidContent(this IndexedContent indexedContent)
        {
            // TODO: review this content
            if (string.IsNullOrEmpty(indexedContent.ArticleNumber) ||
                string.IsNullOrEmpty(indexedContent.TemplateName) ||
                string.IsNullOrEmpty(indexedContent.Title))
            {
                Log.Warning($"Invalid Solr result. {indexedContent.GetJson()}");
                return false;
            }
            return true;
        }

        /// <summary>
        /// True if all the required fields are present.
        /// </summary>
        /// <returns></returns>
        public static bool IsValidContent(this BasicSearchContent basicSearchContent)
        {
            // TODO: review this content
            if (string.IsNullOrEmpty(basicSearchContent.ArticleNumber) ||
                string.IsNullOrEmpty(basicSearchContent.TemplateName) ||
                string.IsNullOrEmpty(basicSearchContent.Title))
            {
                Log.Warning($"Invalid Solr result. {basicSearchContent.GetJson()}");
                return false;
            }
            return true;
        }

        /// <summary>
        /// True if all the required fields are present for a B2B result
        /// </summary>
        /// <returns></returns>
        public static bool IsValidB2BContent(this B2BIndexedContent indexedContent)
        {
            // TODO: review this content
            if (string.IsNullOrEmpty(indexedContent.ArticleNumber) ||
                string.IsNullOrEmpty(indexedContent.Title))
            {
                Log.Warning($"Invalid Solr result. {indexedContent.GetJson()}");
                return false;
            }
            return true;
        }
        
        /// <summary>
        /// True if all the required fields are present for a B2B result
        /// </summary>
        /// <returns></returns>
        public static bool IsValidB2BAssetContent(this B2BAssetContent indexedContent)
        {
            // TODO: review this content
            if (string.IsNullOrEmpty(indexedContent.ArticleNumber) ||
                string.IsNullOrEmpty(indexedContent.AssetsJson))
            {
                Log.Warning($"Invalid Solr result. {indexedContent.GetJson()}");
                return false;
            }
            return true;
        }

        public static string GetJson(this object obj)
        {
            var json = JsonConvert.SerializeObject(obj);
            return json;
        }
    }
}
