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
        /// "deletedContent"
        /// </summary>
        public const string DELETED_CONTENT_PATH = "deletedContent";
        private readonly string _deletedContentUri;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="appSecrets"></param>
        public SitecoreService(AppSecrets appSecrets) : this(appSecrets.SitecoreServicesBaseUri)
        { }

        private SitecoreService(string baseUri)
        {
            _deletedContentUri = new Uri(new Uri(baseUri), DELETED_CONTENT_PATH).ToString();
        }

        /// <summary>
        /// Gets the list of deleted asset families from sitecore
        /// </summary>
        /// <param name="deletedContentRequest"></param>
        /// <returns></returns>
        public async Task<DeletedContentResponse> GetDeletedContent(DeletedContentRequest deletedContentRequest)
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
                return deletedContentResponse;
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
                // There is no healthcheck or default URL
                // Send a request for deleted content
                // Only wait 5 seconds for API to respond
                using var httpClient = new HttpClient() { Timeout = new TimeSpan(0, 0, 5) };
                using var request = new HttpRequestMessage(HttpMethod.Post, _deletedContentUri)
                {
                    Content = new StringContent("{\"StartDate\": \"2020-08-01\",\"EndDate\": \"2020-08-01\",\"Site\": \"Omdia\"}")
                };
                // Have to have content to be able to set content type
                request.Content.Headers.ContentType = new MediaTypeHeaderValue("application/json");
                var testUriResponse = await httpClient.SendAsync(request);

                // if you send "{}" then BadRequest will be returned
                return testUriResponse.StatusCode == HttpStatusCode.BadRequest ||
                    testUriResponse.StatusCode == HttpStatusCode.OK;
            }
            catch (Exception ex)
            {
                Log.Error(ex, $"Failed to connect to Sitecore API. {ex.Message}");
                return false;
            }
        }
    }
}
