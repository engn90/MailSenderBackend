using MailSender.Domain.Entities.Identity;
using Microsoft.Extensions.Configuration;

namespace MailSender.Persistence.EntityFrameworkCore.Seed
{
    public static class IdentityInitialData
    {
        public static IEnumerable<Role> Roles(IConfiguration configuration) =>
            new Role[]
            {
                new Role
                {
                    ParentId = 0,
                    TenantApplicationId = configuration.GetValue<int>("Project:TenantId"),
                    Name = "Admin"
                }
            };
        public static IEnumerable<UserStatusType> UserStatusTypes() =>
            new UserStatusType[]
            {
                new UserStatusType
                {
                    Name = "Active"
                },
                new UserStatusType
                {
                    Name = "Registered"
                },
                new UserStatusType
                {
                    Name = "Passive"
                },
                new UserStatusType
                {
                    Name = "Locked"
                },
            };
        public static IEnumerable<Claim> Claims() =>
            new Claim[]
            {
                new Claim()
                {
                    Name = "/Attribute/getAttributesListAsync",
                    ApplicationId = 1
                },
                new Claim()
                {
                    Name = "/Attribute/addAttributeAsync",
                    ApplicationId = 1
                },
                new Claim()
                {
                    Name = "/Attribute/updatettributeAsync",
                    ApplicationId = 1
                },
                new Claim()
                {
                    Name = "/Attribute/deleteAttributeAsync",
                    ApplicationId = 1
                },
                new Claim()
                {
                    Name = "/Template/getTemplatesListAsync",
                    ApplicationId = 1
                },
                new Claim()
                {
                    Name = "/Template/getTemplateByIdAsync",
                    ApplicationId = 1
                },
                new Claim()
                {
                    Name = "/Template/saveTemplateAsync",
                    ApplicationId = 1
                },
                new Claim()
                {
                    Name = "/Template/deleteTemplateAsync",
                    ApplicationId = 1
                },
                new Claim()
                {
                    Name = "/MessageGroup/getMessageGroupListAsync",
                    ApplicationId = 1
                },
                new Claim()
                {
                    Name = "/MessageGroup/saveMessageGroupAsync",
                    ApplicationId = 1
                },
                new Claim()
                {
                    Name = "/MessageGroup/deleteMessageGroupAsync",
                    ApplicationId = 1
                },
                new Claim()
                {
                    Name = "/MessageSend/uploadCsvAsync",
                    ApplicationId = 1
                },
                new Claim()
                {
                    Name = "/MessageSend/addMessageSendAsync",
                    ApplicationId = 1
                },
                new Claim()
                {
                    Name = "/MessageSend/addMappedColumnsAsync",
                    ApplicationId = 1
                },
                new Claim()
                {
                    Name = "/MessageSend/messageSendSetScheduleAsync",
                    ApplicationId = 1
                },
                new Claim()
                {
                    Name = "/MessageSend/updateMessageSendStatusAsync",
                    ApplicationId = 1
                },
                new Claim()
                {
                    Name = "/MessageSend/updateMessageSendDetailStatusAsync",
                    ApplicationId = 1
                },
                new Claim()
                {
                    Name = "/MessageSend/getMessageSendListAsync",
                    ApplicationId = 1
                },
                new Claim()
                {
                    Name = "/MessageSend/getMessageSendDetailListAsync",
                    ApplicationId = 1
                }

            };
    }
}
