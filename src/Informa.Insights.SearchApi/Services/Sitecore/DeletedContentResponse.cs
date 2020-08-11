using System;
using System.Collections.Generic;
using System.Linq;

namespace Informa.Insights.SearchApi.Services.Sitecore
{
    /// <summary>
    /// The response returned from the request to the Deleted Content API
    /// </summary>
    public class DeletedContentResponse
    {
        /// <summary>
        /// A list of sitecore content IDs that have been deleted
        /// </summary>
        public List<string> DeletedContent { get; set; }
    }
}
