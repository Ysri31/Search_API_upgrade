using Informa.Insights.SearchApi.Controllers;
using Informa.Insights.SearchApi.Controllers.Implementations;
using Informa.Insights.SearchApi.Models;
using Informa.Insights.SearchApi.Services;
using Informa.Insights.SearchApi.Services.Sitecore;
using Informa.Insights.SearchApi.SolrConnector;
using Informa.Insights.SearchApi.SolrConnector.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Informa.Insights.SearchApi.Tests
{
    [TestClass]
    public class TestB2BSearchAPI : TestBase
    {
        [TestInitialize]
        public void Init()
        {
            InitializeTest();
        }

        [TestMethod]
        public void CreateSitecoreService()
        {
            var sitecoreService = new SitecoreService(AppSecrets);
            Assert.IsNotNull(sitecoreService);
            var dateRange = new DeletedContentDateRange()
            {
                StartDate = "2013-10-07",
                EndDate = "2020-09-12"
            };

            var result = sitecoreService.GetDeletedContent(dateRange).Result;
            Assert.IsNotNull(result);

            if (!result.DeletedContent.Any())
            {
                Assert.Inconclusive("It would be nice to have some deleted content.");
            }
        }

        [TestMethod]
        public void TestUnicodeCanonicalUrl()
        {
            var title = "AMD didn’t come to play—It came to slay";
            var articleNumber = "OM006498";
            var baseOmdiaUrl = "https://uat.omdia.com";
            var canonicalUrl = ModelConverters.BuildCanonicalUrl(title, articleNumber, baseOmdiaUrl);
            var expected = "https://uat.omdia.com/OM006498/amd-didnt-come-to-playit-came-to-slay";
            Assert.AreEqual(expected, canonicalUrl);
        }
    }
}
