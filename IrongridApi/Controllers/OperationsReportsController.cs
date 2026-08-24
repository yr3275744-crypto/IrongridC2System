using IrongridApi.Models.DTOs;
using IrongridApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace IrongridApi.Controllers
{
    [ApiController]
    [Route("api/reports")]
    public class OperationsReportsController : ControllerBase
    {
        public OperationsReportsService ReportsService { get; set; }
        public OperationsReportsController(
            OperationsReportsService reportsService)
        {
            ReportsService = reportsService;
        }
        [HttpGet("critical-assets")]
        public async Task<ActionResult<CriticalAssetDto>> GetCriticalAssetsAsync()
        {
            var result = await ReportsService.CriticalAssets();
            return Ok(result);
        }
    }
}
