using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SearchService.Config;
using Serilog;

namespace IT.INS.SearchServiceAPI.Controllers
{
    public class DefaultController : ControllerBase
    {
        private readonly string _solrBaseUri;
        private readonly AppSecrets _appSecrets;

        public DefaultController(AppSecrets appSecrets)
        {
            _appSecrets = appSecrets;
            _solrBaseUri = appSecrets.SolrBaseUri;
        }

        [HttpGet]
        [Route("~/")]
        public string Get()
        {
            try
            {
                string healthMessage = $"Alive.\n" +
                    $"SolrBaseUri={_solrBaseUri}";
                Log.Information(healthMessage);
                return healthMessage;
            }
            catch (Exception ex)
            {
                string healthMessage = $"Dead.\n" +
                    $"SolrBaseUri={_solrBaseUri}\n" +
                    $"{ex.Message} {ex.StackTrace}";
                Log.Error(healthMessage);
                return healthMessage;
            }
        }
    }
}
