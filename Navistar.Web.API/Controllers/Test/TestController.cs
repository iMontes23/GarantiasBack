using System;
using Microsoft.AspNetCore.Mvc;

namespace Navistar.Web.API.Controllers.Test
{
    [ApiController]
    [Route("api/test")]
    public class TestController : Controller
    {
        [HttpGet("CheckStatus")]
        public ActionResult CheckStatus() {
            return Ok(new { status = "API running", timeSpan = DateTime.UtcNow });
        }
    }
}
