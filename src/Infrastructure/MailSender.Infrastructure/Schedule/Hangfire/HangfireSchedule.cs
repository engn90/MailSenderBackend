using Hangfire;
using MailSender.Application.Interfaces.Schedule;
using System.Linq.Expressions;

namespace MailSender.Infrastructure.Schedule.Hangfire
{
    public class HangfireSchedule : ISchedule
    {
        public void SetDelayedJob(Action action, TimeSpan delay)
        {
            BackgroundJob.Schedule(() => action(), delay);
        }

        public void SetDelayedJob(Expression<Func<Task>> action, TimeSpan delay)
        {
            BackgroundJob.Schedule(action, delay);
        }
        public void SetRecurring(Action action, string cronExpression)
        {
            RecurringJob.AddOrUpdate(() => action(), cronExpression);
        }
        public void SetRecurring(Expression<Func<Task>> action, string cronExpression)
        {
            RecurringJob.AddOrUpdate(action, cronExpression);
        }
        public void SetRecurring(Action action, Func<string> cronExpression)
        {
            RecurringJob.AddOrUpdate(() => action(), cronExpression);
        }
        public void SetRecurring(Expression<Func<Task>> action, Func<string> cronExpression)
        {
            RecurringJob.AddOrUpdate(action, cronExpression);
        }
    }
}
