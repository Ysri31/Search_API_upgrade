using Newtonsoft.Json;
using System;
using System.Linq;

namespace Informa.Insights.SearchApi.Services.Sitecore
{
    /// <summary>
    /// JSON object for submitting a Deleted Content request
    /// </summary>
    public class DeletedContentRequest
    {
        /// <summary>
        /// Start date for search - YYYY-MM-DD
        /// </summary>
        public string StartDate { get; set; }
        /// <summary>
        /// End date for search - YYYY-MM-DD
        /// </summary>
        public string EndDate { get; set; }

        /// <summary>
        /// Site = "omdia"?
        /// </summary>
        public string Site { get; set; } = "omdia";

    }
}
