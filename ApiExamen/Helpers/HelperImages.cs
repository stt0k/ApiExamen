using ApiExamen.Models;
using FileInfoModel = ApiExamen.Models.FileInfo;

namespace ApiExamen.Helpers
{
    public class HelperImages
    {
        private readonly string _uploadsPath;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public HelperImages(IWebHostEnvironment environment, IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;

            string webRootPath = environment.WebRootPath;

            if (string.IsNullOrWhiteSpace(webRootPath))
            {
                webRootPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
            }

            _uploadsPath = Path.Combine(webRootPath, "uploads");
            Directory.CreateDirectory(_uploadsPath);
        }

        public async Task<FileInfoModel> UploadImageBase64Async(BlobModel model, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(model.FileName))
            {
                throw new ArgumentException("FileName is required.");
            }

            if (string.IsNullOrWhiteSpace(model.FileContent))
            {
                throw new ArgumentException("FileContent is required.");
            }

            string base64 = model.FileContent;

            if (base64.Contains(',', StringComparison.Ordinal))
            {
                string[] parts = base64.Split(',', 2);
                base64 = parts[1];
            }

            byte[] bytes = Convert.FromBase64String(base64);

            string extension = Path.GetExtension(model.FileName);
            string storedFileName = string.IsNullOrWhiteSpace(extension)
                ? $"{Guid.NewGuid():N}"
                : $"{Guid.NewGuid():N}{extension}";

            string fullPath = Path.Combine(_uploadsPath, storedFileName);

            await File.WriteAllBytesAsync(fullPath, bytes, cancellationToken);

            return new FileInfoModel
            {
                FileName = storedFileName,
                UrlPath = BuildAbsoluteUrl(storedFileName)
            };
        }

        public Task<IReadOnlyList<FileInfoModel>> GetImagesAsync(CancellationToken cancellationToken = default)
        {
            Directory.CreateDirectory(_uploadsPath);

            List<FileInfoModel> files = Directory
                .GetFiles(_uploadsPath)
                .Select(path => Path.GetFileName(path))
                .Select(fileName => new FileInfoModel
                {
                    FileName = fileName,
                    UrlPath = BuildAbsoluteUrl(fileName)
                })
                .ToList();

            return Task.FromResult<IReadOnlyList<FileInfoModel>>(files);
        }

        private string BuildAbsoluteUrl(string fileName)
        {
            HttpContext? context = _httpContextAccessor.HttpContext;

            if (context == null)
            {
                return $"/uploads/{Uri.EscapeDataString(fileName)}";
            }

            return $"{context.Request.Scheme}://{context.Request.Host}/uploads/{Uri.EscapeDataString(fileName)}";
        }
    }
}