using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;

namespace Books.Application.Mapping
{
    public class AuthorProfile : Profile
    {
        public AuthorProfile()
        {
            CreateMap<Domain.Entities.AuthorEntity, DTOs.AuthorDTOs.AuthorReadDto>();
            CreateMap<DTOs.AuthorDTOs.AuthorCreateDto, Domain.Entities.AuthorEntity>();
        }
    }
}
