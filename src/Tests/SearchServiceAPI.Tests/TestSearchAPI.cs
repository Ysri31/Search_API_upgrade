using IT.INS.SearchServiceAPI.Controllers;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using SearchService.Common;
using SearchService.SolrConnector;
using System.Linq;

namespace SearchServiceAPI.Tests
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
            var queryContentId = "OM984902";
            var searchController = GetSearchController();
            var contentQuery = new ContentQuery()
            {
                SearchQuery = queryContentId
            };
            var response = searchController.Search(contentQuery).Result;
            Assert.IsNotNull(response.ContentResults);
            Assert.IsTrue(response.ContentResults.Any());
            var firstResult = response.ContentResults.First();
            Assert.AreEqual(queryContentId, firstResult.ContentId);
        }
        
        [TestMethod]
        public void SearchByTitleReturnsCorrectResult()
        {
            var queryContentId = "battery";
            var searchController = GetSearchController();

            var contentQuery = new ContentQuery()
            {
                SearchQuery = queryContentId
            };
            var response = searchController.Search(contentQuery).Result;
            Assert.IsNotNull(response.ContentResults);
            Assert.IsTrue(response.ContentResults.Any());
            var firstResult = response.ContentResults.First();
            Assert.IsTrue(firstResult.Title.Contains(queryContentId, System.StringComparison.OrdinalIgnoreCase));
        }

        private SearchController GetSearchController()
        {
            var solrContentSearch = ServiceProvider.GetService<ContentSearch>();
            var searchController = new SearchController(solrContentSearch);
            return searchController;
        }
    }
}
