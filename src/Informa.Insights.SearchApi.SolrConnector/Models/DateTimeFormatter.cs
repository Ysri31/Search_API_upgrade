using System;
using System.Collections.Generic;
using System.Text;

namespace Informa.Insights.SearchApi.SolrConnector.Models
{
    static class DateTimeFormatter
    {
        public static string ToISO8601(this DateTime value)
        {
            return value.ToString("O");
        }
    }
}
