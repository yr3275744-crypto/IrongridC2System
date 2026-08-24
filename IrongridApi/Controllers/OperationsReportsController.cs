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
        [HttpGet("unit/{unitId}/assets")]
        public async Task<ActionResult<IEnumerable<AssetsByUnitDto>>> GetAssetsOfUnit(int unitId)
        {
            var result = await ReportsService.AssetsByUnits(unitId);
            if (result == null)
            {
                return NotFound();
            }
            return Ok(result);
        }
        [HttpGet("summary-by-unit")]
        public async Task<ActionResult<IEnumerable<SummaryByUnitDto>>> SummaryByUnit()
        {
            var result = await ReportsService.SummaryByUnit();
            return Ok(result);
        }
    }
}
