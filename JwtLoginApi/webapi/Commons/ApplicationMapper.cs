using AutoMapper;
using webapi.Dtos;
using webapi.Models;

namespace webapi.Commons
{
    public class ApplicationMapper : Profile
    {
        public ApplicationMapper()
        {
            CreateMap<User , UserDto>().ReverseMap();
        }
    }
}
