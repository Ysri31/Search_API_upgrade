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
            var updateSpecs = new List<AtomicUpdateSpec>()
            {
                new AtomicUpdateSpec("productcode_t", AtomicUpdateType.Set, string.Join(",",productCodes)),
                new AtomicUpdateSpec("addon_code_sm", AtomicUpdateType.Set,addOnCodes.ToArray())
            };
            var parameters = new AtomicUpdateParameters();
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
                var updateResult = await _solrAllContent.AtomicUpdateAsync(doc, updateSpecs, parameters);
                // If one doc is updated, say we updated the content
                contentIdUpdated = contentIdUpdated || (updateResult.Status == 0); // 0 = OK
            }
            var result = new SolrUpdateResult()
            {
                ContentId = contentId,
                Exists = true,
                Updated = contentIdUpdated
            };
            return result;

        }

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

        #endregion
    }
}
