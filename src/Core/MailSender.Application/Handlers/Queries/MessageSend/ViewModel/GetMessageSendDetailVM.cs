namespace MailSender.Application.Handlers.Queries.MessageSend.ViewModel
{
    public class GetMessageSendDetailVM
    {
        public int Id { get; set; }
        public int MessageSendId { get; set; }
        public int MessageSendDetailContentId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string StatusSystemName { get; set; }
        public string ErrorMsg { get; set; }
        public string PdfCode { get; set; }
    }
}
