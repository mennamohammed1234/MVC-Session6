using Microsoft.EntityFrameworkCore;
using System.Numerics;
using System.Text.Json;
using WebApplication2.Dbcontext;

namespace WebApplication2.Dataseeding
{
    public static class sedding_plane
    {
        public static async Task seedAsync(  Gymcontxt gymcontxt  ,string folderpath,    CancellationToken ct)
        {
            try
            {
                if (await gymcontxt.planes.AnyAsync(ct))
                {
                    var plans = GETPLANESFROMDIC<Entites.Plane>(folderpath, "Plans.Json");

                   await  gymcontxt.AddRangeAsync(plans,ct);
                  await  gymcontxt.SaveChangesAsync(ct);
                    
                }
            }
            catch(Exception) {
                throw;
            }
        }

       private static List<T> GETPLANESFROMDIC<T>(string folder,string filepath)
        {
            var path = Path.Combine(folder, filepath);
            if (!File.Exists(path))
            {
                throw new FileNotFoundException($"{path}");
            }
            var jsonn= File.ReadAllText(path);
            var options=new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            return JsonSerializer.Deserialize<List<T>>(jsonn, options) ?? [];

        }
    }
}
