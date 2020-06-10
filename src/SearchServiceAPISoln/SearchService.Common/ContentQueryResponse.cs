using System;
using System.Collections.Generic;

namespace SearchService.Common
{
    public class ContentQueryResponse
    {
        public List<ContentResult> ContentResults { get; set; } = new List<ContentResult>();

        /// <summary>
        /// Creates a new response with empty <see cref="ContentResults"/>.
        /// </summary>
        public ContentQueryResponse()
        {
        }

        /// <summary>
        /// Creates a new response with the specified <paramref name="contentResults"/>.
        /// </summary>
        /// <param name="contentResults"></param>
        public ContentQueryResponse(IEnumerable<ContentResult> contentResults)
        {
            ContentResults.AddRange(contentResults);
        }
    }
}
