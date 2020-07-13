using Informa.Insights.SearchApi.Models;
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


    }
}
