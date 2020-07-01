using System;
using System.Collections.Generic;
using System.Text;

namespace Informa.Insights.SearchApi.SolrConnector.Models
{
    static class DateTimeFormatter
    {
        /// <summary>
        /// Formats the date and time in ISO 8601 format with "Z" at the end.
        /// Required format for Solr queries
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static string ToISO8601Zulu(this DateTime value)
        {
            return value.ToString("yyyy-MM-ddTHH:mm:ssZ");
        }

        /// <summary>
        /// Formats the date and time in ISO 8601 format
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static string ToISO8601_YYYYMMDD(this DateTime value)
        {
            return value.ToString("yyyy-MM-dd");
        }
    }
}
