using Informa.Insights.SearchApi.Models;
using Informa.Insights.SearchApi.SolrConnector.Models;
using Newtonsoft.Json;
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
        private readonly ISolrOperations<AllUpdatableContent> _solrAllContent;
        private readonly ISolrOperations<PublishedUpdatableContent> _solrPublishedContent;

        public ContentUpdater(ISolrOperations<AllUpdatableContent> solrAllContent, ISolrOperations<PublishedUpdatableContent> solrPublishedContent)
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
                try
                {
                    // Do one commit after all the changes are submitted
                    await _solrPublishedContent.CommitAsync();
                }
                catch (Exception ex)
                {
                    Log.Error(ex, $"Failed to commit Solr updates. {ex.Message}");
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
                try
                {
                    // Do one commit after all the changes are submitted
                    await _solrAllContent.CommitAsync();
                }
                catch (Exception ex)
                {
                    Log.Error(ex, $"Failed to commit Solr updates. {ex.Message}");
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
                ProductCodes = ac.ProductCodes
            });
            return contentEntitlements;
        }

        /*
        /// <summary>
        /// FOR TEST PURPOSES ONLY.
        /// I need to put some test data in for Trax and Forecaster
        /// </summary>
        /// <param name="contentId"></param>
        /// <param name="externalAppName"></param>
        /// <param name="externalAppAsset"></param>
        /// <returns></returns>
        public async Task<SolrUpdateResult> UpdateContentExternalApps(string contentId, string externalAppName, ExternalAppAsset externalAppAsset)
        {
            // Web is the first priority
            var publishedDocs = await LookupPublishedSolrDocs(contentId);
            var masterDocs = await LookupMasterSolrDocs(contentId);

            var contentIdUpdated = false;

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
                        var updateSpecs = CreateExternalAppUpdateSpecs(externalAppName, externalAppAsset, doc);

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
                        var updateSpecs = CreateExternalAppUpdateSpecs(externalAppName, externalAppAsset, doc);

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

        */
        #endregion

        #region Private helper methods

        /// <summary>
        /// Uses the Master index for AllContent.
        /// Fetches the Solr(s) Doc for our <paramref name="contentId"/>
        /// so we can update it.
        /// </summary>
        /// <param name="contentId"></param>
        /// <returns></returns>
        private async Task<IEnumerable<AllUpdatableContent>> LookupMasterSolrDocs(string contentId)
        {
            // Must search for something
            if (string.IsNullOrWhiteSpace(contentId))
            {
                return null;
            }

            try
            {
                var trimmedQuery = contentId.Trim();
                var q = new SolrQueryByField(SolrFieldNames.ContentId, trimmedQuery);
                var results = await _solrAllContent.QueryAsync(q, SolrConfig.UpdatableContentQueryOptions);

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
        private async Task<bool> UpdateMasterDoc(AllUpdatableContent doc, List<AtomicUpdateSpec> updateSpecs)
        {
            var parameters = new AtomicUpdateParameters()
            {
                CommitWithin = 1000
            };
            var updateResult = await _solrAllContent.AtomicUpdateAsync(doc, updateSpecs, parameters);
            //await _solrAllContent.CommitAsync();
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
        private async Task<IEnumerable<PublishedUpdatableContent>> LookupPublishedSolrDocs(string contentId)
        {
            // Must search for something
            if (string.IsNullOrWhiteSpace(contentId))
            {
                return null;
            }

            try
            {
                var trimmedQuery = contentId.Trim();
                var q = new SolrQueryByField(SolrFieldNames.ContentId, trimmedQuery);
                var results = await _solrPublishedContent.QueryAsync(q, SolrConfig.UpdatableContentQueryOptions);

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
        private async Task<bool> UpdatePublishedDoc(PublishedUpdatableContent doc, List<AtomicUpdateSpec> updateSpecs)
        {
            var parameters = new AtomicUpdateParameters()
            {
                CommitWithin = 1000
            };

            var updateResult = await _solrPublishedContent.AtomicUpdateAsync(doc, updateSpecs, parameters);
            //await _solrPublishedContent.CommitAsync();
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
            string[] productCodesArray;
            if ((productCodes != null) && productCodes.Any(pc => !string.IsNullOrWhiteSpace(pc)))
            {
                productCodesArray = productCodes.ToArray();
            }
            else
            {
                productCodesArray = null;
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
                    new AtomicUpdateSpec(SolrFieldNames.ProductCodes, AtomicUpdateType.Set, productCodesArray),
                    new AtomicUpdateSpec(SolrFieldNames.AddonCodes, AtomicUpdateType.Set, addOnCodesArray)
                };
            return updateSpecs;
        }

        /*
        //FOR TEST PURPOSES ONLY.
        // I need to put some test data in for Trax and Forecaster
        private static List<AtomicUpdateSpec> CreateExternalAppUpdateSpecs(string externalAppName, ExternalAppAsset externalAppAsset, UpdatableContent doc)
        {
            var externalAppNames = doc.ExternalAppNames ?? new List<string>();
            if (!externalAppNames.Contains(externalAppName))
            {
                externalAppNames.Add(externalAppName);
            }

            AssetJson assetsJson;
            if (!string.IsNullOrEmpty(doc.AssetsJson))
            {
                assetsJson = JsonConvert.DeserializeObject<AssetJson>(doc.AssetsJson);
            }
            else
            {
                assetsJson = new AssetJson();
            }
            if (assetsJson.Asset == null)
            {
                assetsJson.Asset = new List<ExternalAppAsset>();
            }

            if (!assetsJson.Asset.Any(a => a.ExternalAppName.Equals(externalAppName)))
            {
                assetsJson.Asset.Add(externalAppAsset);
            }

            var updateSpecs = new List<AtomicUpdateSpec>()
            {
                new AtomicUpdateSpec(SolrFieldNames.ExternalAppNames, AtomicUpdateType.Set, externalAppNames.ToArray()),
                new AtomicUpdateSpec("assets_s", AtomicUpdateType.Set, JsonConvert.SerializeObject(assetsJson))
            };
            return updateSpecs;
        }

        */

        #endregion

    }
}
