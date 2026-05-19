namespace MailSender.Application.Models.NoSql
{
    public class ColumnItem
    {
        public string Name { get; set; }
        public object Value { get; set; }

        public ColumnItem()
        {

        }
        public ColumnItem(string name, object value)
        {
            Name = name;
            Value = value;
        }
    }
}
