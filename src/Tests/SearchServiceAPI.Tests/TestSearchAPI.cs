using IT.INS.SearchServiceAPI.Controllers;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using SearchService.Common;
using System.Linq;

namespace SearchServiceAPI.Tests
{
    [TestClass]
    public class TestSearchAPI
    {
        [TestMethod]
        public void SearchByContentIDReturnsCorrectResult()
        {
            var queryContentId = "12345";
            var searchController = new SearchController();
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
            var searchController = new SearchController();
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
    }
}
