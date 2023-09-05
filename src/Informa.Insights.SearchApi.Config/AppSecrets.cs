using IT.Common.AWS.Configuration;
using IT.Common.AWS.SecretsManager;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Informa.Insights.SearchApi.Config
{
    public class AppSecrets
    {

        private static class Keys
        {
            // Helpful hint:
            // Nested values are stored with ":" as delimiter

            public const string AWSSecretsManager_SecretName = "AWS_SecretsManager:SecretName";
            public const string AWSSecretsManager_Region = "AWS_SecretsManager:Region";
        }

        #region Constructors

        private IConfiguration Config { get; set; }
        private readonly Dictionary<string, string> _secretsDictionary = new Dictionary<string, string>();
        private bool _awsSecretsLoaded;

        /// <summary>
        /// Gets the calculated environment name, lowercase
        /// </summary>
        public string EnvironmentName { get; private set; }

        private static readonly object _awsSecretsLock = new object();

        public static AppSecrets Initialize(IConfiguration configuration)
        {
            var appSecrets = new AppSecrets(configuration);
            lock (_awsSecretsLock)
            {
                appSecrets.LoadAwsSecrets();
            }
            Instance = appSecrets;
            return appSecrets;
        }

        /// <summary>
        /// Singleton implementation. Call <see cref="Initialize(IConfiguration)"/> first.
        /// </summary>
        public static AppSecrets Instance { get; private set; }

        private AppSecrets(IConfiguration conf, string environmentName)
        {
            EnvironmentName = environmentName.ToLower();
            Config = conf;
        }

        private void LoadAwsSecrets()
        {
            try
            {
                var secretsMgr = GetSecretsManager();
                string secretsName = GetSecretName();
                var secrets = secretsMgr.GetSecretsAsync(secretsName).Result;
                foreach (var sec in secrets)
                {
                    _secretsDictionary[sec.Key] = sec.Value;
                }
            }
            catch (Exception ex)
            {
                var awsSecretName = this.GetSecretName();
                Console.WriteLine($"Tried to retrieve AWS secrets from {awsSecretName}");
                if (ex?.InnerException?.Message == "The security token included in the request is expired")
                {
                    System.Diagnostics.Debug.WriteLine("Login to AWS using aws-azure-login.");
                    throw new Exception("Not logged in to AWS.", ex.InnerException);
                }
                throw new Exception($"Error accessing AWS Secrets. Secret Name = {awsSecretName}", ex.InnerException);
            }
        }

        public string GetSecretName()
        {
            return Config.GetValue<string>(Keys.AWSSecretsManager_SecretName);
        }

        private AWSSecretsManager GetSecretsManager()
        {
            var systemName = Config.GetValue<string>(Keys.AWSSecretsManager_Region);
            return new AWSSecretsManager(systemName);
        }

        private AppSecrets(IConfiguration config) : this(config, GetEnvironmentName())
        { }

        #endregion

        #region Static methods

        /// <summary>
        /// Retrieves the ASPNETCORE_ENVIRONMENT setting.
        /// Defaults to development
        /// </summary>
        /// <returns></returns>
        public static string GetEnvironmentName()
        {
            var config = new ConfigurationBuilder()
                .AddEnvironmentVariables().Build();

            var environmentName = EnvironmentNames.GetStandardEnvironmentName(config);
            return environmentName;
        }

        #endregion

        #region GetValue

        protected string GetValue(string key, bool throwOnMissingKey = true)
        {
            if (!_awsSecretsLoaded)
            {
                LoadAwsSecrets();
                _awsSecretsLoaded = true;
            }

            if (!_secretsDictionary.ContainsKey(key))
            {
                var result = Config.GetValue<string>(key);
                if (throwOnMissingKey && EqualityComparer<string>.Default.Equals(result, default))
                {
                    throw new SecretNotFoundException(key);
                }
                _secretsDictionary[key] = result;
            }
            return _secretsDictionary[key];
        }

        #endregion

        #region Secrets

        public string AWSRegion => GetValue(Keys.AWSSecretsManager_Region);

        private CloudWatchLogSettings _cloudWatchLogSettings;
        public CloudWatchLogSettings CloudWatchLogSettings
        {
            get
            {
                if (_cloudWatchLogSettings == null)
                {
                    var settings = new CloudWatchLogSettings();
                    Config.GetSection(nameof(CloudWatchLogSettings)).Bind(settings);
                    _cloudWatchLogSettings = settings;
                }
                return _cloudWatchLogSettings;
            }
        }
        /// <summary>
        /// The Web index is for _published_ content
        /// </summary>
        public string WebSolrBaseUri => GetValue(nameof(WebSolrBaseUri));
        /// <summary>
        /// The Master index is for _all_ content, published and draft
        /// </summary>
        public string MasterSolrBaseUri => GetValue(nameof(MasterSolrBaseUri));

        public string SolrTestUri => GetValue(nameof(SolrTestUri));

        /// <summary>
        /// Limits the number of characters in the search query.
        /// </summary>
        public int MaxSearchQueryLength
        {
            get
            {
                var stringValue = GetValue(nameof(MaxSearchQueryLength));
                if (int.TryParse(stringValue, out var intValue))
                {
                    return intValue;
                }
                return 500;
            }
        }
        
        /// <summary>
        /// Limits the number of Content IDs to accept in a Lookup request.
        /// </summary>
        public int MaxContentIdLookupCount
        {
            get
            {
                var stringValue = GetValue(nameof(MaxContentIdLookupCount));
                if (int.TryParse(stringValue, out var intValue))
                {
                    return intValue;
                }
                return 200;
            }
        }

        /// <summary>
        /// Limits the number of Entitlement Codes to accept in an Entitlements request.
        /// </summary>
        public int MaxEntitlementCodesCount
        {
            get
            {
                var stringValue = GetValue(nameof(MaxEntitlementCodesCount));
                if (int.TryParse(stringValue, out var intValue))
                {
                    return intValue;
                }
                return 500;
            }
        }

        /// <summary>
        /// Limits the number of Content IDs to accept in an Update Content request.
        /// </summary>
        public int MaxContentUpdatesCount
        {
            get
            {
                var stringValue = GetValue(nameof(MaxContentUpdatesCount));
                if (int.TryParse(stringValue, out var intValue))
                {
                    return intValue;
                }
                return 500;
            }
        }

        /// <summary>
        /// Feature Toggle - Mock endpoint will always return sample 
        /// entitlements data
        /// </summary>
        public bool UseMockEntitlementsApi
        {
            get
            {
                var stringValue = GetValue(nameof(UseMockEntitlementsApi));
                if (bool.TryParse(stringValue, out var boolValue))
                {
                    return boolValue;
                }
                return default;
            }
        }

        public string SitecoreServicesBaseUri => GetValue(nameof(SitecoreServicesBaseUri));

        public string BaseOmdiaUrl => GetValue(nameof(BaseOmdiaUrl));

        public string IgnoreAddOnCodes => GetValue(nameof(IgnoreAddOnCodes));
        #endregion
    }
}
