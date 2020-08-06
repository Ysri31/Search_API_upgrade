using Informa.Insights.SearchApi.SolrConnector.Models;
using Serilog;
using SolrNet;
using SolrNet.Commands;
using SolrNet.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Informa.Insights.SearchApi.SolrConnector
{
    public class ContentUpdater
    {
        private readonly ISolrOperations<AllContent> _solrAllContent;
        private readonly ISolrOperations<PublishedContent> _solrPublishedContent;

        public ContentUpdater(ISolrOperations<AllContent> solrAllContent, ISolrOperations<PublishedContent> solrPublishedContent)
        {
            _solrAllContent = solrAllContent;
            _solrPublishedContent = solrPublishedContent;
        }

        #region Content Update

        public async Task<SolrUpdateResult> UpdateContentProductCodesAndAddOnCodes(string contentId, List<string> productCodes, List<string> addOnCodes)
        {
            // The update spec will be the same even if multiple docs are found
            var updateSpecs = CreateUpdateSpecs(productCodes, addOnCodes);
            var contentIdUpdated = false;

            // Web is the first priority
            var publishedDocs = await LookupPublishedSolrDocs(contentId);
            var masterDocs = await LookupMasterSolrDocs(contentId);

            // If we found nothing in either index, just quit
            if ((publishedDocs == null || !publishedDocs.Any()) && 
                (masterDocs == null || !masterDocs.Any()))
            {
                // assume not found
                return new SolrUpdateResult()
                {
                    ContentId = contentId,
                    Exists = false,
                    Updated = false
                };
            }

            if (publishedDocs != null)
            {
                foreach (var doc in publishedDocs)
                {
                    try
                    {
                        var updateSucceeded = await UpdatePublishedDoc(doc, updateSpecs);
                        contentIdUpdated = contentIdUpdated || updateSucceeded;
                    }
                    catch (Exception ex)
                    {
                        Log.Error(ex, $"Failed to update Solr doc. {ex.Message}");
                    }
                }
            }

            if (masterDocs != null)
            {
                foreach (var doc in masterDocs)
                {
                    try
                    {
                        var updateSucceeded = await UpdateMasterDoc(doc, updateSpecs);
                        contentIdUpdated = contentIdUpdated || updateSucceeded; // 0 = OK
                    }
                    catch (Exception ex)
                    {
                        Log.Error(ex, $"Failed to update Solr doc. {ex.Message}");
                    }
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
            var allContent = await LookupMasterSolrDocs(contentId);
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
        /// Uses the Master index for AllContent.
        /// Fetches the Solr(s) Doc for our <paramref name="contentId"/>
        /// so we can update it.
        /// </summary>
        /// <param name="contentId"></param>
        /// <returns></returns>
        private async Task<IEnumerable<AllContent>> LookupMasterSolrDocs(string contentId)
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
            catch (SolrConnectionException solrEx)
            {
                Log.Error(solrEx, $"Error calling Solr. Url:{solrEx.Url}");
                throw new Exception("Error calling Solr.", solrEx);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error querying Solr");
                // swallow the exception
                return null;
            }
        }

        /// <summary>
        /// Updates single document in the Master Solr Index (AllContent)
        /// </summary>
        /// <param name="doc"></param>
        /// <param name="updateSpecs"></param>
        /// <returns></returns>
        private async Task<bool> UpdateMasterDoc(AllContent doc, List<AtomicUpdateSpec> updateSpecs)
        {
            var updateResult = await _solrAllContent.AtomicUpdateAsync(doc, updateSpecs);
            // If one doc is updated, say we updated the content
            bool updateSucceeded = updateResult.Status == 0; // 0 = OK
            return updateSucceeded;
        }

        /// <summary>
        /// Uses the Web index for PublishedContent.
        /// Fetches the Solr(s) Doc for our <paramref name="contentId"/>
        /// so we can update it.
        /// </summary>
        /// <param name="contentId"></param>
        /// <returns></returns>
        private async Task<IEnumerable<PublishedContent>> LookupPublishedSolrDocs(string contentId)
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
                var results = await _solrPublishedContent.QueryAsync(q, SolrConfig.StandardQueryOptions);

                return results;
            }
            catch (SolrConnectionException solrEx)
            {
                Log.Error(solrEx, $"Error calling Solr. Url:{solrEx.Url}");
                throw new Exception("Error calling Solr.", solrEx);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error querying Solr");
                // swallow the exception
                return null;
            }
        }


        /// <summary>
        /// Updates single document in the Web Solr Index (PublishedContent)
        /// </summary>
        /// <param name="doc"></param>
        /// <param name="updateSpecs"></param>
        /// <returns></returns>
        private async Task<bool> UpdatePublishedDoc(PublishedContent doc, List<AtomicUpdateSpec> updateSpecs)
        {
            var updateResult = await _solrPublishedContent.AtomicUpdateAsync(doc, updateSpecs);
            // If one doc is updated, say we updated the content
            bool updateSucceeded = updateResult.Status == 0; // 0 = OK
            return updateSucceeded;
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
