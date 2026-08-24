using IrongridApi.Models.DTOs;
using IrongridApi.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace IrongridApi.Controllers
{
    [ApiController]
    [Route("api/assets-status")]
    public class AssetsStatusController : ControllerBase
    {
        public AssetsStatusRepository StatusRepository { get; set; }
        public AssetsStatusController(AssetsStatusRepository statusRepository)
        {
            StatusRepository = statusRepository;
        }
        [HttpGet]
        public async Task<ActionResult<IEnumerable<AssetWithStatusDto>>> GetAll(
            [FromQuery] string? processedStatus)
        {
            if (processedStatus == null)
            {
                var result = await StatusRepository.GetAllAsync();
                return Ok(result);
            }
            else
            {
                var result = await StatusRepository.GetByProcessedStatus(processedStatus);
                return Ok(result);
            }
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<AssetWithStatusDto>> GetByIdAsync(int id)
        {
            var result = await StatusRepository.GetByIdAsync(id);
            if (result == null)
            {
                return NotFound();
            }
            return Ok(result);
        }
        ////[HttpGet(Name = $"api/assets-status{QueryString}")]
        //public async Task<ActionResult<IEnumerable<GetAssetDto>>> GetByProcessedStatus(
        //    [FromQuery] string processedStatus)
        //{
        //    var result = await StatusRepository.GetByProcessedStatus(processedStatus);
        //    return Ok(result);
        //}
    }
}
