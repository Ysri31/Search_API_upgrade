using Informa.Insights.EntitlementsApi.Models;
using Informa.Insights.SearchApi.Models;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Serilog;
using SolrNet;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;

namespace Informa.Insights.SearchApi.SolrConnector.Models
{
    public static class ModelConverters
    {
        public static List<ContentResult> ConvertToContentResults(this SolrQueryResults<BasicSearchContent> results)
        {
            var contentResults = new List<ContentResult>();
            foreach (var result in results)
            {
                if (result.IsValidContent())
                {
                    contentResults.Add(new ContentResult()
                    {
                        //Solr Authors could be empty, and would then be null. Only need 1st author
                        Author = result.Authors?.FirstOrDefault(),
                        ContentId = result.ArticleNumber,
                        ContentType = result.ContentType, // NOTE: Was previously returning result.TemplateName,
                        //Subtitle = result.Subtitle,
                        Title = result.Title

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

        public static List<ContentLookupResult> ConvertToContentLookupResults(this SolrQueryResults<LookupContent> results)
        {
            var contentResults = results.Select(result =>
            new ContentLookupResult()
            {
                ContentId = result.ArticleNumber,
                Title = result.Title,
                Exists = true, // The query will only return found objects
                ContentType = result.ContentType,
                Free = result.Free,
                FreeWithRegistration = result.FreeWithRegistration
            }).ToList();

            return contentResults;
        }

        public static List<LegacyContentLookupResult> ConvertToLegacyContentLookupResults(this SolrQueryResults<LegacyLookupContent> results)
        {
            var contentResults = results.Select(result =>
            new LegacyContentLookupResult()
            {
                LegacyContentId = result.LegacyContentId,
                ContentId = result.ArticleNumber,
                Title = result.Title,
                Exists = true // The query will only return found objects
            }).ToList();

            return contentResults;
        }

        public static List<B2BUpdatedContent> ConvertToB2BUpdatedContent(this SolrQueryResults<B2BIndexedContent> results, string  baseOmdiaUrl)
        {
            var contentResults = new List<B2BUpdatedContent>();
            foreach (var result in results)
            {
                if (result.IsValidB2BContent())
                {
                    contentResults.Add(new B2BUpdatedContent()
                    {
                        ContentId = result.ArticleNumber,
                        Title = result.Title,
                        Subtitle = result.Subtitle,
                        Authors = result.Authors ?? new List<string>(),
                        Summary = result.Summary,
                        //Body = result.Body,
                        ContentType = result.ContentType,
                        Regions = result.Regions ?? new List<string>(),
                        Companies = result.Companies ?? new List<string>(),
                        PublishedDate = result.PublishedDate.ToISO8601_YYYYMMDD(),
                        ServiceAreas = ParseServiceAreas(result.ServiceAreasAndProducts),
                        FranceTelecomFacets = result.FranceTelecomFacets ?? new List<string>(),
                        Assets = GetAssets(result.AssetsJson, result.AssetFamilyExportJson, result.SecureVideosJson, result.DonotExport),
                        ImageAssets = GetAssets(result.AssetImagesJson),
                        //IsParentArticle = result.IsParentArticle,
                        //TempEntitlementCodes = result.TempEntitlementCodes,
                        //Keywords = result.Keywords ?? new List<string>(),
                        ModifiedDate = result.ModifiedDate.ToISO8601_YYYYMMDD(),
                        TemplateName = result.TemplateName,
                        UpdateDate = result.UpdateDate.ToISO8601_YYYYMMDD(),
                        HotTopics = result.HotTopics,
                        ProductTypes = result.ProductTypes,
                        CanonicalUrl = BuildCanonicalUrl(result, baseOmdiaUrl),
                        ContentSubtype = result.ContentSubtype,
                        Products = ParseProductNames(result.ServiceAreasAndProducts),
                        Topics = result.Topics ?? new List<string>(),
                        // Added Free fields for ISW-11584
                        Free = result.Free,
                        FreeWithRegistration = result.FreeWithRegistration
                    });
                }
                else
                {
                    Serilog.Log.Debug($"Skipping content: {result}");
                }
            }
            return contentResults;
        }

        private static string BuildCanonicalUrl(B2BIndexedContent result, string baseOmdiaUrl)
        {
            return BuildCanonicalUrl(result.Title, result.ArticleNumber, baseOmdiaUrl);
        }

        public static string BuildCanonicalUrl(string title, string articleNumber, string baseOmdiaUrl)
        {
            //var safeTitle = title.Replace(" ", "-").ToLower();
            //// now remove any unicode
            //var saferTitle = safeTitle.RemoveUnicodeCharacters();

            //var fullUrl = $"{baseOmdiaUrl}/{articleNumber}/{saferTitle}";
            //return fullUrl;
            var newCanonicalUrl = BuildCanonicalUrl(articleNumber, baseOmdiaUrl);
            return newCanonicalUrl;
        }
        /// <summary>
        /// Returns only the article number in the URL
        /// </summary>
        /// <param name="articleNumber"></param>
        /// <param name="baseOmdiaUrl"></param>
        /// <returns></returns>
        public static string BuildCanonicalUrl(string articleNumber, string baseOmdiaUrl)
        {
            var fullUrl = $"{baseOmdiaUrl}/{articleNumber}";
            return fullUrl;
        }

        private static string RemoveUnicodeCharacters(this string safeTitle)
        {
            return new string(safeTitle.Where(c => c <= sbyte.MaxValue).ToArray());
        }

        public static List<B2BDeletedContent> ConvertToB2BDeletedContent(this SolrQueryResults<DeletedContent> solrDeletedResults)
        {
            if (solrDeletedResults == null || !solrDeletedResults.Any())
            {
                return new List<B2BDeletedContent>();
            }

            var deletedContent = solrDeletedResults?.Select(content =>
                new B2BDeletedContent()
                {
                    ContentId = content.ArticleNumber
                }
            ).ToList();

            return deletedContent;
        }

        public static List<B2BContentAssetResult> ConvertToB2BContentAssetResults(this SolrQueryResults<B2BAssetContent> results)
        {
            var contentAssetResults = new List<B2BContentAssetResult>();
            foreach (var result in results)
            {
                if (result.IsValidB2BAssetContent())
                {
                    contentAssetResults.Add(new B2BContentAssetResult()
                    {
                        ContentId = result.ArticleNumber,
                        ArticlePath = result.ArticlePath,
                        Assets = GetAssets(result.AssetsJson, result.AssetFamilyExportJson, result.SecureVideosJson, result.DonotExport),
                        ImageAssets = GetAssets(result.AssetImagesJson)
                    });
                }
                else
                {
                    Serilog.Log.Debug($"Skipping content: {result}");
                }
            }
            return contentAssetResults;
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
                        InsightsAssetFamilyId = result.AssetFamilyID
                        //InsightsAssetId = result.PrimaryProductID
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
            if (assetsJson == null)
            {
                return new List<ExternalAppAsset>();
            }
            var assetJson = JsonConvert.DeserializeObject<AssetJson>(assetsJson);
            if (assetJson.Asset == null || !assetJson.Asset.Any())
            {
                return new List<ExternalAppAsset>();
            }
            var appAssets = assetJson.Asset?
                .Where(asset => externalAppName.Equals(asset.ExternalAppName, StringComparison.OrdinalIgnoreCase))
                .ToList();
            return appAssets;
        }

        /// <summary>
        /// Converts the Solr Assets JSON AND Asset Family Exports Assets into a collection of <see cref="Asset"/>s.
        /// </summary>
        /// <returns></returns>
        /// <param name="secureVideosJson"></param>
        public static List<Asset> GetAssets(string assetsJson, string assetFamilyExportJson, string secureVideosJson, Boolean donotexport)
        {
            var primaryAssets = GetAssets(assetsJson);

           /* Modified By adarsh on 24 sep 2021 */

            if (!donotexport)
            {               
                primaryAssets.AddRange(GetExportedAssets(assetFamilyExportJson));
            }

            if (!string.IsNullOrEmpty(secureVideosJson))
            {
                var secureVideosAssets = GetAssets(secureVideosJson);
                primaryAssets.AddRange(secureVideosAssets);
            }
            return primaryAssets;
        }

        /// <summary>
        /// Converts the Solr Assets JSON into a collection of <see cref="Asset"/>s.
        /// </summary>
        /// <returns></returns>
        public static List<Asset> GetAssets(string assetsJson)
        {
            if (string.IsNullOrEmpty(assetsJson))
            {
                return new List<Asset>();
            }
            var assetsJObject = JObject.Parse(assetsJson);
            if (assetsJObject == null)
            {
                return new List<Asset>();
            }
            var assetArray = assetsJObject.Values().FirstOrDefault();
            if (assetArray == null)
            {
                return new List<Asset>();
            }
            var assets = assetArray.ToObject<List<Asset>>();
            if (assets == null)
            {
                return new List<Asset>();
            }
            var validAssets = assets.Where(a => a.IsValid()).ToList();
            return validAssets;
        }

        /// <summary>
        /// Converts the Solr Assets JSON into a collection of <see cref="Asset"/>s.
        /// </summary>
        /// <returns></returns>
        public static List<Asset> GetExportedAssets(string exportedAssetsJson)
        {
            if (string.IsNullOrEmpty(exportedAssetsJson))
            {
                return new List<Asset>();
            }
            var assetsJObject = JObject.Parse(exportedAssetsJson);
            if (assetsJObject == null)
            {
                return new List<Asset>();
            }
            var assetArray = assetsJObject.Values().FirstOrDefault();
            if (assetArray == null)
            {
                return new List<Asset>();
            }
            var exportedAssets = assetArray.ToObject<List<ExportedAsset>>();
            if (exportedAssets == null)
            {
                return new List<Asset>();
            }
            var assets = exportedAssets.ConvertToAssets();
            var validAssets = assets.Where(a => a.IsValid()).ToList();
            return validAssets;
        }

        public static List<Asset> ConvertToAssets(this List<ExportedAsset> exportedAssets)
        {
            var assets = exportedAssets.Select(exportedAsset => new Asset()
            {
                Name = exportedAsset.Name,
                Extension = string.IsNullOrEmpty(exportedAsset.Extension)
                                    ? MimeTypeAssistant.GetExtension(exportedAsset.MimeType)
                                    : exportedAsset.Extension,
                Size = exportedAsset.Size,
                Url = exportedAsset.Url,
                ExportedContent = true
            }).ToList();
            return assets;
        }

        /// <summary>
        /// Takes the combined values and returns a distinct list of service areas
        /// </summary>
        /// <param name="serviceAreasAndProducts"></param>
        /// <returns></returns>
        public static List<string> ParseServiceAreas(IEnumerable<string> serviceAreasAndProducts)
        {
            // ex. [service area1, service area1|Product1, service area1|Product2, service area2, service area2|Product1]
            try
            {
                if (serviceAreasAndProducts == null || !serviceAreasAndProducts.Any())
                {
                    return new List<string>();
                }
                // Each service area will be listed on its own
                // so we can exclude any that don't have a |
                var serviceAreas = serviceAreasAndProducts.Where(sap => !sap.Contains('|'));
                if (serviceAreas == null || !serviceAreas.Any())
                {
                    return new List<string>();
                }
                return serviceAreas.Distinct().ToList();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Failed to parse service areas");
                return new List<string>();
            }
        }

        /// <summary>
        /// Takes the combined values and returns a distinct list of product names
        /// </summary>
        /// <param name="serviceAreasAndProducts"></param>
        /// <returns></returns>
        public static List<string> ParseProductNames(IEnumerable<string> serviceAreasAndProducts)
        {
            // ex. [service area1, service area1|Product1, service area1|Product2, service area2, service area2|Product1]
            try
            {
                if (serviceAreasAndProducts == null || !serviceAreasAndProducts.Any())
                {
                    return new List<string>();
                }
                // Each service area will be listed on its own
                // so we can exclude any that don't have a |
                var products = serviceAreasAndProducts.Where(sap => sap.Contains('|')).Select(sap => sap.Split('|')[1]);
                if (products == null || !products.Any())
                {
                    return new List<string>();
                }
                return products.Distinct().ToList();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Failed to parse product names");
                return new List<string>();
            }
        }
    }
}
