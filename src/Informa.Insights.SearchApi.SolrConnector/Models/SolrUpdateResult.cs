using SolrNet.Commands.Replication;

namespace Informa.Insights.SearchApi.SolrConnector
{
    public class SolrUpdateResult
    {
        public string ContentId { get; set; }
        public bool Exists { get; set; }
        public bool Updated { get; set; }
    }
}
