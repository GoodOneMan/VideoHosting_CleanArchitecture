using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using MediatR;
using Microsoft.EntityFrameworkCore;
using VideoHosting.Application.Common.Exceptions;
using VideoHosting.Application.Common.Interfaces;
using VideoHosting.Application.Videos.Commands;
using VideoHosting.Domain.Entities;
using VideoHosting.Domain.Enums;

namespace VideoHosting.Application.Videos.Queries
{

    /// <summary>
    /// Запрос на получение потока видеофайла для последующей отдачи клиенту.
    /// </summary>
    public class GetVideoStreamQuery : IRequest<VideoStreamResult>
    {
        public Guid VideoId { get; set; }
    }

    /// <summary>
    /// Результат: поток, contentType, длина файла.
    /// </summary>
    public record VideoStreamResult(Stream Stream, string ContentType, long FileLength);

    public class GetVideoStreamQueryHandler : IRequestHandler<GetVideoStreamQuery, VideoStreamResult>
    {
        private readonly IApplicationDbContext _context;
        private readonly IFileStorage _fileStorage;

        public GetVideoStreamQueryHandler(IApplicationDbContext context, IFileStorage fileStorage)
        {
            _context = context;
            _fileStorage = fileStorage;
        }

        public async Task<VideoStreamResult> Handle(GetVideoStreamQuery request, CancellationToken cancellationToken)
        {
            var video = await _context.Videos
                .FirstOrDefaultAsync(v => v.Id == request.VideoId && v.Status == VideoStatus.Active, cancellationToken);

            if (video == null)
                throw new NotFoundException(nameof(Video), request.VideoId);

            var stream = await _fileStorage.ReadFileAsync(video.FilePath, cancellationToken);
            return new VideoStreamResult(stream, video.ContentType, video.Size);
        }
    }
}
