using Informa.Insights.SearchApi.Diagnostics;
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
using Serilog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Informa.Insights.SearchApi.Utilities
{
    /// <summary>
    /// Helper to log requests
    /// </summary>
    public static class RequestLogger
    {
        /// <summary>
        /// Logs the details of the request
        /// </summary>
        /// <param name="request"></param>
        /// <param name="body"></param>
        public static void LogRequest(this HttpRequest request, object body = null)
        {
            try
            {
                if (body != null)
                {
                    Log.Information($"Request received: {request?.Method} {request?.Path}: {JsonConvert.SerializeObject(body)}");
                }
                else
                {
                    Log.Information($"Request received: {request?.Method} {request?.Path}");
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Unable to log request");
            }
        }

        /// <summary>
        /// Creates a new TimingLogger for the request
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static TimingLogger NewTiming(this HttpRequest request)
        {
            var timingLogger = TimingLogger.NewTiming($"{request?.Method} {request?.Path}");
            return timingLogger;
        }
    }
}
