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
            var queryContentId = "12345";
            var solrContentSearch = ServiceProvider.GetService<ContentSearch>();
            var searchController = new SearchController(solrContentSearch);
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
            var queryContentId = "foo";
            var solrContentSearch = ServiceProvider.GetService<ContentSearch>();
            var searchController = new SearchController(solrContentSearch);

            var contentQuery = new ContentQuery()
            {
                SearchQuery = queryContentId
            };
            var response = searchController.Search(contentQuery).Result;
            Assert.IsNotNull(response.ContentResults);
            Assert.IsTrue(response.ContentResults.Any());
            var firstResult = response.ContentResults.First();
            Assert.IsTrue(firstResult.Title.Contains(queryContentId));
        }

        private SearchController GetSearchController()
        {
            var solrContentSearch = ServiceProvider.GetService<ContentSearch>();
            var searchController = new SearchController(solrContentSearch);
            return searchController;
        }
    }
}
