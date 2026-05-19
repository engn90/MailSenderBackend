using MailSender.Persistence.EntityFrameworkCore.Contexts;
using Microsoft.EntityFrameworkCore;

namespace MailSender.Persistence.EntityFrameworkCore.Seed
{
    public class MailSenderContextSeed
    {
        public static void Seed(EFMailSenderDbContext context)
        {
            if (context.Database.IsSqlServer())
            {
                context.Database.Migrate();

                foreach (var item in MailSenderInitialData.TemplateTypes())
                {
                    if (!context.TemplateTypes.Any(x => x.SystemName == item.SystemName))
                        context.TemplateTypes.Add(item);
                }

                foreach (var item in MailSenderInitialData.MessageSendStatusList())
                {
                    if (!context.MessageSendStatus.Any(x => x.SystemName == item.SystemName))
                        context.MessageSendStatus.Add(item);
                }

                foreach (var item in MailSenderInitialData.MessageSendDetailStatus())
                {
                    if (!context.MessageSendDetailStatus.Any(x => x.SystemName == item.SystemName))
                        context.MessageSendDetailStatus.Add(item);
                }

                foreach (var item in MailSenderInitialData.Attributes())
                {
                    if (!context.Attributes.Any(x => x.Name == item.Name))
                        context.Attributes.Add(item);
                }
                context.SaveChanges();
            }
        }
    }
}
