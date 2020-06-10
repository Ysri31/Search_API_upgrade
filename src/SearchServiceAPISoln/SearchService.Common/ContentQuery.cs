using System;
using System.Collections.Generic;

namespace SearchService.Common
{
    public class ContentQuery
    {
        public string SearchQuery { get; set; }
        public List<TaxonomyQueryList> Filters { get; set; }
    }
}
