using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Options;
using VideoHosting.Application.Common.Interfaces;

namespace VideoHosting.Infrastructure.FileStorage
{
    public class LocalFileStorageOptions
    {
        public string RootPath { get; set; } = "wwwroot/videos";
        public string UrlPrefix { get; set; } = "/videos";
    }

    public class LocalFileStorage : IFileStorage
    {
        private readonly LocalFileStorageOptions _options;

        public LocalFileStorage(IOptions<LocalFileStorageOptions> options)
        {
            _options = options.Value;
            // Убедимся, что директория существует
            Directory.CreateDirectory(_options.RootPath);
        }

        public async Task<string> SaveFileAsync(Stream fileStream, string originalFileName, string contentType, CancellationToken cancellationToken)
        {
            // Генерируем уникальное имя для файла, сохраняя расширение
            var extension = Path.GetExtension(originalFileName);
            var uniqueName = $"{Guid.NewGuid()}{extension}";
            var relativePath = Path.Combine(_options.UrlPrefix.TrimStart('/'), uniqueName);
            var fullPath = Path.Combine(_options.RootPath, uniqueName);

            using (var fileStreamOutput = new FileStream(fullPath, FileMode.Create, FileAccess.Write))
            {
                await fileStream.CopyToAsync(fileStreamOutput, cancellationToken);
            }

            // Возвращаем идентификатор, по которому потом можно найти файл
            return relativePath; // например "videos/guid.mp4"
        }

        public Task<Stream> ReadFileAsync(string fileIdentifier, CancellationToken cancellationToken)
        {
            // fileIdentifier может быть относительным путем, преобразуем в абсолютный
            var fullPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", fileIdentifier.TrimStart('/'));
            if (!File.Exists(fullPath))
                throw new FileNotFoundException($"Video file not found: {fileIdentifier}");

            var stream = new FileStream(fullPath, FileMode.Open, FileAccess.Read, FileShare.Read, bufferSize: 4096, useAsync: true);
            return Task.FromResult<Stream>(stream);
        }

        public Task DeleteFileAsync(string fileIdentifier, CancellationToken cancellationToken)
        {
            var fullPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", fileIdentifier.TrimStart('/'));
            if (File.Exists(fullPath))
                File.Delete(fullPath);
            return Task.CompletedTask;
        }

        public async Task<FileInfoResult?> GetFileInfoAsync(string fileIdentifier, CancellationToken cancellationToken)
        {
            var fullPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", fileIdentifier.TrimStart('/'));
            if (!File.Exists(fullPath))
                return null;

            var fileInfo = new FileInfo(fullPath);
            // Для ContentType можно получить из расширения или хранить отдельно, здесь для простоты определим позже
            var contentType = "video/mp4"; // Упрощённо; в реальности нужно маппить по расширению

            return new FileInfoResult(fullPath, contentType, fileInfo.Length);
        }
    }
}
