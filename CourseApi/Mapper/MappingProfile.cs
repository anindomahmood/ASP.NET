using AutoMapper;
using CourseApi.DTO;
using CourseApi.Model;

namespace CourseApi.Mapper
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            //Response
            CreateMap<Course, CourseDTO>();
            CreateMap<Course, CourseDetailDTO>();
            CreateMap<Section, SectionDTO>();


            //Request
            CreateMap<CourseCreateDTO, Course>();
            CreateMap<CourseUpdateDTO, Course>();
            CreateMap<SectionCreateDTO, Section>();
            CreateMap<SectionUpdateDTO, Section>();
        }
    }
}
