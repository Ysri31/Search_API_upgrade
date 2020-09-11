using Informa.Insights.SearchApi.Config;
using Informa.Insights.SearchApi.Exceptions;
using Informa.Insights.SearchApi.Services.Sitecore;
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
using Serilog;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using Informa.Insights.SearchApi.Utilities;

namespace Informa.Insights.SearchApi.Services
{
    /// <summary>
    /// Service to call the Sitecore API.
    /// This is for getting Deleted content, and possibly to handle asset downloads
    /// </summary>
    public class SitecoreService : ISitecoreService
    {
        /// <summary>
        /// "getUnpublishedAFByDateRange"
        /// </summary>
        //public const string DELETED_CONTENT_PATH = "deletedContent";
        public const string DELETED_CONTENT_PATH = "getUnpublishedAFByDateRange";
        private readonly string _deletedContentUri;

        /// <summary>
        /// "status"
        /// </summary>
        public const string STATUS_CHECK_PATH = "status";
        private readonly string _statusCheckUri;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="appSecrets"></param>
        public SitecoreService(AppSecrets appSecrets) : this(appSecrets.SitecoreServicesBaseUri)
        { }

        private SitecoreService(string baseUri)
        {
            _deletedContentUri = new Uri(new Uri(baseUri), DELETED_CONTENT_PATH).ToString();
            _statusCheckUri = new Uri(new Uri(baseUri), STATUS_CHECK_PATH).ToString();
        }

        /// <summary>
        /// Gets the list of deleted asset families from sitecore
        /// </summary>
        /// <param name="dateRange"></param>
        /// <returns></returns>
        public async Task<DeletedContentResponse> GetDeletedContent(DeletedContentDateRange dateRange)
        {
            var url = _deletedContentUri;
            Log.Information($"GetDeletedContent(DeletedContentDateRange={dateRange.ToJson()}");
            if (!await IsDeletedContentApiResponsive())
            {
                Log.Error("Sitecore API is not responding. Deleted content will not be included.");
                return new DeletedContentResponse()
                {
                    DeletedContent = new List<string>()
                };
            }
            try
            {
                // Need to call twice?
                var unpublishedContentRequest = DeletedContentRequest.UnPublished(dateRange);
                var publishedContentRequest = DeletedContentRequest.Published(dateRange);
                var unpublishedContent = await GetDeletedContent(unpublishedContentRequest);
                var publishedContent = await GetDeletedContent(publishedContentRequest);

                // Option 1 - give everything
                //var allDeletedContent = new List<string>();
                //allDeletedContent.AddRange(unpublishedContent.DeletedContent);
                //allDeletedContent.AddRange(publishedContent.DeletedContent);

                //// merge the results
                //var response = new DeletedContentResponse()
                //{
                //    DeletedContent = allDeletedContent
                //};
                //return response;

                // New guess - we need all the records that were unpublished
                // but not those that were subsequently re-published
                var reallyDeletedContent = unpublishedContent.DeletedContent
                    .Where(uc => !publishedContent.DeletedContent.Contains(uc))
                    .ToList();
                var response = new DeletedContentResponse()
                {
                    DeletedContent = reallyDeletedContent
                };
                return response;


            }
            catch (DeletedContentQueryException)
            {
                throw;
            }
            catch (Exception ex)
            {
                string message = $"Error accessing deleted content from {url}";
                Log.Error(ex, message);
                throw new DeletedContentQueryException(message, ex);
            }
        }
        
        /// <summary>
        /// Gets the list of deleted asset families from sitecore
        /// </summary>
        /// <param name="deletedContentRequest"></param>
        /// <returns></returns>
        private async Task<DeletedContentResponse> GetDeletedContent(DeletedContentRequest deletedContentRequest)
        {
            var url = _deletedContentUri;
            Log.Information($"GetDeletedContent(DeletedContentRequest={deletedContentRequest.ToJson()}");
            try
            {
                //Create a WebRequest to get the file
                HttpWebRequest httpRequest = (HttpWebRequest)HttpWebRequest.Create(url);
                httpRequest.Method = HttpMethods.Post;

                var bodyJson = JsonConvert.SerializeObject(deletedContentRequest);
                Log.Information($"Requesting Deleted Content. POST {url} body:{bodyJson}");

                var data = Encoding.Default.GetBytes(bodyJson);

                httpRequest.ContentType = "application/json";
                httpRequest.ContentLength = data.Length;
                using var requestStream = httpRequest.GetRequestStream();
                requestStream.Write(data, 0, data.Length);
                requestStream.Close();

                DeletedContentResponse deletedContentResponse;

                //Create a response for this request
                using HttpWebResponse httpResponse = (HttpWebResponse)await httpRequest.GetResponseAsync();

                //if (httpRequest.ContentLength > 0)
                //    httpResponse.ContentLength = httpRequest.ContentLength;

                //Get the Stream returned from the response
                var responseStream = httpResponse.GetResponseStream();
                if (responseStream == null)
                {
                    throw new DeletedContentQueryException("No data returned from Deleted Content API");
                }

                using var reader = new StreamReader(responseStream);
                var content = reader.ReadToEnd();
                reader.Close();
                deletedContentResponse = JsonConvert.DeserializeObject<DeletedContentResponse>(content);
                if (deletedContentResponse == null || deletedContentResponse.DeletedContent == null)
                {
                    string message = $"Unable to parse response from Sitecore Deleted Content API. content={content}";
                    Log.Error(message);
                    throw new DeletedContentQueryException(message);
                }
                return deletedContentResponse;
            }
            catch (DeletedContentQueryException)
            {
                throw;
            }
            catch (Exception ex)
            {
                string message = $"Error accessing deleted content from {url}";
                Log.Error(ex, message);
                throw new DeletedContentQueryException(message, ex);
            }
        }

        /// <summary>
        /// Tests if we can connect to the Sitecore Services
        /// </summary>
        /// <returns></returns>
        public async Task<bool> TestConnectivity()
        {
            try
            {
                // First look for "API available" from the Status check endpoint
                var isApiAvailable = await IsApiAvailable();
                if (!isApiAvailable)
                {
                    return false;
                }

                var deletedContentApiIsResponsive = await IsDeletedContentApiResponsive();
                return deletedContentApiIsResponsive;
            }
            catch (Exception ex)
            {
                Log.Error(ex, $"Failed to connect to Sitecore API. {ex.Message}");
                return false;
            }
        }
        private async Task<bool> IsApiAvailable()
        {

            // Only wait 5 seconds for API to respond
            using var httpClient = new HttpClient() { Timeout = new TimeSpan(0, 0, 5) };
            using var request = new HttpRequestMessage(HttpMethod.Get, _statusCheckUri);
            var testUriResponse = await httpClient.SendAsync(request);
            if (testUriResponse.StatusCode != HttpStatusCode.OK)
            {
                return false;
            }
            // content should be {"result":"API available"}
            var content = await testUriResponse.Content.ReadAsStringAsync();
            var statusResponse = JsonConvert.DeserializeObject<SitecoreB2BAPIStatusResponse>(content);
            if (statusResponse.Result != "API available")
            {
                return false;
            }
            return true;
        }

        private async Task<bool> IsDeletedContentApiResponsive()
        {
            try
            {
                // Send a request for deleted content
                // Only wait 3 seconds for API to respond
                using var httpClient = new HttpClient() { Timeout = new TimeSpan(0, 0, 3) };
                using var request = new HttpRequestMessage(HttpMethod.Post, _deletedContentUri)
                {
                    Content = new StringContent("{\"StartDate\": \"2020-08-01\",\"EndDate\": \"2020-08-02\",\"Site\": \"Omdia\",\"Status\": \"Unpublished\"}")
                };
                // Have to have content to be able to set content type
                request.Content.Headers.ContentType = new MediaTypeHeaderValue("application/json");
                var testUriResponse = await httpClient.SendAsync(request);

                return testUriResponse.StatusCode == HttpStatusCode.OK;
            }
            catch (Exception ex)
            {
                Log.Error(ex, $"Failed to connect to Sitecore API. {ex.Message}");
                return false;
            }
        }
    }
}
