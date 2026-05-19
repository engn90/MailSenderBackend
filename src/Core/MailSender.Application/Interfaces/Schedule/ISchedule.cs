using System.Linq.Expressions;

namespace MailSender.Application.Interfaces.Schedule
{
    public interface ISchedule
    {
        public void SetDelayedJob(Action action, TimeSpan delay);
        public void SetDelayedJob(Expression<Func<Task>> action, TimeSpan delay);
        public void SetRecurring(Action action, string cronExpression);
        public void SetRecurring(Expression<Func<Task>> action, string cronExpression);
        public void SetRecurring(Action action, Func<string> cronExpression);
        public void SetRecurring(Expression<Func<Task>> action, Func<string> cronExpression);
    }
}
