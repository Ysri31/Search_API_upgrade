# Informa.Insights.SearchApi.Client.Api.SearchApi

All URIs are relative to *https://api.insights.com/v1*

Method | HTTP request | Description
------------- | ------------- | -------------
[**B2bContentAssetsPost**](SearchApi.md#b2bcontentassetspost) | **POST** /b2bContentAssets | 
[**B2bSearchPost**](SearchApi.md#b2bsearchpost) | **POST** /b2bSearch | 
[**LookupLegacyContentLegacyContentIdGet**](SearchApi.md#lookuplegacycontentlegacycontentidget) | **GET** /lookupLegacyContent/{legacyContentId} | 
[**LookupLegacyContentPost**](SearchApi.md#lookuplegacycontentpost) | **POST** /lookupLegacyContent | 
[**LookupPost**](SearchApi.md#lookuppost) | **POST** /lookup | 
[**SearchPost**](SearchApi.md#searchpost) | **POST** /search | 
[**UpdateContentPost**](SearchApi.md#updatecontentpost) | **POST** /updateContent | 
[**UpdateContentsPost**](SearchApi.md#updatecontentspost) | **POST** /updateContents | 


<a name="b2bcontentassetspost"></a>
# **B2bContentAssetsPost**
> B2BContentAssetQueryResponse B2bContentAssetsPost (B2BContentAssetQuery b2BContentAssetQuery = null)



### Example
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using Informa.Insights.SearchApi.Client.Api;
using Informa.Insights.SearchApi.Client.Client;
using Informa.Insights.SearchApi.Client.Model;

namespace Example
{
    public class B2bContentAssetsPostExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://api.insights.com/v1";
            // Configure OAuth2 access token for authorization: cmscontent_auth
            config.AccessToken = "YOUR_ACCESS_TOKEN";

            var apiInstance = new SearchApi(config);
            var b2BContentAssetQuery = new B2BContentAssetQuery(); // B2BContentAssetQuery |  (optional) 

            try
            {
                B2BContentAssetQueryResponse result = apiInstance.B2bContentAssetsPost(b2BContentAssetQuery);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling SearchApi.B2bContentAssetsPost: " + e.Message );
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
 **b2BContentAssetQuery** | [**B2BContentAssetQuery**](B2BContentAssetQuery.md)|  | [optional] 

### Return type

[**B2BContentAssetQueryResponse**](B2BContentAssetQueryResponse.md)

### Authorization

[cmscontent_auth](../README.md#cmscontent_auth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json

### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Response object for B2BContentAssetQuery |  -  |
| **0** | Unspecific error |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a name="b2bsearchpost"></a>
# **B2bSearchPost**
> B2BContentQueryResponse B2bSearchPost (B2BContentQuery b2BContentQuery = null)



### Example
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using Informa.Insights.SearchApi.Client.Api;
using Informa.Insights.SearchApi.Client.Client;
using Informa.Insights.SearchApi.Client.Model;

namespace Example
{
    public class B2bSearchPostExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://api.insights.com/v1";
            // Configure OAuth2 access token for authorization: cmscontent_auth
            config.AccessToken = "YOUR_ACCESS_TOKEN";

            var apiInstance = new SearchApi(config);
            var b2BContentQuery = new B2BContentQuery(); // B2BContentQuery |  (optional) 

            try
            {
                B2BContentQueryResponse result = apiInstance.B2bSearchPost(b2BContentQuery);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling SearchApi.B2bSearchPost: " + e.Message );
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
 **b2BContentQuery** | [**B2BContentQuery**](B2BContentQuery.md)|  | [optional] 

### Return type

[**B2BContentQueryResponse**](B2BContentQueryResponse.md)

### Authorization

[cmscontent_auth](../README.md#cmscontent_auth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json

### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Response object for B2BContentQuery |  -  |
| **0** | Unspecific error |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a name="lookuplegacycontentlegacycontentidget"></a>
# **LookupLegacyContentLegacyContentIdGet**
> LegacyContentLookupResponse LookupLegacyContentLegacyContentIdGet (string legacyContentId)



Looks up new Content ID for a legacyContentId

### Example
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using Informa.Insights.SearchApi.Client.Api;
using Informa.Insights.SearchApi.Client.Client;
using Informa.Insights.SearchApi.Client.Model;

namespace Example
{
    public class LookupLegacyContentLegacyContentIdGetExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://api.insights.com/v1";
            // Configure OAuth2 access token for authorization: cmscontent_auth
            config.AccessToken = "YOUR_ACCESS_TOKEN";

            var apiInstance = new SearchApi(config);
            var legacyContentId = 123456;  // string | Legacy Content ID

            try
            {
                LegacyContentLookupResponse result = apiInstance.LookupLegacyContentLegacyContentIdGet(legacyContentId);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling SearchApi.LookupLegacyContentLegacyContentIdGet: " + e.Message );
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
 **legacyContentId** | **string**| Legacy Content ID | 

### Return type

[**LegacyContentLookupResponse**](LegacyContentLookupResponse.md)

### Authorization

[cmscontent_auth](../README.md#cmscontent_auth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json

### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Response for looking up Content by legacy Content ID |  -  |
| **0** | Unspecific error |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a name="lookuplegacycontentpost"></a>
# **LookupLegacyContentPost**
> LegacyContentLookupResponse LookupLegacyContentPost (LegacyContentLookupQuery legacyContentLookupQuery = null)



returns the new Content ID for a legacyContentId

### Example
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using Informa.Insights.SearchApi.Client.Api;
using Informa.Insights.SearchApi.Client.Client;
using Informa.Insights.SearchApi.Client.Model;

namespace Example
{
    public class LookupLegacyContentPostExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://api.insights.com/v1";
            // Configure OAuth2 access token for authorization: cmscontent_auth
            config.AccessToken = "YOUR_ACCESS_TOKEN";

            var apiInstance = new SearchApi(config);
            var legacyContentLookupQuery = new LegacyContentLookupQuery(); // LegacyContentLookupQuery |  (optional) 

            try
            {
                LegacyContentLookupResponse result = apiInstance.LookupLegacyContentPost(legacyContentLookupQuery);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling SearchApi.LookupLegacyContentPost: " + e.Message );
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
 **legacyContentLookupQuery** | [**LegacyContentLookupQuery**](LegacyContentLookupQuery.md)|  | [optional] 

### Return type

[**LegacyContentLookupResponse**](LegacyContentLookupResponse.md)

### Authorization

[cmscontent_auth](../README.md#cmscontent_auth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json

### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Response for looking up Content by legacy Content ID |  -  |
| **0** | Unspecific error |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a name="lookuppost"></a>
# **LookupPost**
> ContentLookupResponse LookupPost (ContentLookupQuery contentLookupQuery = null)



### Example
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using Informa.Insights.SearchApi.Client.Api;
using Informa.Insights.SearchApi.Client.Client;
using Informa.Insights.SearchApi.Client.Model;

namespace Example
{
    public class LookupPostExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://api.insights.com/v1";
            // Configure OAuth2 access token for authorization: cmscontent_auth
            config.AccessToken = "YOUR_ACCESS_TOKEN";

            var apiInstance = new SearchApi(config);
            var contentLookupQuery = new ContentLookupQuery(); // ContentLookupQuery |  (optional) 

            try
            {
                ContentLookupResponse result = apiInstance.LookupPost(contentLookupQuery);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling SearchApi.LookupPost: " + e.Message );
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
 **contentLookupQuery** | [**ContentLookupQuery**](ContentLookupQuery.md)|  | [optional] 

### Return type

[**ContentLookupResponse**](ContentLookupResponse.md)

### Authorization

[cmscontent_auth](../README.md#cmscontent_auth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json

### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Response object for ContentLookupQuery |  -  |
| **0** | Unspecific error |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a name="searchpost"></a>
# **SearchPost**
> ContentQueryResponse SearchPost (ContentQuery contentQuery = null)



### Example
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using Informa.Insights.SearchApi.Client.Api;
using Informa.Insights.SearchApi.Client.Client;
using Informa.Insights.SearchApi.Client.Model;

namespace Example
{
    public class SearchPostExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://api.insights.com/v1";
            // Configure OAuth2 access token for authorization: cmscontent_auth
            config.AccessToken = "YOUR_ACCESS_TOKEN";

            var apiInstance = new SearchApi(config);
            var contentQuery = new ContentQuery(); // ContentQuery |  (optional) 

            try
            {
                ContentQueryResponse result = apiInstance.SearchPost(contentQuery);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling SearchApi.SearchPost: " + e.Message );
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
 **contentQuery** | [**ContentQuery**](ContentQuery.md)|  | [optional] 

### Return type

[**ContentQueryResponse**](ContentQueryResponse.md)

### Authorization

[cmscontent_auth](../README.md#cmscontent_auth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json

### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Response object for ContentQuery |  -  |
| **0** | Unspecific error |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a name="updatecontentpost"></a>
# **UpdateContentPost**
> ContentUpdateResponse UpdateContentPost (ContentUpdate contentUpdate = null)



updates Solr product codes and add-ons for a single content record

### Example
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using Informa.Insights.SearchApi.Client.Api;
using Informa.Insights.SearchApi.Client.Client;
using Informa.Insights.SearchApi.Client.Model;

namespace Example
{
    public class UpdateContentPostExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://api.insights.com/v1";
            // Configure OAuth2 access token for authorization: cmscontent_auth
            config.AccessToken = "YOUR_ACCESS_TOKEN";

            var apiInstance = new SearchApi(config);
            var contentUpdate = new ContentUpdate(); // ContentUpdate |  (optional) 

            try
            {
                ContentUpdateResponse result = apiInstance.UpdateContentPost(contentUpdate);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling SearchApi.UpdateContentPost: " + e.Message );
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
 **contentUpdate** | [**ContentUpdate**](ContentUpdate.md)|  | [optional] 

### Return type

[**ContentUpdateResponse**](ContentUpdateResponse.md)

### Authorization

[cmscontent_auth](../README.md#cmscontent_auth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json

### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Response for updating Content |  -  |
| **0** | Unspecific error |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a name="updatecontentspost"></a>
# **UpdateContentsPost**
> ContentUpdatesResponse UpdateContentsPost (List<ContentUpdate> contentUpdate = null)



updates Solr product codes and add-ons for multiple content records

### Example
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using Informa.Insights.SearchApi.Client.Api;
using Informa.Insights.SearchApi.Client.Client;
using Informa.Insights.SearchApi.Client.Model;

namespace Example
{
    public class UpdateContentsPostExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://api.insights.com/v1";
            // Configure OAuth2 access token for authorization: cmscontent_auth
            config.AccessToken = "YOUR_ACCESS_TOKEN";

            var apiInstance = new SearchApi(config);
            var contentUpdate = new List<ContentUpdate>(); // List<ContentUpdate> |  (optional) 

            try
            {
                ContentUpdatesResponse result = apiInstance.UpdateContentsPost(contentUpdate);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling SearchApi.UpdateContentsPost: " + e.Message );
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
 **contentUpdate** | [**List&lt;ContentUpdate&gt;**](ContentUpdate.md)|  | [optional] 

### Return type

[**ContentUpdatesResponse**](ContentUpdatesResponse.md)

### Authorization

[cmscontent_auth](../README.md#cmscontent_auth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json

### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Response for updating Content |  -  |
| **0** | Unspecific error |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

