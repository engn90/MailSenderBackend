using AutoMapper;
using MailSender.Application.Handlers.Queries.MessageGroup.Dto;

namespace MailSender.Application.Handlers.Queries.MessageGroup
{
    public class MessageGroupMapperProfile: Profile
    {
        public MessageGroupMapperProfile()
        {
            CreateMap<Domain.Entities.MailSender.MessageGroupTemplate, MessageGroupTemplateDto>()
                .ForMember(dest => dest.MessageGroupName, opt => opt.MapFrom(src => src.MessageGroup.Name))
                .ForMember(dest => dest.MessageGroupIsDefault, opt => opt.MapFrom(src => src.MessageGroup.IsDefault))
                .ForMember(dest => dest.TemplateName, opt => opt.MapFrom(src => src.Template.Name))
                .ForMember(dest => dest.TemplateTypeId, opt => opt.MapFrom(src => src.Template.TemplateTypeId));

        }
    }
}
