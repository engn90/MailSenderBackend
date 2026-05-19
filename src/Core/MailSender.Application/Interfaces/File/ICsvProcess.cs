namespace MailSender.Application.Interfaces.File
{
    public interface ICsvProcess
    {
        List<string> GetColumnHeaders(string filePath, out string errMsg);
        List<Dictionary<string, string>> GetRecords(string filePath, out string errMsg, int count = 0);
    }
}
