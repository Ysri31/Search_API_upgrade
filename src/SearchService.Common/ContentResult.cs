namespace SearchService.Common
{
    public class ContentResult
    {
        /// <summary>
        /// Sitecore Title, aka Name
        /// </summary>
        public string Title { get; set; }

        //public string Subtitle { get; set; }

        /// <summary>
        /// Author = Sitecore Creator
        /// </summary>
        public string Author { get; set; }

        /// <summary>
        /// Content Typ = Sitecore Template Name
        /// </summary>
        public string ContentType { get; set; }

        /// <summary>
        /// Sitecore ContentId, aka Code
        /// </summary>
        public string ContentId { get; set; }

        ///// <summary>
        ///// Sitecore GUID
        ///// </summary>
        //public string GUID { get; set; }

        ///// <summary>
        ///// Sitecore ContentId
        ///// </summary>
        //public string Code { get; set; }

        ///// <summary>
        ///// Sitecore Title
        ///// </summary>
        //public string Name { get; set; }

        ///// <summary>
        ///// Sitecore Status
        ///// </summary>
        //public string Status { get; set; }
    }
}
