using System;
using System.Collections.Generic;
using System.Text;

namespace Informa.Insights.SearchApi.SolrConnector.Models
{
    public class ContentEntitlement
    {
        public string ContentId { get; set; }
        public List<string> ProductCodes { get; set; }
        public List<string> AddOnCodes { get; set; }
    }
}
