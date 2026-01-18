using Microsoft.IdentityModel.Tokens;
using PlatformService.Models;
using System.Xml.Serialization;

namespace PlatformService.Data
{
    public static class PrepDb
    {
        public static void PrepPopulation(IApplicationBuilder app)
        {
            using (var serviceScope = app.ApplicationServices.CreateScope())
            {
                SeedData(serviceScope.ServiceProvider.GetService<AppDbContext>());
            }
        }
        private static void SeedData(AppDbContext context)
        {
            if (!context.Platforms.Any())
            {
                Console.Write("-----------> SEEDING DATA <-----------");

                context.Platforms.AddRange(
                    new Platform { Name = "Java", Publisher = "Oracle", Cost = "Free" },
                    new Platform { Name = "Python", Publisher = "Python Software Foundation", Cost = "Free" },
                    new Platform { Name = "Node.js", Publisher = "OpenJS Foundation", Cost = "Free" },
                    new Platform { Name = "Go", Publisher = "Google", Cost = "Free" },
                    new Platform { Name = "Ruby", Publisher = "Ruby Community", Cost = "Free" },
                    new Platform { Name = "PHP", Publisher = "The PHP Group", Cost = "Free" }
                );

                context.SaveChanges();
            }
            else
            {
                Console.Write("-----------> DB ALREADY HAVA DATA <-----------");
            }
        }
    }
}
