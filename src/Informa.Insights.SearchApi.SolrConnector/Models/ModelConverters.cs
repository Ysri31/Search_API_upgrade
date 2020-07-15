using Informa.Insights.EntitlementsApi.Models;
using Informa.Insights.SearchApi.Models;
using Newtonsoft.Json.Linq;
using SolrNet;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Informa.Insights.SearchApi.SolrConnector.Models
{
    public static class ModelConverters
    {
        public static List<ContentResult> ConvertToContentResults(this SolrQueryResults<IndexedContent> results)
        {
            var contentResults = new List<ContentResult>();
            foreach (var result in results)
            {
                if (result.IsValidContent())
                {
                    contentResults.Add(new ContentResult()
                    {
                        //Author = result.Creator,
                        Author = result.Authors.FirstOrDefault(),
                        ContentId = result.ArticleNumber,
                        ContentType = result.TemplateName,
                        //Subtitle = result.Subtitle,
                        Title = result.Title,

                        //Name = result.Name,
                        //GUID = result.Group,
                        //Code = result.ArticleNumber,
                        //Status = result.WorkflowState
                    });
                }
                else
                {
                    Serilog.Log.Debug($"Skipping content: {result}");
                }
            }
            return contentResults;
        }

        public static List<ContentLookupResult> ConvertToContentLookupResults(this SolrQueryResults<IndexedContent> results)
        {
            var contentResults = results.Select(result =>
            new ContentLookupResult()
            {
                ContentId = result.ArticleNumber,
                Title = result.Name,
                Exists = true // The query will only return found objects
            }).ToList();

            return contentResults;
        }

        public static List<B2BUpdatedContent> ConvertToB2BUpdatedContent(this SolrQueryResults<IndexedContent> results)
        {
            var contentResults = new List<B2BUpdatedContent>();
            foreach (var result in results)
            {
                if (result.IsValidB2BContent())
                {
                    contentResults.Add(new B2BUpdatedContent()
                    {
                        ContentId = result.ArticleNumber,
                        Title = result.Name,
                        Subtitle = result.Subtitle,
                        Authors = result.Authors ?? new List<string>(),
                        Summary = result.Summary,
                        Body = result.Body,
                        ContentType = result.TemplateName,
                        Regions = result.Regions ?? new List<string>(),
                        Companies = result.Companies ?? new List<string>(),
                        PublishedDate = result.PublishedDate.ToISO8601_YYYYMMDD(),
                        ServiceAreas = result.ServiceAreas ?? new List<string>(),
                        FranceTelecomFacets = result.FranceTelecomFacets ?? new List<string>(),
                        Assets = result.AssetsJson,
                        IsParentArticle = result.IsParentArticle,
                        TempEntitlementCodes = result.TempEntitlementCodes,
                        Keywords = result.Keywords ?? new List<string>(),
                        ModifiedDate = result.ModifiedDate.ToISO8601_YYYYMMDD(),
                        TemplateName = result.TemplateName,
                        UpdateDate = result.UpdateDate.ToISO8601_YYYYMMDD()
                    });
                }
                else
                {
                    Serilog.Log.Debug($"Skipping content: {result}");
                }
            }
            return contentResults;
        }


        public static List<ExternalApplicationContent> ConvertToExternalApplicationContent(this SolrQueryResults<EntitlementContent> results, string externalAppName)
        {
            var contentResults = new List<ExternalApplicationContent>();
            foreach (var result in results)
            {
                // There may be more than one asset in each result
                foreach (var asset in result.GetExternalAssets(externalAppName))
                {
                    contentResults.Add(new ExternalApplicationContent()
                    {
                        ExternalApplicationContentId = asset.ExternalAppID,
                        InsightsAssetFamilyId = result.AssetFamilyID,
                        InsightsAssetId = result.PrimaryProductID,
                        InsightsProductId = string.Empty // see below
                        /*
                         * Vanderbijl, Leander
                         * For product id, you'll have to query that separately too - 
                         * for each asset family, get the first PRoduct ID that gave the user access 
                         * and then query for the product page that has that product id
                         * 
                         * (interested to know if we're actually storing product pages in solr... 
                         * if not, we might need to query from sitecore...)
                         */
                    });
                }
            }
            return contentResults;
        }

        /// <summary>
        /// Gets all the External Assets that match <paramref name="externalAppName"/>
        /// </summary>
        /// <param name="externalAppName"></param>
        /// <returns></returns>
        public static IEnumerable<ExternalAppAsset> GetExternalAssets(string assetsJson, string externalAppName)
        {
            var assets = JObject.Parse(assetsJson);
            var externalAppAssets = assets.Values()
                .Select(item => item.ToObject<ExternalAppAsset>())
                .Where(asset => externalAppName.Equals(asset.ExternalAppName, StringComparison.OrdinalIgnoreCase))
                .ToList();
            return externalAppAssets;
        }
    }
}
