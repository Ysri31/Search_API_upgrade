# Informa.Insights.EntitlementsApi.Client.Api.EntitlementsApi

All URIs are relative to *https://api.insights.com/v1/web/entitlements*

Method | HTTP request | Description
------------- | ------------- | -------------
[**DeliverysourceDeliverySourceIdContentsPost**](EntitlementsApi.md#deliverysourcedeliverysourceidcontentspost) | **POST** /deliverysource/{deliverySourceId}/contents | 


<a name="deliverysourcedeliverysourceidcontentspost"></a>
# **DeliverysourceDeliverySourceIdContentsPost**
> GetEntitledContentResponse DeliverysourceDeliverySourceIdContentsPost (string deliverySourceId, GetEntitledContentRequest getEntitledContentRequest = null)



### Example
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using Informa.Insights.EntitlementsApi.Client.Api;
using Informa.Insights.EntitlementsApi.Client.Client;
using Informa.Insights.EntitlementsApi.Client.Model;

namespace Example
{
    public class DeliverysourceDeliverySourceIdContentsPostExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://api.insights.com/v1/web/entitlements";
            // Configure OAuth2 access token for authorization: insights_entitlements_auth
            config.AccessToken = "YOUR_ACCESS_TOKEN";

            var apiInstance = new EntitlementsApi(config);
            var deliverySourceId = deliverySourceId_example;  // string | 
            var getEntitledContentRequest = new GetEntitledContentRequest(); // GetEntitledContentRequest |  (optional) 

            try
            {
                GetEntitledContentResponse result = apiInstance.DeliverysourceDeliverySourceIdContentsPost(deliverySourceId, getEntitledContentRequest);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling EntitlementsApi.DeliverysourceDeliverySourceIdContentsPost: " + e.Message );
                Debug.Print("Status Code: "+ e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

### Parameters

Name | Type | Description  | Notes
------------- | ------------- | ------------- | -------------
 **deliverySourceId** | **string**|  | 
 **getEntitledContentRequest** | [**GetEntitledContentRequest**](GetEntitledContentRequest.md)|  | [optional] 

### Return type

[**GetEntitledContentResponse**](GetEntitledContentResponse.md)

### Authorization

[insights_entitlements_auth](../README.md#insights_entitlements_auth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json

### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Response object for GetEntitlementsRequest |  -  |
| **0** | Unspecific error |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

