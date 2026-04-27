using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VideoHosting.Application.Common.Interfaces
{
    /// <summary>
    /// Сервис для работы с файловым хранилищем (локальная FS, облако и т.д.).
    /// </summary>
    public interface IFileStorage
    {
        /// <summary>
        /// Сохраняет поток как файл и возвращает идентификатор (имя файла, путь).
        /// </summary>
        Task<string> SaveFileAsync(Stream fileStream, string originalFileName, string contentType, CancellationToken cancellationToken);

        /// <summary>
        /// Открывает поток для чтения файла по его идентификатору.
        /// </summary>
        Task<Stream> ReadFileAsync(string fileIdentifier, CancellationToken cancellationToken);

        /// <summary>
        /// Удаляет файл.
        /// </summary>
        Task DeleteFileAsync(string fileIdentifier, CancellationToken cancellationToken);

        /// <summary>
        /// Возвращает информацию о файле (размер, contentType) для стриминга.
        /// </summary>
        Task<FileInfoResult?> GetFileInfoAsync(string fileIdentifier, CancellationToken cancellationToken);
    }

    /// <summary>
    /// Результат информации о файле.
    /// </summary>
    public record FileInfoResult(string FilePath, string ContentType, long Length);
}
