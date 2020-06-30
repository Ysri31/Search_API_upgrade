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
                        Title = result.Name,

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
    }
}
