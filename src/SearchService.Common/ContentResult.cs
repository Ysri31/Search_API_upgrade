namespace SearchService.Common
{
    public class ContentResult
    {
        //public string Title { get; set; }
        //public string Subtitle { get; set; }
        //public string Author { get; set; }
        //public string ContentType { get; set; }
        //public string ContentId { get; set; }

        /// <summary>
        /// Sitecore GUID
        /// </summary>
        public string GUID { get; set; }

        /// <summary>
        /// Sitecore ContentId
        /// </summary>
        public string Code { get; set; }

        /// <summary>
        /// Sitecore Title
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Sitecore Status
        /// </summary>
        public string Status { get; set; }
    }
}
