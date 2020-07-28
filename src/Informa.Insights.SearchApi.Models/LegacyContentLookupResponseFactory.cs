using System;
using System.Collections.Generic;
using System.Text;

namespace Informa.Insights.SearchApi.Models
{
    public partial class LegacyContentLookupResponse
    {
        public static LegacyContentLookupResponse SuccessfulResponse(List<LegacyContentLookupResult> contentLookupResults)
        {
            var response = new LegacyContentLookupResponse()
            {
                ContentLookupResults = contentLookupResults,
                Successful = true
            };
            return response;
        }

        public static LegacyContentLookupResponse UnsuccessfulResponse(string errorCode, string errorMessage)
        {
            var response = new LegacyContentLookupResponse()
            {
                Successful = false,
                ContentLookupResults = null,
                ErrorCode = errorCode,
                ErrorMessage = errorMessage
            };
            return response;
        }

    }
}
