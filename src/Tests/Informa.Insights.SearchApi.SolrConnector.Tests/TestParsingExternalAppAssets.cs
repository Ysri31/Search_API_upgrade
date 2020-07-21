using Microsoft.VisualStudio.TestTools.UnitTesting;
using Informa.Insights.SearchApi.SolrConnector;
using Informa.Insights.SearchApi.SolrConnector.Models;
using Newtonsoft.Json.Linq;
using System.IO;
using System.Collections.Generic;
using System;
using System.Linq;
using System.Diagnostics;

namespace Informa.Insights.SearchApi.SolrConnector.Tests
{
    [TestClass]
    public class TestParsingExternalAppAssets
    {
        [TestInitialize]
        public void Init()
        {
            
        }

        [TestMethod]
        public void TestParseExternalAssetsJson()
        {
            var assetsJson = GetSampleExternalAssetsJson();
            var assets = JObject.Parse(assetsJson);
            Assert.IsNotNull(assets);
            //var externalAppAssets = new List<ExternalAppAsset>();
            var externalAppAssets = assets.Values().Select(item => item.ToObject<ExternalAppAsset>());
            Assert.IsTrue(externalAppAssets.Any());

        }

        [TestMethod]
        public void TestParseExternalAssetsJsonForExternalApp()
        {
            var externalAppName = "Trax";
            var assetsJson = GetSampleExternalAssetsJson();
            var externalAppAssets = ModelConverters.GetExternalAssets(assetsJson, externalAppName);

            Assert.AreEqual(1, externalAppAssets.Count());
        }

        private static string GetSampleExternalAssetsJson()
        {
            var assetsJsonFile = "ExternalAssetsJson.json";
            var assetsText = File.ReadAllText(assetsJsonFile);
            return assetsText;
        }
        private static string GetSampleAssetsJson_OLD()
        {
            var assetsJson =
@"{
  'asset_1': {
    'name':'Something',
    'url':'http://omdiafiles.com?assetId=12345',
    'type':'binary'
  },
  'asset_2': {
    'name':'TraxSampleAsset',
    'url':'###',
    'type':'Trax',
    'externalAppName': 'Trax',
    'externalAppUrlTemplate': 'https://forecaster/{id}',
    'externalAppId': '###'
  }
}";
            return assetsJson;
        }
    }
}
