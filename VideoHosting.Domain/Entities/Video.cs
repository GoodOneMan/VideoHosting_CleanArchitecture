using VideoHosting.Domain.Enums;

namespace VideoHosting.Domain.Entities;

/// <summary>
/// Видеофайл с метаданными.
/// </summary>
public class Video
{
    public Guid Id { get; set; }

    /// <summary>
    /// Оригинальное название файла.
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Описание видео.
    /// </summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// Уникальное имя файла, сгенерированное при загрузке (например, Guid + расширение).
    /// </summary>
    public string FileName { get; set; } = string.Empty;

    /// <summary>
    /// Путь (относительный или абсолютный) к хранилищу.
    /// </summary>
    public string FilePath { get; set; } = string.Empty;

    /// <summary>
    /// MIME-тип (video/mp4, video/webm и т.д.).
    /// </summary>
    public string ContentType { get; set; } = string.Empty;

    /// <summary>
    /// Размер файла в байтах.
    /// </summary>
    public long Size { get; set; }

    /// <summary>
    /// Длительность видео (опционально, можно вычислить позже).
    /// </summary>
    public TimeSpan? Duration { get; set; }

    public VideoStatus Status { get; set; } = VideoStatus.Active;

    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}