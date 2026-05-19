using AutoMapper.Configuration;
using Identity.WebApi.Models.ViewModels;
using MailSender.Domain.Entities.Identity;

namespace Identity.WebApi.Models
{
    public class MapperProfile : MapperConfigurationExpression
    {
        public MapperProfile()
        {
            CreateMap<Claim, ClaimVM>();
        }
    }
}
