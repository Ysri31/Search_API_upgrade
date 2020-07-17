using SolrNet.Commands.Parameters;
using System;
using System.Collections.Generic;
using System.Text;

namespace Informa.Insights.SearchApi.SolrConnector
{
    public static class SolrConfig
    {
        /// <summary>
        /// Standard Query Options.
        /// Return up to 1000 results.
        /// </summary>
        public static readonly QueryOptions StandardQueryOptions = new QueryOptions()
        {
            Rows = 1000
        };
    }
}
