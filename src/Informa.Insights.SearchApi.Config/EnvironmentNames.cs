using Microsoft.Extensions.Configuration;
using Serilog;
using System;
using System.Linq;

namespace Informa.Insights.SearchApi.Config
{
    /// <summary>
    /// Helper class for determining the current Environment Name.
    /// Uses ASPNETCORE_ENVIRONMENT, Environment, or DOTNET_ENVIRONMENT,
    /// in that order of preference.
    /// </summary>
    public static class EnvironmentNames
    {
        /// <summary>
        /// Default = <see cref="Development"/> = "development"
        /// </summary>
        public const string Default = Development;

        /// <summary>
        /// development
        /// </summary>
        public const string Local = "local";

        /// <summary>
        /// development
        /// </summary>
        public const string Development = "development";

        /// <summary>
        /// stage
        /// </summary>
        public const string Stage = "stage";
        
        /// <summary>
        /// QA
        /// </summary>
        public const string QA = "qa";
        
        /// <summary>
        /// uat
        /// </summary>
        public const string UAT = "uat";

        /// <summary>
        /// prf
        /// </summary>
        public const string PRF = "prf";

        /// <summary>
        /// production
        /// </summary>
        public const string Production = "production";

        private static class Keys
        {
            public const string ASPNETCORE_ENVIRONMENT = "ASPNETCORE_ENVIRONMENT";
            // For the app service servers, only the "Environment" env variable exists
            public const string Environment = "Environment";
            public const string DOTNET_ENVIRONMENT = "DOTNET_ENVIRONMENT";
        }

        /// <summary>
        /// Looks in the Configuration for one of the expected keys
        /// </summary>
        /// <param name="config"></param>
        /// <returns></returns>
        public static string GetStandardEnvironmentName(IConfiguration config)
        {
            try
            {
                // Try the ASPNETCORE_ENVIRONMENT env variable first
                var environmentName = config.GetValue<string>(Keys.ASPNETCORE_ENVIRONMENT);
                if (string.IsNullOrEmpty(environmentName))
                {
                    // Try the "Environment" env variable second
                    environmentName = config.GetValue<string>(Keys.Environment);
                    if (string.IsNullOrEmpty(environmentName))
                    {
                        // Try the "Environment" env variable second
                        environmentName = config.GetValue<string>(Keys.DOTNET_ENVIRONMENT);
                        if (string.IsNullOrEmpty(environmentName))
                        {
                            // I give up
                            Log.Information($"Environment variable not found: {Keys.ASPNETCORE_ENVIRONMENT}. Using default: {EnvironmentNames.Default}");
                            return Default;
                        }
                    }
                }

                return GetStandardEnvironmentName(environmentName);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Failed to get environment name. Using default:{DefaultEnvironment}", EnvironmentNames.Default);
                return Default;
            }
        }
        public static string GetStandardEnvironmentName(string environmentName)
        {
            var lowerName = environmentName.ToLower();
            if (lowerName.StartsWith("local"))
            {
                return Local;
            }
            else if (lowerName.StartsWith("dev"))
            {
                return Development;
            }
            else if (lowerName.StartsWith("qa"))
            {
                return QA;
            }
            else if (lowerName.StartsWith("uat"))
            {
                return UAT;
            }
            else if (lowerName.StartsWith("prf"))
            {
                return PRF;
            }
            else if (lowerName.StartsWith("stage") || lowerName.StartsWith("stg"))
            {
                return Stage;
            }
            else if (lowerName.StartsWith("prod") || lowerName.StartsWith("prd"))
            {
                return Production;
            }

            return Default;
        }
    }
}
