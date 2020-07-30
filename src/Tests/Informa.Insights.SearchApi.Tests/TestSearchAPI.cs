using Informa.Insights.SearchApi.Controllers;
using Informa.Insights.SearchApi.Controllers.Implementations;
using Informa.Insights.SearchApi.Models;
using Informa.Insights.SearchApi.SolrConnector;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.VisualStudio.TestTools.UnitTesting;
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
