# Informa.Insights.SearchApi.Client.Api.TaxonomyApi

All URIs are relative to *https://api.insights.com/v1*

Method | HTTP request | Description
------------- | ------------- | -------------
[**TaxonomyGet**](TaxonomyApi.md#taxonomyget) | **GET** /taxonomy | 
[**TaxonomyTaxonomyIdGet**](TaxonomyApi.md#taxonomytaxonomyidget) | **GET** /taxonomy/{taxonomyId} | 


<a name="taxonomyget"></a>
# **TaxonomyGet**
> TaxonomyResponse TaxonomyGet ()



return a list of taxonomy labels

### Example
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using Informa.Insights.SearchApi.Client.Api;
using Informa.Insights.SearchApi.Client.Client;
using Informa.Insights.SearchApi.Client.Model;

namespace Example
{
    public class TaxonomyGetExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://api.insights.com/v1";
            // Configure OAuth2 access token for authorization: cmscontent_auth
            config.AccessToken = "YOUR_ACCESS_TOKEN";

            var apiInstance = new TaxonomyApi(config);

            try
            {
                TaxonomyResponse result = apiInstance.TaxonomyGet();
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling TaxonomyApi.TaxonomyGet: " + e.Message );
                Debug.Print("Status Code: "+ e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

### Parameters
This endpoint does not need any parameter.

### Return type

[**TaxonomyResponse**](TaxonomyResponse.md)

### Authorization

[cmscontent_auth](../README.md#cmscontent_auth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json

### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Response for getting a list of taxonomies |  -  |
| **0** | Unspecific error |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a name="taxonomytaxonomyidget"></a>
# **TaxonomyTaxonomyIdGet**
> TaxonomyValuesResponse TaxonomyTaxonomyIdGet (int taxonomyId)



returns a set of available filter options for the filter type

### Example
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using Informa.Insights.SearchApi.Client.Api;
using Informa.Insights.SearchApi.Client.Client;
using Informa.Insights.SearchApi.Client.Model;

namespace Example
{
    public class TaxonomyTaxonomyIdGetExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://api.insights.com/v1";
            // Configure OAuth2 access token for authorization: cmscontent_auth
            config.AccessToken = "YOUR_ACCESS_TOKEN";

            var apiInstance = new TaxonomyApi(config);
            var taxonomyId = 56;  // int | 

            try
            {
                TaxonomyValuesResponse result = apiInstance.TaxonomyTaxonomyIdGet(taxonomyId);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling TaxonomyApi.TaxonomyTaxonomyIdGet: " + e.Message );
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
 **taxonomyId** | **int**|  | 

### Return type

[**TaxonomyValuesResponse**](TaxonomyValuesResponse.md)

### Authorization

[cmscontent_auth](../README.md#cmscontent_auth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json

### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Response for getting list of filter options |  -  |
| **0** | Unspecific error |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

