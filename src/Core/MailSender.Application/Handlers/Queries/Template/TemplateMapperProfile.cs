using AutoMapper;
using MailSender.Application.Handlers.Queries.Template.Dto;

namespace MailSender.Application.Handlers.Queries.Template
{
    public class TemplateMapperProfile : Profile
    {
        public TemplateMapperProfile()
        {
            CreateMap<Domain.Entities.MailSender.Template, TemplateDto>()
                .ForMember(dest => dest.TemplateTypeName, opt => opt.MapFrom(src => src.TemplateType.Name))
                .ForMember(dest => dest.TemplateTypeSystemName, opt => opt.MapFrom(src => src.TemplateType.SystemName));
        }
    }
}
