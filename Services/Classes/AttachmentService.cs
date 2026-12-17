using Gym_Project.Services.Interfaces;

namespace Gym_Project.Services.Classes
{
    public class AttachmentService : IAttachmentService
    {
        private const long MaxFileSize = 5 * 1024 * 1024;
        private static readonly string[] AllowExtensions = { ".jpg", ".jpeg", ".png" };
        private readonly IWebHostEnvironment ev;

        public AttachmentService(IWebHostEnvironment ev)
        {
            this.ev = ev;
        }

        public async Task<string?> UploadAsync(Stream fileStream, string fileName, string folderName, CancellationToken ct = default)
        {
            if (fileStream is null || !fileStream.CanRead) return null;

            if (fileStream.Length == 0) return null;

            if (fileStream.Length > MaxFileSize) return null;

            var Extension = Path.GetExtension(fileName);
            if (string.IsNullOrEmpty(Extension) || !AllowExtensions.Contains(Extension)) return null;

            var uploadFolderPath = GetFolderPath(folderName);
            Directory.CreateDirectory(uploadFolderPath);

            var storedFileName = $"{Guid.NewGuid()}{Extension}";

            var fileFullPath = Path.Combine(uploadFolderPath, storedFileName);

            try
            {
                using var fs = new FileStream(fileFullPath, FileMode.CreateNew, FileAccess.Write, FileShare.None);
                await fileStream.CopyToAsync(fs, ct);
                return storedFileName;

            }
            catch (Exception ex)
            {

                Console.WriteLine(ex.Message);
                return null;
            }
        }
        private string GetFolderPath(string folderName)
        {
            return Path.Combine(ev.ContentRootPath, folderName);
        }
        public bool Delete(string fileName, string folderName)
        {
            if (string.IsNullOrEmpty(fileName) || string.IsNullOrEmpty(folderName)) return false;

            try
            {
                var fullPath = Path.Combine(GetFolderPath(folderName), Path.GetFileName(fileName));
                if (!File.Exists(fullPath)) return false;

                File.Delete(fullPath);
                return true;
            }
            catch (Exception ex)
            {

                Console.WriteLine(ex.Message);
                return false;
            }
        }
        public (Stream stream, string ContentType)? GetFile(string fileName, string folderName)
        {
            if (string.IsNullOrEmpty(fileName) || string.IsNullOrEmpty(folderName)) return null;

            var fullPath = Path.Combine(GetFolderPath(folderName), Path.GetFileName(fileName));
            if (!File.Exists(fullPath)) return null;

            var contentType = Path.GetExtension(fullPath).ToLowerInvariant() switch
            {
                ".jpg" or ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                _ => "application/octet"
            };

            var stream = new FileStream(fullPath, FileMode.Open, FileAccess.Read);

            return (stream, contentType);
        }
    }

}
