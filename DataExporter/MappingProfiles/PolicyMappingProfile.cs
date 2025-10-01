using AutoMapper;
using DataExporter.Dtos;
using DataExporter.Model;

namespace DataExporter.MappingProfiles
{
    public class PolicyMappingProfile : Profile
    {
        public PolicyMappingProfile()
        {
            CreateMap<CreatePolicyDto, Policy>();
            CreateMap<Policy, ReadPolicyDto>();
            CreateMap<Policy, ExportDto>()
                .ForMember(dest => dest.Notes, opt => opt.MapFrom(src => src.Notes.Select(n => n.Text).ToList()));
        }
    }
}