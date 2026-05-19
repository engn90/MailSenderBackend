using Microsoft.EntityFrameworkCore;

namespace MailSender.Persistence.EntityFrameworkCore
{
    public static class Extensions
    {
        public async static Task<List<TResult>> ExecuteQuery<TResult>(this IQueryable<TResult> query)
        {
            return await query.ToListAsync();
        }
    }
}
