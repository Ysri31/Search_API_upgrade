using System;
using System.Collections.Generic;
using System.Text;

namespace Informa.Insights.SearchApi.SolrConnector.Config
{
    public class SolrConnectorConfig
    {
        /// <summary>
        /// The base URL for the Omdia website. Used for building the Canonical URL
        /// </summary>
        public string BaseOmdiaUrl { get; set; }
        public string IgnoreAddOnCodes { get; set; }
    }
}
