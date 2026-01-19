    using AutoMapper;
    using EfcoreDto.Dtos;
    using EfcoreDto.MOdels;
    namespace EfcoreDto.Mapping
    {
        public class MappingProfile :Profile
        {
            public MappingProfile() {
            CreateMap<Products, ProductDto>().ReverseMap();
        }
        }
    }
    