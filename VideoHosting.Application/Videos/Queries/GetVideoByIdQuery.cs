using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using VideoHosting.Application.Common.Exceptions;
using VideoHosting.Application.Common.Interfaces;
using VideoHosting.Application.Videos.Commands;
using VideoHosting.Application.Videos.Dtos;
using VideoHosting.Domain.Entities;
using VideoHosting.Domain.Enums;

namespace VideoHosting.Application.Videos.Queries
{
    public class GetVideoByIdQuery : IRequest<VideoDto>
    {
        public Guid Id { get; set; }
    }

    public class GetVideoByIdQueryHandler : IRequestHandler<GetVideoByIdQuery, VideoDto>
    {
        private readonly IApplicationDbContext _context;
        private readonly IMapper _mapper;

        public GetVideoByIdQueryHandler(IApplicationDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<VideoDto> Handle(GetVideoByIdQuery request, CancellationToken cancellationToken)
        {
            var video = await _context.Videos
                .FirstOrDefaultAsync(v => v.Id == request.Id && v.Status == VideoStatus.Active, cancellationToken);

            if (video == null)
                throw new NotFoundException(nameof(Video), request.Id);

            return _mapper.Map<VideoDto>(video);
        }
    }
}
