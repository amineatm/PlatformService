using Microsoft.EntityFrameworkCore;
using PlatformService.Data.Repos.Interface;
using PlatformService.Models;

namespace PlatformService.Data.Repos
{
    public class PlatformRepo(AppDbContext _context) : IPlatformRepo
    {
        public void CreatePlatform(Platform platform)
        {
            ArgumentNullException.ThrowIfNull(platform);
            _context.Add(platform);
        }

        public IEnumerable<Platform> GetAllPlatforms() => _context.Platforms.ToList();


        public Platform GetPlatformById(int id) => _context.Platforms.First(x => x.Id == id);


        public bool SaveChanges() => (_context.SaveChanges() >= 0);

    }
}
