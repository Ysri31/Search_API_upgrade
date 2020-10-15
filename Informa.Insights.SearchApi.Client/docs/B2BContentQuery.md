# Informa.Insights.SearchApi.Client.Model.B2BContentQuery
## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**StartDate** | **string** | Start date for the date range of content to query. ISO-8601 format - YYYY-MM-DD | [optional] 
**EndDate** | **string** | End date for the date range of content to query. ISO-8601 format - YYYY-MM-DD | [optional] 
**Entitlements** | [**List&lt;EntitlementCode&gt;**](EntitlementCode.md) | List of authorized entitlements for the request. | [optional] 
**SearchByPublishedDate** | **bool** | If true, then returns content based on published date. If false (default), then returns content based on update date. | [optional] [default to false]

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

