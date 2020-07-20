using System;
using System.Collections.Generic;
using System.Text;

namespace Informa.Insights.SearchApi.Models
{
    public partial class B2BContentQueryResponse
    {
        public static B2BContentQueryResponse SuccessfulResponse(B2BContentResults contentResults)
        {
            var response = new B2BContentQueryResponse()
            {
                B2bContentResults = contentResults,
                Successful = true
            };
            return response;
        }
        public static B2BContentQueryResponse UnsuccessfulResponse(string errorCode, string errorMessage)
        {
            var response = new B2BContentQueryResponse()
            {
                Successful = false,
                B2bContentResults = null,
                ErrorCode = errorCode,
                ErrorMessage = errorMessage
            };
            return response;
        }

    }
}
