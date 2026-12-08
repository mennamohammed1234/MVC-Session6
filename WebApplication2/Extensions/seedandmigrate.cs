using Microsoft.EntityFrameworkCore;
using WebApplication2.Dataseeding;
using WebApplication2.Dbcontext;

namespace WebApplication2.Extensions
{
    public static class seedandmigrate
    {
        public static async Task seedandmigrateasync (this WebApplication app)
        {
            using var scope = app.Services.CreateScope();

            var dbcontext = scope.ServiceProvider.GetRequiredService<Gymcontxt>();
            if (dbcontext.Database.GetPendingMigrations().Count() > 0)
            {
                dbcontext.Database.Migrate();
            }
             var path = Path.Combine(app.Environment.ContentRootPath, "wwwroot", "files");
            await sedding_plane.seedAsync(dbcontext, path, default);
        }
    }
}
