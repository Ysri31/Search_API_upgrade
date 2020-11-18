using Informa.Insights.SearchApi.SolrConnector.Models;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Newtonsoft.Json.Linq;
using System;
using System.IO;
using System.Linq;

namespace Informa.Insights.SearchApi.SolrConnector.Tests
{
    [TestClass]
    public class TestParsingSolrAssetsJson
    {
        [TestMethod]
        public void TestParseAssetsJson()
        {
            var assetsJson = GetSampleSolrAssetsJsonFromFile();
            var assetsJObject = JObject.Parse(assetsJson);
            Assert.IsNotNull(assetsJObject);
            var assets = ModelConverters.GetAssets(assetsJson);
            Assert.IsTrue(assets.Any());
        }

        [TestMethod]
        public void TestParseExportedAssetsJson()
        {
            var assetsJson = GetSampleSolrExportedAssetsJsonFromFile();
            var assetsJObject = JObject.Parse(assetsJson);
            Assert.IsNotNull(assetsJObject);
            var assets = ModelConverters.GetExportedAssets(assetsJson);
            Assert.IsTrue(assets.Any());
            Assert.IsTrue(assets.Count == 2);
        }

        [TestMethod]
        public void TestParseEmptyAssetsJson()
        {
            var assetsJson = GetEmptySolrAssetsJson();
            var assetsJObject = JObject.Parse(assetsJson);
            Assert.IsNotNull(assetsJObject);
            var assets = ModelConverters.GetAssets(assetsJson);
            Assert.IsNotNull(assets);
            Assert.IsFalse(assets.Any());
        }

        [TestMethod]
        public void TestParseAssetImagesJson()
        {
            var assetsJson = GetSampleSolrAssetImagesJsonFromFile();
            var assetsJObject = JObject.Parse(assetsJson);
            Assert.IsNotNull(assetsJObject);
            var assets = ModelConverters.GetAssets(assetsJson);
            Assert.IsTrue(assets.Any());
            // every image must have a DynamicName
            Assert.IsTrue(assets.Any(ass => !string.IsNullOrEmpty(ass.DynamicName)));
        }

        [TestMethod]
        public void TestParseSecureVideosJson()
        {
            var assetsJson = GetSampleSolrSecureVideosJsonFromFile();
            var assetsJObject = JObject.Parse(assetsJson);
            Assert.IsNotNull(assetsJObject);
            var assets = ModelConverters.GetAssets(assetsJson);
            Assert.IsTrue(assets.Any());
            Assert.IsTrue(assets.Count == 1);
        }

        private static string GetSampleSolrAssetsJsonFromFile()
        {
            var assetsJsonFile = "SolrAssetsJson.json";
            var assetsText = File.ReadAllText(assetsJsonFile);
            return assetsText;
        }
        
        private static string GetSampleSolrExportedAssetsJsonFromFile()
        {
            var assetsJsonFile = "SolrExportedAssetsJson.json";
            var assetsText = File.ReadAllText(assetsJsonFile);
            return assetsText;
        }

        private static string GetSampleSolrAssetImagesJsonFromFile()
        {
            var assetsJsonFile = "SolrAssetImagesJson.json";
            var assetsText = File.ReadAllText(assetsJsonFile);
            return assetsText;
        }

        private static string GetSampleSolrSecureVideosJsonFromFile()
        {
            var assetsJsonFile = "SolrSecureVideosJson.json";
            var assetsText = File.ReadAllText(assetsJsonFile);
            return assetsText;
        }

        private static string GetSampleSolrAssetsJson()
        {
            var assetsText = "{\"Asset\":[{\"Name\":\"2077 Doc\",\"Url\":\"/-/media/tech/omdia/assetfamily/2017/01/23/ipp-2077/2077-doc.doc\",\"Extension\":\"doc\",\"Size\":\"22.00kb\"},{\"Name\":\"2077 Docx\",\"Url\":\"/-/media/tech/omdia/assetfamily/2017/01/23/ipp-2077/2077-docx.docx\",\"Extension\":\"docx\",\"Size\":\"11.06kb\"},{\"Name\":\"2077 Ics\",\"Url\":\"/-/media/tech/omdia/assetfamily/2017/01/23/ipp-2077/2077-ics.ics\",\"Extension\":\"ics\",\"Size\":\"6.65kb\"},{\"Name\":\"2077 Mp4\",\"Url\":\"/-/media/tech/omdia/assetfamily/2017/01/23/ipp-2077/2077-mp4.mp4\",\"Extension\":\"mp4\",\"Size\":\"0b\"},{\"Name\":\"2077 Pdf\",\"Url\":\"/-/media/tech/omdia/assetfamily/2017/01/23/ipp-2077/2077-pdf.pdf\",\"Extension\":\"pdf\",\"Size\":\"181.09kb\"},{\"Name\":\"2077 Pptx\",\"Url\":\"/-/media/tech/omdia/assetfamily/2017/01/23/ipp-2077/2077-pptx.pptx\",\"Extension\":\"pptx\",\"Size\":\"29.05kb\"},{\"Name\":\"2077 Xlsb\",\"Url\":\"/-/media/tech/omdia/assetfamily/2017/01/23/ipp-2077/2077-xlsb.xlsb\",\"Extension\":\"xlsb\",\"Size\":\"7.34kb\"},{\"Name\":\"2077 Xlsm\",\"Url\":\"/-/media/tech/omdia/assetfamily/2017/01/23/ipp-2077/2077-xlsm.xlsm\",\"Extension\":\"xlsm\",\"Size\":\"7.85kb\"},{\"Name\":\"2077 Doc\",\"Url\":\"/-/media/tech/omdia/assetfamily/2017/01/23/ipp-2077/2077-doc.doc\",\"Extension\":\"doc\",\"Size\":\"22.00kb\"},{\"Name\":\"2077 Xlsx\",\"Url\":\"/-/media/tech/omdia/assetfamily/2017/01/23/ipp-2077/2077-xlsx.xlsx\",\"Extension\":\"xlsx\",\"Size\":\"7.83kb\"},{\"Name\":\"2077 Docx\",\"Url\":\"/-/media/tech/omdia/assetfamily/2017/01/23/ipp-2077/2077-docx.docx\",\"Extension\":\"docx\",\"Size\":\"11.06kb\"},{\"Name\":\"2077 Zip\",\"Url\":\"/-/media/tech/omdia/assetfamily/2017/01/23/ipp-2077/2077-zip.zip\",\"Extension\":\"zip\",\"Size\":\"5.58kb\"},{\"Name\":\"2077 Ics\",\"Url\":\"/-/media/tech/omdia/assetfamily/2017/01/23/ipp-2077/2077-ics.ics\",\"Extension\":\"ics\",\"Size\":\"6.65kb\"},{\"Name\":\"2077 Mp4\",\"Url\":\"/-/media/tech/omdia/assetfamily/2017/01/23/ipp-2077/2077-mp4.mp4\",\"Extension\":\"mp4\",\"Size\":\"0b\"},{\"Name\":\"2077 Pdf\",\"Url\":\"/-/media/tech/omdia/assetfamily/2017/01/23/ipp-2077/2077-pdf.pdf\",\"Extension\":\"pdf\",\"Size\":\"181.09kb\"},{\"Name\":\"2077 Pptx\",\"Url\":\"/-/media/tech/omdia/assetfamily/2017/01/23/ipp-2077/2077-pptx.pptx\",\"Extension\":\"pptx\",\"Size\":\"29.05kb\"},{\"Name\":\"2077 Xlsb\",\"Url\":\"/-/media/tech/omdia/assetfamily/2017/01/23/ipp-2077/2077-xlsb.xlsb\",\"Extension\":\"xlsb\",\"Size\":\"7.34kb\"},{\"Name\":\"2077 Xlsm\",\"Url\":\"/-/media/tech/omdia/assetfamily/2017/01/23/ipp-2077/2077-xlsm.xlsm\",\"Extension\":\"xlsm\",\"Size\":\"7.85kb\"},{\"Name\":\"2077 Xlsx\",\"Url\":\"/-/media/tech/omdia/assetfamily/2017/01/23/ipp-2077/2077-xlsx.xlsx\",\"Extension\":\"xlsx\",\"Size\":\"7.83kb\"},{\"Name\":\"2077 Zip\",\"Url\":\"/-/media/tech/omdia/assetfamily/2017/01/23/ipp-2077/2077-zip.zip\",\"Extension\":\"zip\",\"Size\":\"5.58kb\"},{\"Name\":\"2630\",\"Url\":\"/-/media/tech/omdia/assetfamily/2020/05/27/with-covid-19-behind-it/2630.docx\",\"Extension\":\"docx\",\"Size\":\"11.06kb\"},{\"Name\":\"2630 Xlsx\",\"Url\":\"/-/media/tech/omdia/assetfamily/2020/05/27/with-covid-19-behind-it/2630-xlsx.xlsx\",\"Extension\":\"xlsx\",\"Size\":\"7.83kb\"},{\"Name\":\"2077 Doc\",\"Url\":\"/-/media/tech/omdia/assetfamily/2017/01/23/ipp-2077/2077-doc.doc\",\"Extension\":\"doc\",\"Size\":\"22.00kb\"},{\"Name\":\"2077 Docx\",\"Url\":\"/-/media/tech/omdia/assetfamily/2017/01/23/ipp-2077/2077-docx.docx\",\"Extension\":\"docx\",\"Size\":\"11.06kb\"},{\"Name\":\"2077 Ics\",\"Url\":\"/-/media/tech/omdia/assetfamily/2017/01/23/ipp-2077/2077-ics.ics\",\"Extension\":\"ics\",\"Size\":\"6.65kb\"},{\"Name\":\"2077 Mp4\",\"Url\":\"/-/media/tech/omdia/assetfamily/2017/01/23/ipp-2077/2077-mp4.mp4\",\"Extension\":\"mp4\",\"Size\":\"0b\"},{\"Name\":\"2077 Pdf\",\"Url\":\"/-/media/tech/omdia/assetfamily/2017/01/23/ipp-2077/2077-pdf.pdf\",\"Extension\":\"pdf\",\"Size\":\"181.09kb\"},{\"Name\":\"2077 Pptx\",\"Url\":\"/-/media/tech/omdia/assetfamily/2017/01/23/ipp-2077/2077-pptx.pptx\",\"Extension\":\"pptx\",\"Size\":\"29.05kb\"},{\"Name\":\"2077 Xlsb\",\"Url\":\"/-/media/tech/omdia/assetfamily/2017/01/23/ipp-2077/2077-xlsb.xlsb\",\"Extension\":\"xlsb\",\"Size\":\"7.34kb\"},{\"Name\":\"2077 Xlsm\",\"Url\":\"/-/media/tech/omdia/assetfamily/2017/01/23/ipp-2077/2077-xlsm.xlsm\",\"Extension\":\"xlsm\",\"Size\":\"7.85kb\"},{\"Name\":\"2077 Xlsx\",\"Url\":\"/-/media/tech/omdia/assetfamily/2017/01/23/ipp-2077/2077-xlsx.xlsx\",\"Extension\":\"xlsx\",\"Size\":\"7.83kb\"},{\"Name\":\"2077 Zip\",\"Url\":\"/-/media/tech/omdia/assetfamily/2017/01/23/ipp-2077/2077-zip.zip\",\"Extension\":\"zip\",\"Size\":\"5.58kb\"},{\"Name\":\"2077 Doc\",\"Url\":\"/-/media/tech/omdia/assetfamily/2017/01/23/ipp-2077/2077-doc.doc\",\"Extension\":\"doc\",\"Size\":\"22.00kb\"},{\"Name\":\"2077 Docx\",\"Url\":\"/-/media/tech/omdia/assetfamily/2017/01/23/ipp-2077/2077-docx.docx\",\"Extension\":\"docx\",\"Size\":\"11.06kb\"},{\"Name\":\"2077 Ics\",\"Url\":\"/-/media/tech/omdia/assetfamily/2017/01/23/ipp-2077/2077-ics.ics\",\"Extension\":\"ics\",\"Size\":\"6.65kb\"},{\"Name\":\"2077 Mp4\",\"Url\":\"/-/media/tech/omdia/assetfamily/2017/01/23/ipp-2077/2077-mp4.mp4\",\"Extension\":\"mp4\",\"Size\":\"0b\"},{\"Name\":\"2077 Pdf\",\"Url\":\"/-/media/tech/omdia/assetfamily/2017/01/23/ipp-2077/2077-pdf.pdf\",\"Extension\":\"pdf\",\"Size\":\"181.09kb\"},{\"Name\":\"2077 Pptx\",\"Url\":\"/-/media/tech/omdia/assetfamily/2017/01/23/ipp-2077/2077-pptx.pptx\",\"Extension\":\"pptx\",\"Size\":\"29.05kb\"},{\"Name\":\"2077 Xlsb\",\"Url\":\"/-/media/tech/omdia/assetfamily/2017/01/23/ipp-2077/2077-xlsb.xlsb\",\"Extension\":\"xlsb\",\"Size\":\"7.34kb\"},{\"Name\":\"2077 Xlsm\",\"Url\":\"/-/media/tech/omdia/assetfamily/2017/01/23/ipp-2077/2077-xlsm.xlsm\",\"Extension\":\"xlsm\",\"Size\":\"7.85kb\"},{\"Name\":\"2077 Xlsx\",\"Url\":\"/-/media/tech/omdia/assetfamily/2017/01/23/ipp-2077/2077-xlsx.xlsx\",\"Extension\":\"xlsx\",\"Size\":\"7.83kb\"},{\"Name\":\"2077 Zip\",\"Url\":\"/-/media/tech/omdia/assetfamily/2017/01/23/ipp-2077/2077-zip.zip\",\"Extension\":\"zip\",\"Size\":\"5.58kb\"},{\"Name\":\"2630\",\"Url\":\"/-/media/tech/omdia/assetfamily/2020/05/27/with-covid-19-behind-it/2630.docx\",\"Extension\":\"docx\",\"Size\":\"11.06kb\"},{\"Name\":\"2630 Xlsx\",\"Url\":\"/-/media/tech/omdia/assetfamily/2020/05/27/with-covid-19-behind-it/2630-xlsx.xlsx\",\"Extension\":\"xlsx\",\"Size\":\"7.83kb\"},{\"Name\":\"2077 Doc\",\"Url\":\"/-/media/tech/omdia/assetfamily/2017/01/23/ipp-2077/2077-doc.doc\",\"Extension\":\"doc\",\"Size\":\"22.00kb\"},{\"Name\":\"2077 Docx\",\"Url\":\"/-/media/tech/omdia/assetfamily/2017/01/23/ipp-2077/2077-docx.docx\",\"Extension\":\"docx\",\"Size\":\"11.06kb\"},{\"Name\":\"2077 Ics\",\"Url\":\"/-/media/tech/omdia/assetfamily/2017/01/23/ipp-2077/2077-ics.ics\",\"Extension\":\"ics\",\"Size\":\"6.65kb\"},{\"Name\":\"2077 Mp4\",\"Url\":\"/-/media/tech/omdia/assetfamily/2017/01/23/ipp-2077/2077-mp4.mp4\",\"Extension\":\"mp4\",\"Size\":\"0b\"},{\"Name\":\"2077 Pdf\",\"Url\":\"/-/media/tech/omdia/assetfamily/2017/01/23/ipp-2077/2077-pdf.pdf\",\"Extension\":\"pdf\",\"Size\":\"181.09kb\"},{\"Name\":\"2077 Pptx\",\"Url\":\"/-/media/tech/omdia/assetfamily/2017/01/23/ipp-2077/2077-pptx.pptx\",\"Extension\":\"pptx\",\"Size\":\"29.05kb\"},{\"Name\":\"2077 Xlsb\",\"Url\":\"/-/media/tech/omdia/assetfamily/2017/01/23/ipp-2077/2077-xlsb.xlsb\",\"Extension\":\"xlsb\",\"Size\":\"7.34kb\"},{\"Name\":\"2077 Xlsm\",\"Url\":\"/-/media/tech/omdia/assetfamily/2017/01/23/ipp-2077/2077-xlsm.xlsm\",\"Extension\":\"xlsm\",\"Size\":\"7.85kb\"},{\"Name\":\"2077 Xlsx\",\"Url\":\"/-/media/tech/omdia/assetfamily/2017/01/23/ipp-2077/2077-xlsx.xlsx\",\"Extension\":\"xlsx\",\"Size\":\"7.83kb\"},{\"Name\":\"2077 Zip\",\"Url\":\"/-/media/tech/omdia/assetfamily/2017/01/23/ipp-2077/2077-zip.zip\",\"Extension\":\"zip\",\"Size\":\"5.58kb\"},{\"Name\":\"2077 Doc\",\"Url\":\"/-/media/tech/omdia/assetfamily/2017/01/23/ipp-2077/2077-doc.doc\",\"Extension\":\"doc\",\"Size\":\"22.00kb\"},{\"Name\":\"2077 Docx\",\"Url\":\"/-/media/tech/omdia/assetfamily/2017/01/23/ipp-2077/2077-docx.docx\",\"Extension\":\"docx\",\"Size\":\"11.06kb\"},{\"Name\":\"2077 Ics\",\"Url\":\"/-/media/tech/omdia/assetfamily/2017/01/23/ipp-2077/2077-ics.ics\",\"Extension\":\"ics\",\"Size\":\"6.65kb\"},{\"Name\":\"2077 Mp4\",\"Url\":\"/-/media/tech/omdia/assetfamily/2017/01/23/ipp-2077/2077-mp4.mp4\",\"Extension\":\"mp4\",\"Size\":\"0b\"},{\"Name\":\"2077 Pdf\",\"Url\":\"/-/media/tech/omdia/assetfamily/2017/01/23/ipp-2077/2077-pdf.pdf\",\"Extension\":\"pdf\",\"Size\":\"181.09kb\"},{\"Name\":\"2077 Pptx\",\"Url\":\"/-/media/tech/omdia/assetfamily/2017/01/23/ipp-2077/2077-pptx.pptx\",\"Extension\":\"pptx\",\"Size\":\"29.05kb\"},{\"Name\":\"2077 Xlsb\",\"Url\":\"/-/media/tech/omdia/assetfamily/2017/01/23/ipp-2077/2077-xlsb.xlsb\",\"Extension\":\"xlsb\",\"Size\":\"7.34kb\"},{\"Name\":\"2077 Xlsm\",\"Url\":\"/-/media/tech/omdia/assetfamily/2017/01/23/ipp-2077/2077-xlsm.xlsm\",\"Extension\":\"xlsm\",\"Size\":\"7.85kb\"},{\"Name\":\"2077 Xlsx\",\"Url\":\"/-/media/tech/omdia/assetfamily/2017/01/23/ipp-2077/2077-xlsx.xlsx\",\"Extension\":\"xlsx\",\"Size\":\"7.83kb\"},{\"Name\":\"2077 Zip\",\"Url\":\"/-/media/tech/omdia/assetfamily/2017/01/23/ipp-2077/2077-zip.zip\",\"Extension\":\"zip\",\"Size\":\"5.58kb\"},{\"Name\":\"2630\",\"Url\":\"/-/media/tech/omdia/assetfamily/2020/05/27/with-covid-19-behind-it/2630.docx\",\"Extension\":\"docx\",\"Size\":\"11.06kb\"},{\"Name\":\"2630 Xlsx\",\"Url\":\"/-/media/tech/omdia/assetfamily/2020/05/27/with-covid-19-behind-it/2630-xlsx.xlsx\",\"Extension\":\"xlsx\",\"Size\":\"7.83kb\"},{\"Name\":\"2077 Doc\",\"Url\":\"/-/media/tech/omdia/assetfamily/2017/01/23/ipp-2077/2077-doc.doc\",\"Extension\":\"doc\",\"Size\":\"22.00kb\"},{\"Name\":\"2077 Docx\",\"Url\":\"/-/media/tech/omdia/assetfamily/2017/01/23/ipp-2077/2077-docx.docx\",\"Extension\":\"docx\",\"Size\":\"11.06kb\"},{\"Name\":\"2077 Ics\",\"Url\":\"/-/media/tech/omdia/assetfamily/2017/01/23/ipp-2077/2077-ics.ics\",\"Extension\":\"ics\",\"Size\":\"6.65kb\"},{\"Name\":\"2077 Mp4\",\"Url\":\"/-/media/tech/omdia/assetfamily/2017/01/23/ipp-2077/2077-mp4.mp4\",\"Extension\":\"mp4\",\"Size\":\"0b\"},{\"Name\":\"2077 Pdf\",\"Url\":\"/-/media/tech/omdia/assetfamily/2017/01/23/ipp-2077/2077-pdf.pdf\",\"Extension\":\"pdf\",\"Size\":\"181.09kb\"},{\"Name\":\"2077 Pptx\",\"Url\":\"/-/media/tech/omdia/assetfamily/2017/01/23/ipp-2077/2077-pptx.pptx\",\"Extension\":\"pptx\",\"Size\":\"29.05kb\"},{\"Name\":\"2077 Xlsb\",\"Url\":\"/-/media/tech/omdia/assetfamily/2017/01/23/ipp-2077/2077-xlsb.xlsb\",\"Extension\":\"xlsb\",\"Size\":\"7.34kb\"},{\"Name\":\"2077 Xlsm\",\"Url\":\"/-/media/tech/omdia/assetfamily/2017/01/23/ipp-2077/2077-xlsm.xlsm\",\"Extension\":\"xlsm\",\"Size\":\"7.85kb\"},{\"Name\":\"2077 Xlsx\",\"Url\":\"/-/media/tech/omdia/assetfamily/2017/01/23/ipp-2077/2077-xlsx.xlsx\",\"Extension\":\"xlsx\",\"Size\":\"7.83kb\"},{\"Name\":\"2077 Zip\",\"Url\":\"/-/media/tech/omdia/assetfamily/2017/01/23/ipp-2077/2077-zip.zip\",\"Extension\":\"zip\",\"Size\":\"5.58kb\"},{\"Name\":\"2077 Doc\",\"Url\":\"/-/media/tech/omdia/assetfamily/2017/01/23/ipp-2077/2077-doc.doc\",\"Extension\":\"doc\",\"Size\":\"22.00kb\"},{\"Name\":\"2077 Docx\",\"Url\":\"/-/media/tech/omdia/assetfamily/2017/01/23/ipp-2077/2077-docx.docx\",\"Extension\":\"docx\",\"Size\":\"11.06kb\"},{\"Name\":\"2077 Ics\",\"Url\":\"/-/media/tech/omdia/assetfamily/2017/01/23/ipp-2077/2077-ics.ics\",\"Extension\":\"ics\",\"Size\":\"6.65kb\"},{\"Name\":\"2077 Mp4\",\"Url\":\"/-/media/tech/omdia/assetfamily/2017/01/23/ipp-2077/2077-mp4.mp4\",\"Extension\":\"mp4\",\"Size\":\"0b\"},{\"Name\":\"2077 Pdf\",\"Url\":\"/-/media/tech/omdia/assetfamily/2017/01/23/ipp-2077/2077-pdf.pdf\",\"Extension\":\"pdf\",\"Size\":\"181.09kb\"},{\"Name\":\"2077 Pptx\",\"Url\":\"/-/media/tech/omdia/assetfamily/2017/01/23/ipp-2077/2077-pptx.pptx\",\"Extension\":\"pptx\",\"Size\":\"29.05kb\"},{\"Name\":\"2077 Xlsb\",\"Url\":\"/-/media/tech/omdia/assetfamily/2017/01/23/ipp-2077/2077-xlsb.xlsb\",\"Extension\":\"xlsb\",\"Size\":\"7.34kb\"},{\"Name\":\"2077 Xlsm\",\"Url\":\"/-/media/tech/omdia/assetfamily/2017/01/23/ipp-2077/2077-xlsm.xlsm\",\"Extension\":\"xlsm\",\"Size\":\"7.85kb\"},{\"Name\":\"2077 Xlsx\",\"Url\":\"/-/media/tech/omdia/assetfamily/2017/01/23/ipp-2077/2077-xlsx.xlsx\",\"Extension\":\"xlsx\",\"Size\":\"7.83kb\"},{\"Name\":\"2077 Zip\",\"Url\":\"/-/media/tech/omdia/assetfamily/2017/01/23/ipp-2077/2077-zip.zip\",\"Extension\":\"zip\",\"Size\":\"5.58kb\"}]}";
            return assetsText;
        }

        private static string GetEmptySolrAssetsJson()
        {
            var assetsText = "{\"Asset\":[]}";
            return assetsText;
        }

        [TestMethod]
        public void TestParsePdfMimeType()
        {
            var mimeType = "application/pdf";
            var extension = MimeTypeAssistant.GetExtension(mimeType);
            Assert.AreEqual("pdf", extension);
        }
    }
}
