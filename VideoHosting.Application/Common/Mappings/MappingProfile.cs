using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using AutoMapper;
using VideoHosting.Application.Videos.Dtos;
using VideoHosting.Domain.Entities;

namespace VideoHosting.Application.Common.Mappings
{


    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Video, VideoDto>();
            // для команд/запросов можно добавить обратные маппинги, если необходимо
        }
    }
}
