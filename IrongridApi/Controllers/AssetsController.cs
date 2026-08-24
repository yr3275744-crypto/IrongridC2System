using IrongridApi.Models;
using IrongridApi.Models.DTOs;
using IrongridApi.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace IrongridApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class assetsController : ControllerBase
    {
        public AssetsRepository AssetsRepository { get; set; }
        public UnitsRepository UnitsRepository { get; set; }
        public assetsController(AssetsRepository assetsRepository,
            UnitsRepository unitsRepository,
            AssetsStatusRepository assetsStatusRepository)
        {
            AssetsRepository = assetsRepository;
            UnitsRepository = unitsRepository;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<GetAssetDto>> GetAssetByIdAsync(int id)
        {
            var exist = await AssetsRepository.GetByIdAsync(id);
            if (exist == null)
            {
                return NotFound();
            }
            GetAssetDto assetDto = new GetAssetDto
            {
                Id = exist.Id,
                AssetType = exist.AssetType,
                UnitId = exist.UnitId,
                AssetSerial = exist.AssetSerial
            };
            return Ok(assetDto);
        }
        [HttpPost("units")]
        public async Task<StatusCodeResult> AddUnit(UnitFromClientDto clientDto)
        {
            Unit unit = new Unit
            {
                Sector = clientDto.Sector,
                UnitName = clientDto.UnitName
            };
            bool exist = await UnitsRepository.AddAsync(unit);
            if (exist == true)
            {
                return StatusCode(201);
            }
            return BadRequest();
        }
        //[HttpGet("units")]
        //public async Task<ActionResult<IEnumerable<Unit>>> GetAllAsync()
        //{
        //    var result = await UnitsRepository.GetAllAsync();
        //    return Ok(result);
        //}
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateAssetAsync(int id, AssetFromClientDto clientDto)
        {
            var unitExist = await UnitsRepository.GetByIdAsync(clientDto.UnitId);
            if (unitExist == null)
            {
                return BadRequest("Unit id not found.");
            }
            Asset? exist = await AssetsRepository.UpdateAsync(id, clientDto);
            if (exist == null)
            {
                return NotFound();
            }
            GetAssetDto assetDto = new GetAssetDto
            {
                Id = exist.Id,
                AssetType = exist.AssetType,
                UnitId = exist.UnitId,
                AssetSerial = exist.AssetSerial
            };
            return Ok(assetDto);
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAssetAsync(int id)
        {
            bool result = await AssetsRepository.DeleteAsync(id);
            if (result == true)
            {
                return NoContent();
            }
            else
            {
                return NotFound();
            }
        }
    }
}
