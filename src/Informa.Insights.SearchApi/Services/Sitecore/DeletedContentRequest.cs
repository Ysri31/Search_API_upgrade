using Amazon.Runtime.Internal;
using Newtonsoft.Json;
using System;
using System.Linq;

namespace Informa.Insights.SearchApi.Services.Sitecore
{
    /// <summary>
    /// JSON object for submitting a Deleted Content request
    /// </summary>
    internal class DeletedContentRequest
    {
        private const string SITE_OMDIA = "Omdia";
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
        public string Site { get; set; } = SITE_OMDIA;

        /// <summary>
        /// Status = ???
        /// </summary>
        public string Status { get; set; }

        private DeletedContentRequest(string startDate, string endDate, string status)
        {
            StartDate = startDate;
            EndDate = endDate;
            Status = status;
        }
        internal static DeletedContentRequest Published(DeletedContentDateRange dateRange)
        {
            var request = new DeletedContentRequest(dateRange.StartDate, dateRange.EndDate, PublishStatus.Published);
            return request;
        }
        internal static DeletedContentRequest UnPublished(DeletedContentDateRange dateRange)
        {
            var request = new DeletedContentRequest(dateRange.StartDate, dateRange.EndDate, PublishStatus.UnPublished);
            return request;
        }
    }

    internal static class PublishStatus
    {
        public const string Published = "Published";
        public const string UnPublished = "UnPublished";
    }

}
