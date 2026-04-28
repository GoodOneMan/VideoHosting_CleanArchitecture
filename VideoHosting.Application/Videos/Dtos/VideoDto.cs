using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VideoHosting.Application.Videos.Dtos
{
    //public class VideoDto
    //{
    //    public Guid Id { get; set; }
    //    public string Title { get; set; } = string.Empty;
    //    public string Description { get; set; } = string.Empty;
    //    public string FileName { get; set; } = string.Empty;
    //    public string ContentType { get; set; } = string.Empty;
    //    public long Size { get; set; }
    //    public TimeSpan? Duration { get; set; }
    //    public DateTime CreatedAt { get; set; }
    //}

    public record VideoDto(Guid Id, string Title, string Description, string FileName,
        string ContentType, long Size, TimeSpan? Duration, DateTime CreatedAt);
}
