using static MailSender.Application.Models.Common.Constants;

namespace MailSender.Application.Models.NoSql
{
    public class OrderItem
    {
        public string ColumnName { get; set; }
        public OrderType OrderType { get; set; }

        public OrderItem()
        {

        }
        public OrderItem(string columnName, OrderType orderType)
        {
            OrderType = orderType;
            ColumnName = columnName;
        }
    }
}
