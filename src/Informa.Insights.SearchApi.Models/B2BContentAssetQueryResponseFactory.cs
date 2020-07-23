using System;
using System.Collections.Generic;
using System.Text;

namespace Informa.Insights.SearchApi.Models
{
    public partial class B2BContentAssetQueryResponse
    {
        public static B2BContentAssetQueryResponse SuccessfulResponse(List<B2BContentAssetResult> contentAssets)
        {
            var response = new B2BContentAssetQueryResponse()
            {
                B2bContentAssetResults = contentAssets,
                Successful = true
            };
            return response;
        }

        public static B2BContentAssetQueryResponse UnsuccessfulResponse(string errorCode, string errorMessage)
        {
            var response = new B2BContentAssetQueryResponse()
            {
                Successful = false,
                B2bContentAssetResults = null,
                ErrorCode = errorCode,
                ErrorMessage = errorMessage
            };
            return response;
        }

    }
}
