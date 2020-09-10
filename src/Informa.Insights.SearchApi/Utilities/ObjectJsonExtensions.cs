using Newtonsoft.Json;
using System;
using System.Linq;

namespace Informa.Insights.SearchApi.Utilities
{
    /// <summary>
    /// 
    /// </summary>
    public static class ObjectJsonExtensions
    {
        /// <summary>
        /// Returns the JSON for this object
        /// </summary>
        /// <returns></returns>
        public static string ToJson(this object value) => JsonConvert.SerializeObject(value, Formatting.Indented);

    }
}
