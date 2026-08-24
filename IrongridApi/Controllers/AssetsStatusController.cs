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
    }
}
