using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using PlatformService.Data.Repos.Interface;
using PlatformService.DTOs;

namespace PlatformService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PlatformsController(IPlatformRepo repository, IMapper mapper) : ControllerBase
    {
        [HttpGet]
        public ActionResult<IEnumerable<PlatformReadDTO>> GetPlatforms()
        {
            var platformItems = mapper.Map<IEnumerable<PlatformReadDTO>>(repository.GetAllPlatforms());

            return Ok(platformItems);
        }

        [HttpGet("Hello/{id:int}", Name="Helloooo")]
        public ActionResult<PlatformReadDTO> GetPlatformById(int id)
        {
            var platform = repository.GetPlatformById(id);

            if (platform is null) return NotFound();

            var platformDto = mapper.Map<PlatformReadDTO>(platform);

            return Ok(platformDto);
        }
    }
}
