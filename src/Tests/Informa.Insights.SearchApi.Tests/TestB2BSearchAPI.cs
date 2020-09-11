using Informa.Insights.SearchApi.Controllers;
using Informa.Insights.SearchApi.Controllers.Implementations;
using Informa.Insights.SearchApi.Models;
using Informa.Insights.SearchApi.Services;
using Informa.Insights.SearchApi.Services.Sitecore;
using Informa.Insights.SearchApi.SolrConnector;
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
                StartDate = "2020-04-01",
                EndDate = "2020-09-11"
            };

            var result = sitecoreService.GetDeletedContent(dateRange).Result;
            Assert.IsNotNull(result);

            if (!result.DeletedContent.Any())
            {
                Assert.Inconclusive("It would be nice to have some deleted content.");
            }
        }
    }
}
