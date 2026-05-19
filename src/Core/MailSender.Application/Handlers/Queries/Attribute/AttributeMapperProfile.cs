using AutoMapper;
using MailSender.Application.Handlers.Queries.Attribute.Dto;

namespace MailSender.Application.Handlers.Queries.Attribute
{
    public class AttributeMapperProfile : Profile
    {


        public AttributeMapperProfile()
        {
            CreateMap<Domain.Entities.MailSender.Attribute, AttributeDto>();
        }
    }
}
