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
using System.Text;
using System.Threading.Tasks;

namespace Informa.Insights.SearchApi.Services
{
    /// <summary>
    /// Service to call the Sitecore API.
    /// This is for getting Deleted content, and possibly to handle asset downloads
    /// </summary>
    public class SitecoreService : ISitecoreService 
    {
        private const string DELETED_CONTENT_PATH = "deletedContent";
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
            Log.Information($"Requesting Deleted Content from {url}");
            try
            {
                //Create a WebRequest to get the file
                HttpWebRequest httpRequest = (HttpWebRequest)HttpWebRequest.Create(url);
                httpRequest.Method = HttpMethods.Post;

                var bodyJson = JsonConvert.SerializeObject(deletedContentRequest);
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
    }
}
