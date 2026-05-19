using AutoMapper;
using MailSender.Application.Handlers.Queries.MessageSend.Dto;
using MailSender.Application.Handlers.Queries.MessageSend.ViewModel;
using MailSender.Application.Models.NoSql.Collections;

namespace MailSender.Application.Handlers.Queries.MessageSend
{
    public class MessageSendMapperProfile : Profile
    {
        public MessageSendMapperProfile()
        {
            CreateMap<Domain.Entities.MailSender.MessageSend, MessageSendDto>()
               .ForMember(dest => dest.MessageGroupName, opt => opt.MapFrom(src => src.MessageGroup.Name))
               .ForMember(dest => dest.MessageSendStausSysatemName, opt => opt.MapFrom(src => src.MessageSendStatus.SystemName));

            CreateMap<MessageSendDetailCollection, GetMessageSendDetailVM>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.MessageSendDetailId));
        }
    }
}
