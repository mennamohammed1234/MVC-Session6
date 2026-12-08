using WebApplication2.Service.Intefaces;

namespace WebApplication2.Service.clacss
{
    public class Attachment : IAttachment
    {
        private IWebHostEnvironment _env;
        private readonly List<string> extens = [".jpg", ".jpeg", ".png"];
        public Attachment(IWebHostEnvironment env)
        {
            _env=env;
        }
        public async Task<string?>? uploadfile(Stream stream, string filenamee, string folder, CancellationToken ct)
        {
            if (stream == null) return null;
            if (stream.Length == 0) return null;
            if(stream.Length>5*1024*1024) return null;
            if(!extens.Contains( Path.GetExtension(filenamee))) return null;
            var filename = $"{Guid.NewGuid()}{filenamee}";
            var folderpath = path(folder);
            Directory.CreateDirectory(folderpath);
            var filepath= Path.Combine(folderpath, filename);

            var filestream = new FileStream(filepath,FileMode.CreateNew);

            await stream.CopyToAsync(filestream,ct);
          
            return filename;
            


        }

        private string path(string FolderName)
        {
            return Path.Combine(_env.ContentRootPath, FolderName);
        }

       public bool deletefile(string filename, string folder)
        {
            if(string.IsNullOrEmpty(folder)|| string.IsNullOrEmpty(filename)) return false;

            try
            {
                var fullpath = Path.Combine(path(folder), Path.GetFileName(filename));
                if (!File.Exists(fullpath)) return false;

                File.Delete(fullpath);
                return true;
            }
            catch (Exception ex) {
                return false;
            }
        }
    }
}
