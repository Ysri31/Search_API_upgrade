using System;
using System.Collections.Generic;
using System.Text;

namespace Informa.Insights.SearchApi.Models
{
    public partial class ContentLookupResponse
    {
        public static ContentLookupResponse SuccessfulResponse(List<ContentLookupResult> contentLookupResults)
        {
            var response = new ContentLookupResponse()
            {
                ContentLookupResults = contentLookupResults,
                Successful = true
            };
            return response;
        }

        public static ContentLookupResponse UnsuccessfulResponse(string errorCode, string errorMessage)
        {
            var response = new ContentLookupResponse()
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
