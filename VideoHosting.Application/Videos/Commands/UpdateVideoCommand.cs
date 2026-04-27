using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using FluentValidation;
using MediatR;
using VideoHosting.Application.Common.Interfaces;
using VideoHosting.Domain.Entities;
using VideoHosting.Domain.Enums;

namespace VideoHosting.Application.Videos.Commands
{


    public class UpdateVideoCommand : IRequest
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
    }

    public class UpdateVideoCommandValidator : AbstractValidator<UpdateVideoCommand>
    {
        public UpdateVideoCommandValidator()
        {
            RuleFor(v => v.Id).NotEmpty();
            RuleFor(v => v.Title).NotEmpty().MaximumLength(200);
        }
    }

    public class UpdateVideoCommandHandler : IRequestHandler<UpdateVideoCommand>
    {
        private readonly IApplicationDbContext _context;

        public UpdateVideoCommandHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task Handle(UpdateVideoCommand request, CancellationToken cancellationToken)
        {
            var video = await _context.Videos.FindAsync(new object[] { request.Id }, cancellationToken);
            if (video == null || video.Status == VideoStatus.Deleted)
                throw new NotFoundException(nameof(Video), request.Id);

            video.Title = request.Title;
            video.Description = request.Description;
            video.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync(cancellationToken);
        }
    }

    // Базовое исключение NotFoundException (можно определить в Application.Common)
    public class NotFoundException : Exception
    {
        public NotFoundException(string name, object key) : base($"Entity \"{name}\" ({key}) not found.") { }
    }
}
