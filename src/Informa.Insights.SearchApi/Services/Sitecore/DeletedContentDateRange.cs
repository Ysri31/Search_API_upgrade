using System;
using System.Linq;

namespace Informa.Insights.SearchApi.Services.Sitecore
{
    /// <summary>
    /// Interface to just describe the start and end dates for 
    /// a search on deleted/unpublished content
    /// </summary>
    public class DeletedContentDateRange
    {
        /// <summary>
        /// Start date for search - YYYY-MM-DD
        /// </summary>
        public string StartDate { get; set; }
        /// <summary>
        /// End date for search - YYYY-MM-DD
        /// </summary>
        public string EndDate { get; set; }
    }
}
