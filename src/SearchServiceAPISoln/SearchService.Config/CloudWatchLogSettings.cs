using System;

namespace SearchService.Config
{
    public class CloudWatchLogSettings
    {
        public string Region { get; set; }
        public string LogGroupName { get; set; }
        public string LogStreamPrefix { get; set; }
    }
}
