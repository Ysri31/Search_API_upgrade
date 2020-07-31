using Informa.Insights.SearchApi.SolrConnector.Models;
using Serilog;
using SolrNet;
using SolrNet.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Informa.Insights.SearchApi.SolrConnector
{
    public class ContentUpdater
    {
        private readonly ISolrOperations<AllContent> _solrAllContent;

        public ContentUpdater(ISolrOperations<AllContent> solrAllContent)
        {
            _solrAllContent = solrAllContent;
        }

        #region Content Update

        public async Task<SolrUpdateResult> UpdateContentProductCodesAndAddOnCodes(string contentId, List<string> productCodes, List<string> addOnCodes)
        {
            var updateSpecs = CreateUpdateSpecs(productCodes, addOnCodes);

            // can potentially match more than one doc
            var docs = await LookupSolrDoc(contentId);
            if (docs == null || !docs.Any())
            {
                // assume not found
                return new SolrUpdateResult()
                {
                    ContentId = contentId,
                    Exists = false,
                    Updated = false
                };
            }

            var contentIdUpdated = false;
            foreach (var doc in docs)
            {
                try
                {
                    var updateResult = await _solrAllContent.AtomicUpdateAsync(doc, updateSpecs);
                    // If one doc is updated, say we updated the content
                    contentIdUpdated = contentIdUpdated || (updateResult.Status == 0); // 0 = OK
                }
                catch (Exception ex)
                {
                    Log.Error(ex, $"Failed to update Solr doc. {ex.Message}");
                }
            }
            var result = new SolrUpdateResult()
            {
                ContentId = contentId,
                Exists = true,
                Updated = contentIdUpdated
            };
            return result;

        }

        public async Task<IEnumerable<ContentEntitlement>> GetContentEntitlements(string contentId)
        {
            var allContent = await LookupSolrDoc(contentId);
            var contentEntitlements = allContent.Select(ac =>
            new ContentEntitlement()
            {
                ContentId = ac.ArticleNumber,
                AddOnCodes = ac.AddOnCodes,
                ProductCodes = ac.ProductCodes?.Split(',').ToList()
            });
            return contentEntitlements;
        }

        #endregion

        #region Private helper methods

        /// <summary>
        /// Fetches the Solr Doc for our <paramref name="contentId"/>
        /// so we can update it
        /// </summary>
        /// <param name="contentId"></param>
        /// <returns></returns>
        private async Task<IEnumerable<AllContent>> LookupSolrDoc(string contentId)
        {
            // Must search for something
            if (string.IsNullOrWhiteSpace(contentId))
            {
                return null;
            }

            try
            {
                var trimmedQuery = contentId.Trim();
                var q = new SolrQueryByField("article_number_t", trimmedQuery);
                var results = await _solrAllContent.QueryAsync(q, SolrConfig.StandardQueryOptions);

                return results;
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error querying Solr");
                // swallow the exception
                return null;
            }
        }

        /// <summary>
        /// Formats the <paramref name="productCodes"/> and <paramref name="addOnCodes"/>
        /// for a Solr Atomic Update that will SET both fields.
        /// </summary>
        /// <param name="productCodes"></param>
        /// <param name="addOnCodes"></param>
        /// <returns></returns>
        private static List<AtomicUpdateSpec> CreateUpdateSpecs(List<string> productCodes, List<string> addOnCodes)
        {
            string productCodeUpdateString;
            if ((productCodes != null) && productCodes.Any(pc => !string.IsNullOrWhiteSpace(pc)))
            {
                productCodeUpdateString = string.Join(",", productCodes);
            }
            else
            {
                productCodeUpdateString = null;
            }
            string[] addOnCodesArray;
            if ((addOnCodes != null) && addOnCodes.Any(aoc => !string.IsNullOrWhiteSpace(aoc)))
            {
                addOnCodesArray = addOnCodes.ToArray();
            }
            else
            {
                addOnCodesArray = null;
            }
            var updateSpecs = new List<AtomicUpdateSpec>()
                {
                    new AtomicUpdateSpec("productcode_t", AtomicUpdateType.Set, productCodeUpdateString),
                    new AtomicUpdateSpec("addon_code_sm", AtomicUpdateType.Set, addOnCodesArray)
                };
            return updateSpecs;
        }


        #endregion

    }
}
