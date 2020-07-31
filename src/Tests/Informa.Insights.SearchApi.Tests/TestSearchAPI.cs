using Informa.Insights.SearchApi.Controllers;
using Informa.Insights.SearchApi.Controllers.Implementations;
using Informa.Insights.SearchApi.Models;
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
    public class TestSearchAPI : TestBase
    {
        [TestInitialize]
        public void Init()
        {
            InitializeTest();
        }

        [TestMethod]
        public void SearchByContentIDReturnsCorrectResult()
        {
            var queryContentId = "OM984811";
            var searchController = GetSearchApiController();
            var contentQuery = new ContentQuery()
            {
                SearchQuery = queryContentId
            };
            var actionResult = searchController.SearchPost(contentQuery).Result;
            var response = GetContentQueryResponse(actionResult);
            Assert.IsNotNull(response.ContentResults);
            Assert.IsTrue(response.ContentResults.Any());
            var firstResult = response.ContentResults.First();
            Assert.AreEqual(queryContentId, firstResult.ContentId);
        }
        
        [TestMethod]
        public void SearchByTitleReturnsCorrectResult()
        {
            var searchQuery = "Digest";
            var searchController = GetSearchApiController();

            var contentQuery = new ContentQuery()
            {
                SearchQuery = searchQuery
            };
            var response = searchController.SearchPost(contentQuery).Result;
            var results = GetContentQueryResponse(response);
            Assert.IsNotNull(results.ContentResults);
            Assert.IsTrue(results.ContentResults.Any());
            var firstResult = results.ContentResults.First();
            Assert.IsTrue(firstResult.Title.Contains(searchQuery, System.StringComparison.OrdinalIgnoreCase));
        }

        private const string TEST_CONTENT_ID = "OM000001";

        [TestMethod]
        public void UpdateContentAddOns()
        {
            var contentId = TEST_CONTENT_ID;
            var searchController = GetSearchApiController();
            var addonCodes = new List<string>()
            {
                "TBETTS"
            };
            var productCodes = new List<string>();
            var contentUpdates = new ContentUpdates()
            {
                Updates = new List<ContentUpdate>()
                {
                    new ContentUpdate()
                    {
                        ContentId = contentId,
                        ProductCodes = productCodes,
                        AddOnCodes = addonCodes
                    }
                }
            };

            var rawResponse = searchController.UpdateContentPost(contentUpdates).Result;
            Assert.IsNotNull(rawResponse);
            var objectResponse = rawResponse as ObjectResult;
            var response = objectResponse.Value as ContentUpdateResponse;
            Assert.IsNotNull(response);
            Assert.IsNotNull(response.ContentUpdateResults);
            Assert.IsTrue(response.ContentUpdateResults.Any(r => r.ContentId == contentId));
            var contentResult = response.ContentUpdateResults.FirstOrDefault(r => r.ContentId == contentId);
            Assert.IsTrue(contentResult.Exists);
            Assert.IsTrue(contentResult.Updated);
        }

        [TestMethod]
        public void UpdateContentProductCodes()
        {
            var contentId = TEST_CONTENT_ID;
            var searchController = GetSearchApiController();
            var addonCodes = new List<string>();
            var productCodes = new List<string>()
            {
                "Product1",
                "Product2"
            };
            var contentUpdates = new ContentUpdates()
            {
                Updates = new List<ContentUpdate>()
                {
                    new ContentUpdate()
                    {
                        ContentId = contentId,
                        ProductCodes = productCodes,
                        AddOnCodes = addonCodes
                    }
                }
            };

            var rawResponse = searchController.UpdateContentPost(contentUpdates).Result;
            Assert.IsNotNull(rawResponse);
            var objectResponse = rawResponse as ObjectResult;
            var response = objectResponse.Value as ContentUpdateResponse;
            Assert.IsNotNull(response);
            Assert.IsNotNull(response.ContentUpdateResults);
            Assert.IsTrue(response.ContentUpdateResults.Any(r => r.ContentId == contentId));
            var contentResult = response.ContentUpdateResults.FirstOrDefault(r => r.ContentId == contentId);
            Assert.IsTrue(contentResult.Exists);
            Assert.IsTrue(contentResult.Updated);
        }

        [TestMethod]
        public void UpdateContentProductCodesAndAddOnCodes()
        {
            var contentId = TEST_CONTENT_ID;
            var searchController = GetSearchApiController();
            var addonCodes = new List<string>()
            {
                "TBETTS1",
                "TBETTS2"
            };
            var productCodes = new List<string>()
            {
                "Product1",
                "Product2"
            };
            var contentUpdates = new ContentUpdates()
            {
                Updates = new List<ContentUpdate>()
                {
                    new ContentUpdate()
                    {
                        ContentId = contentId,
                        ProductCodes = productCodes,
                        AddOnCodes = addonCodes
                    }
                }
            };

            var rawResponse = searchController.UpdateContentPost(contentUpdates).Result;
            Assert.IsNotNull(rawResponse);
            var objectResponse = rawResponse as ObjectResult;
            var response = objectResponse.Value as ContentUpdateResponse;
            Assert.IsNotNull(response);
            Assert.IsNotNull(response.ContentUpdateResults);
            Assert.IsTrue(response.ContentUpdateResults.Any(r => r.ContentId == contentId));
            var contentResult = response.ContentUpdateResults.FirstOrDefault(r => r.ContentId == contentId);
            Assert.IsTrue(contentResult.Exists);
            Assert.IsTrue(contentResult.Updated);
        }

        /// <summary>
        /// Set this product back to no products or add-ons
        /// </summary>
        [TestMethod]
        public void ResetContentProductCodesAndAddOns()
        {
            var contentId = TEST_CONTENT_ID;
            var searchController = GetSearchApiController();
            var addonCodes = new List<string>();
            var productCodes = new List<string>();
            var contentUpdates = new ContentUpdates()
            {
                Updates = new List<ContentUpdate>()
                {
                    new ContentUpdate()
                    {
                        ContentId = contentId,
                        ProductCodes = productCodes,
                        AddOnCodes = addonCodes
                    }
                }
            };

            var rawResponse = searchController.UpdateContentPost(contentUpdates).Result;
            Assert.IsNotNull(rawResponse);
            var objectResponse = rawResponse as ObjectResult;
            var response = objectResponse.Value as ContentUpdateResponse;
            Assert.IsNotNull(response);
            Assert.IsNotNull(response.ContentUpdateResults);
            Assert.IsTrue(response.ContentUpdateResults.Any(r => r.ContentId == contentId));
            var contentResult = response.ContentUpdateResults.FirstOrDefault(r => r.ContentId == contentId);
            Assert.IsTrue(contentResult.Exists);
            Assert.IsTrue(contentResult.Updated);
        }

        [TestMethod]
        public void GetContentProductCodesAndAddOns()
        {
            var contentId = TEST_CONTENT_ID;
            var contentUpdater = ServiceProvider.GetService<ContentUpdater>();

            var contentEntitlements = contentUpdater.GetContentEntitlements(contentId).Result;

            Assert.IsNotNull(contentEntitlements);
            var ce = contentEntitlements.FirstOrDefault();
            Assert.AreEqual(contentId, ce.ContentId);
            var addOnCodes = ce.AddOnCodes;
            var productCodes = ce.ProductCodes;
        }

        private ContentQueryResponse GetContentQueryResponse(IActionResult actionResult)
        {
            if (actionResult is ObjectResult)
            {
                var objResult = actionResult as ObjectResult;
                if (objResult.Value is ContentQueryResponse)
                {
                    var results = objResult.Value as ContentQueryResponse;
                    return results;
                }
                else
                {
                    Assert.Fail("Expected ContentQueryResponse");
                }
            }
            else
            {
                Assert.Fail("Invalid result");
            }
            return null;
        }

        private SearchApiController GetSearchApiController()
        {
            var solrContentSearch = ServiceProvider.GetService<ContentSearch>();
            var contentUpdater = ServiceProvider.GetService<ContentUpdater>();
            var searchImpl = new SearchControllerImpl(solrContentSearch, contentUpdater);
            var lookupImpl = new LookupControllerImpl(solrContentSearch);
            var b2BImpl = new B2BControllerImpl(solrContentSearch);
            var searchController = new SearchApiController(searchImpl, lookupImpl, b2BImpl);
            return searchController;
        }
    }
}
