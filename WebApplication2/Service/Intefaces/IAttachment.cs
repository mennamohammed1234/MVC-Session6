namespace WebApplication2.Service.Intefaces
{
    public interface IAttachment
    {
        Task<String?> uploadfile(Stream stream  ,String filename,string folder,CancellationToken ct);
        bool deletefile( String filename, string folder);
    }
}
