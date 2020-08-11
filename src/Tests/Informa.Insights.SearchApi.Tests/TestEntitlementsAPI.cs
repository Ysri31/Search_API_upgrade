using Informa.Insights.SearchApi.Models;
using Informa.Insights.SearchApi.SolrConnector;
using Informa.Insights.SearchApi.SolrConnector.Models;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Informa.Insights.SearchApi.Tests
{
    [TestClass]
    public class TestEntitlementsAPI : TestBase
    {
        // Cinema Intelligence Trax
        // https://technology.informa.com/344401/cinema-intelligence-trax
        // Legacy content ID 344401
        // https://technology.informa.com/Trax?dsID=148296
        // Trax Dataset ID 148296
        private const string TRAX_CONTENT_ID = "OM344401";

        [TestInitialize]
        public void Init()
        {
            InitializeTest();
        }


        [TestMethod]
        public void SetupTraxContentWithAddOns()
        {
            var contentId = TRAX_CONTENT_ID;
            var searchController = GetSearchApiController();
            var addonCodes = new List<string>()
            {
                "TBETTS"
            };
            var productCodes = new List<string>();
            var contentUpdate = new ContentUpdate()
            {
                ContentId = contentId,
                ProductCodes = productCodes,
                AddOnCodes = addonCodes
            };

            var rawResponse = searchController.UpdateContentPost(contentUpdate).Result;
            Assert.IsNotNull(rawResponse);
            var objectResponse = rawResponse as ObjectResult;
            var response = objectResponse.Value as ContentUpdateResponse;
            Assert.IsNotNull(response);
            Assert.IsNotNull(response.ContentUpdateResult);
            Assert.IsTrue(response.ContentUpdateResult.ContentId == contentId);
            var contentResult = response.ContentUpdateResult;
            Assert.IsTrue(contentResult.Exists);
            Assert.IsTrue(contentResult.Updated);

            var contentUpdater = ServiceProvider.GetService<ContentUpdater>();
            string externalAppName = "Trax";
            ExternalAppAsset externalAppAsset = new ExternalAppAsset()
            {
                ExternalAppName = externalAppName,
                ExternalAppUrlTemplate = "https://technology.informa.com/Trax?dsid=",
                ExternalAppID = "148296"
            };

            var result = contentUpdater.UpdateContentExternalApps(contentId, externalAppName, externalAppAsset).Result;
            Assert.IsNotNull(result);
            Assert.IsTrue(result.Updated);
        }

    }
}
