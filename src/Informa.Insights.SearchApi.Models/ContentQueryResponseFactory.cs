using System;
using System.Collections.Generic;
using System.Text;

namespace Informa.Insights.SearchApi.Models
{
    public partial class ContentQueryResponse
    {
        public static ContentQueryResponse SuccessfulResponse(List<ContentResult> contentResults)
        {
            var response = new ContentQueryResponse()
            {
                ContentResults = contentResults,
                Successful = true
            };
            return response;
        }

        public static ContentQueryResponse UnsuccessfulResponse(string errorCode, string errorMessage)
        {
            var response = new ContentQueryResponse()
            {
                Successful = false,
                ContentResults = null,
                ErrorCode = errorCode,
                ErrorMessage = errorMessage
            };
            return response;
        }

    }
}
