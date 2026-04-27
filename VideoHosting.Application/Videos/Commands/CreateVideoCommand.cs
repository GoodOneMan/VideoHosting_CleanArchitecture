using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Http;
using VideoHosting.Application.Common.Interfaces;
using VideoHosting.Domain.Entities;
using VideoHosting.Domain.Enums;

namespace VideoHosting.Application.Videos.Commands
{


    /// <summary>
    /// Команда на создание видео: загрузка файла и сохранение метаданных.
    /// </summary>
    public class CreateVideoCommand : IRequest<Guid>
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public IFormFile VideoFile { get; set; } = null!;
    }

    // Валидатор
    public class CreateVideoCommandValidator : AbstractValidator<CreateVideoCommand>
    {
        public CreateVideoCommandValidator()
        {
            RuleFor(v => v.Title)
                .NotEmpty().MaximumLength(200);
            RuleFor(v => v.VideoFile)
                .NotNull().WithMessage("Файл обязателен")
                .Must(f => f.Length > 0).WithMessage("Файл пуст")
                .Must(f => f.ContentType.StartsWith("video/")).WithMessage("Файл должен быть видео");
        }
    }

    // Обработчик
    public class CreateVideoCommandHandler : IRequestHandler<CreateVideoCommand, Guid>
    {
        private readonly IApplicationDbContext _context;
        private readonly IFileStorage _fileStorage;

        public CreateVideoCommandHandler(IApplicationDbContext context, IFileStorage fileStorage)
        {
            _context = context;
            _fileStorage = fileStorage;
        }

        public async Task<Guid> Handle(CreateVideoCommand request, CancellationToken cancellationToken)
        {
            // Сохраняем файл через абстракцию хранилища
            var fileIdentifier = await _fileStorage.SaveFileAsync(
                request.VideoFile.OpenReadStream(),
                request.VideoFile.FileName,
                request.VideoFile.ContentType,
                cancellationToken);

            // Создаём сущность Video
            var video = new Video
            {
                Id = Guid.NewGuid(),
                Title = request.Title,
                Description = request.Description,
                FileName = request.VideoFile.FileName,
                FilePath = fileIdentifier,   // храним идентификатор (например, "videos/guid.mp4")
                ContentType = request.VideoFile.ContentType,
                Size = request.VideoFile.Length,
                CreatedAt = DateTime.UtcNow,
                Status = VideoStatus.Active
            };

            _context.Videos.Add(video);
            await _context.SaveChangesAsync(cancellationToken);

            return video.Id;
        }
    }
}
