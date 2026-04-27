using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using VideoHosting.Application.Common.Interfaces;
using VideoHosting.Application.Videos.Dtos;
using VideoHosting.Domain.Enums;

namespace VideoHosting.Application.Videos.Queries
{

    public class GetVideosListQuery : IRequest<List<VideoDto>>
    {
        public int? PageNumber { get; set; }
        public int? PageSize { get; set; }
    }

    public class GetVideosListQueryHandler : IRequestHandler<GetVideosListQuery, List<VideoDto>>
    {
        private readonly IApplicationDbContext _context;
        private readonly IMapper _mapper;

        public GetVideosListQueryHandler(IApplicationDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<List<VideoDto>> Handle(GetVideosListQuery request, CancellationToken cancellationToken)
        {
            var query = _context.Videos
                .Where(v => v.Status == VideoStatus.Active)
                .OrderByDescending(v => v.CreatedAt);

            if (request.PageNumber.HasValue && request.PageSize.HasValue)
            {
                query = (query.Skip((request.PageNumber.Value - 1) * request.PageSize.Value)
                             .Take(request.PageSize.Value)) as IOrderedQueryable<VideoHosting.Domain.Entities.Video>;
            }

            return await query
                .ProjectTo<VideoDto>(_mapper.ConfigurationProvider)
                .ToListAsync(cancellationToken);
        }
    }
}
