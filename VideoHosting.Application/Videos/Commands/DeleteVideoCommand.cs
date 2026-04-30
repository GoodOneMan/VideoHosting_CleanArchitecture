using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using VideoHosting.Application.Common.Exceptions;
using VideoHosting.Application.Common.Interfaces;
using VideoHosting.Domain.Entities;
using VideoHosting.Domain.Enums;

namespace VideoHosting.Application.Videos.Commands
{

    public class DeleteVideoCommand : IRequest
    {
        public Guid Id { get; set; }
    }

    public class DeleteVideoCommandHandler : IRequestHandler<DeleteVideoCommand>
    {
        private readonly IApplicationDbContext _context;
        private readonly IFileStorage _fileStorage;

        public DeleteVideoCommandHandler(IApplicationDbContext context, IFileStorage fileStorage)
        {
            _context = context;
            _fileStorage = fileStorage;
        }

        public async Task Handle(DeleteVideoCommand request, CancellationToken cancellationToken)
        {
            var video = await _context.Videos.FindAsync(new object[] { request.Id }, cancellationToken);
            if (video == null || video.Status == VideoStatus.Deleted)
                throw new NotFoundException(nameof(Video), request.Id);

            // мягкое удаление: меняем статус
            video.Status = VideoStatus.Deleted;
            video.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync(cancellationToken);

            // физическое удаление файла (опционально, можно отложить)
            await _fileStorage.DeleteFileAsync(video.FilePath, cancellationToken);

        }
    }
}
