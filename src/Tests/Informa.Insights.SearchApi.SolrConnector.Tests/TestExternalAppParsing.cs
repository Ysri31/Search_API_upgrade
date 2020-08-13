using Informa.Insights.SearchApi.SolrConnector.Models;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace Informa.Insights.SearchApi.SolrConnector.Tests
{
    [TestClass]
    public class TestExternalAppParsing
    {

        [TestMethod]
        public void TestParsingTraxDatasetId()
        {
            var externalAsset = new ExternalAppAsset()
            {
                ExternalAppName = "Trax",
                Url = "https://technology.informa.com/Trax?dsID=148218"
            };
            var datasetId = externalAsset.ParseTraxDatasetId();
            Assert.IsNotNull(datasetId);
            Assert.IsFalse(string.IsNullOrEmpty(datasetId));
            Assert.AreEqual("148218", datasetId);
        }
    }
}
