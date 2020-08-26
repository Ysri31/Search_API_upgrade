using Informa.Insights.SearchApi.SolrConnector.Models;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;

namespace Informa.Insights.SearchApi.SolrConnector.Tests
{
    [TestClass]
    public class TestServiceAreasAndProductNamesParsing
    {

        [TestMethod]
        public void TestParsingServiceAreas()
        {
            //[service area1, service area1|Product1, service area1|Product2, service area2, service area2|Product1]
            var serviceAreasAndProducts = new List<string>
            {
                "service area1",
                "service area1|Product1",
                "service area1|Product2", 
                "service area2",
                "service area2|Product1"
            };
            var serviceAreas = ModelConverters.ParseServiceAreas(serviceAreasAndProducts);
            Assert.IsNotNull(serviceAreas);
            Assert.AreEqual(2, serviceAreas.Count);
            Assert.IsTrue(serviceAreas.Contains("service area1"));
            Assert.IsTrue(serviceAreas.Contains("service area2"));
        }
        
        [TestMethod]
        public void TestParsingServiceAreasNullList()
        {
            List<string> serviceAreasAndProducts = null;
            var serviceAreas = ModelConverters.ParseServiceAreas(serviceAreasAndProducts);
            Assert.IsNotNull(serviceAreas);
            Assert.AreEqual(0, serviceAreas.Count);
        }
        
        [TestMethod]
        public void TestParsingServiceAreasSimpleList()
        {
            List<string> serviceAreasAndProducts = new List<string> { "service area1" };
            var serviceAreas = ModelConverters.ParseServiceAreas(serviceAreasAndProducts);
            Assert.IsNotNull(serviceAreas);
            Assert.AreEqual(1, serviceAreas.Count);
            Assert.IsTrue(serviceAreas.Contains("service area1"));
        }

        [TestMethod]
        public void TestParsingServiceAreasSimpleList2()
        {
            List<string> serviceAreasAndProducts = new List<string> 
            {
                "service area1",
                "service area1|Product1" 
            };
            var serviceAreas = ModelConverters.ParseServiceAreas(serviceAreasAndProducts);
            Assert.IsNotNull(serviceAreas);
            Assert.AreEqual(1, serviceAreas.Count);
            Assert.IsTrue(serviceAreas.Contains("service area1"));
        }

        [TestMethod]
        public void TestParsingProductNames()
        {
            //[service area1, service area1|Product1, service area1|Product2, service area2, service area2|Product1]
            var serviceAreasAndProducts = new List<string>
            {
                "service area1",
                "service area1|Product1",
                "service area1|Product2", 
                "service area2",
                "service area2|Product1"
            };
            var productNames = ModelConverters.ParseProductNames(serviceAreasAndProducts);
            Assert.IsNotNull(productNames);
            Assert.AreEqual(2, productNames.Count);
            Assert.IsTrue(productNames.Contains("Product1"));
            Assert.IsTrue(productNames.Contains("Product2"));
        }

        [TestMethod]
        public void TestParsingProductNamesNullList()
        {
            List<string> serviceAreasAndProducts = null;
            var productNames = ModelConverters.ParseProductNames(serviceAreasAndProducts);
            Assert.IsNotNull(productNames);
            Assert.AreEqual(0, productNames.Count);
        }
        
        [TestMethod]
        public void TestParsingProductNamesSimpleList()
        {
            List<string> serviceAreasAndProducts = new List<string> { "service area1" };
            var productNames = ModelConverters.ParseProductNames(serviceAreasAndProducts);
            Assert.IsNotNull(productNames);
            Assert.AreEqual(0, productNames.Count);
        }
        
        [TestMethod]
        public void TestParsingProductNamesSimpleList2()
        {
            List<string> serviceAreasAndProducts = new List<string> 
            {
                "service area1",
                "service area1|Product1" 
            };
            var productNames = ModelConverters.ParseProductNames(serviceAreasAndProducts);
            Assert.IsNotNull(productNames);
            Assert.AreEqual(1, productNames.Count);
            Assert.IsTrue(productNames.Contains("Product1"));
        }
    }
}
