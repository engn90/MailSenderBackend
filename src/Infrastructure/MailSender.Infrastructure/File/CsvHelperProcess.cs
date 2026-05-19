using System.Text;
using CsvHelper;
using System.Globalization;
using MailSender.Application.Interfaces.File;
using CsvHelper.Configuration;

namespace MailSender.Infrastructure.File
{
    public class CsvHelperProcess : ICsvProcess
    {
        public List<string> GetColumnHeaders(string filePath, out string errMsg)
        {
            try
            {
                if (!ValidateFile(filePath, out errMsg))
                    return null;

                string[] headerRow;
                using (var reader = new StreamReader(filePath))
                using (var csv = new CsvReader(reader, CultureInfo.InvariantCulture))
                {
                    csv.Read();
                    csv.ReadHeader();
                    headerRow = csv.HeaderRecord;
                }

                if (headerRow?.Length > 0)
                {
                    var headerStr = headerRow[0];
                    return headerStr.Split(';').ToList<string>();
                }
                return null;
            }
            catch (Exception ex)
            {
                errMsg = $"Uexpected error has occurred.Exception Message : {ex.Message}";
                return null;
            }
        }
        public List<Dictionary<string, string>> GetRecords(string filePath, out string errMsg, int count = 0)
        {
            try
            {
                if (!ValidateFile(filePath, out errMsg))
                    return null;

                var baddata = new List<string>();
                var config = new CsvConfiguration(CultureInfo.InvariantCulture)
                {
                    BadDataFound = arg => baddata.Add(arg.Context.Parser.RawRecord)
                };

                List<Dictionary<string, string>> rowList = new List<Dictionary<string, string>>();
                using (var reader = new StreamReader(filePath, Encoding.GetEncoding("windows-1254")))
                using (var csv = new CsvReader(reader,config))
                {
                    csv.Read();
                    csv.ReadHeader();
                    var headerRow = csv.HeaderRecord;

                    List<string> headerList = new List<string>();
                    if (headerRow?.Length > 0)
                    {
                        var headerStr = headerRow[0];
                        headerList = headerStr.Split(';').ToList<string>();
                    }

                    int index = 0;
                   
                    while (csv.Read() && ((count == 0) || (count > 0 && index < count)))
                    {
                        var record = csv.Parser.RawRecord;
                        if (!string.IsNullOrEmpty(record))
                        {
                            var rowDic = CreateRowDictionary(record, headerList);
                            if (rowDic != null)
                                rowList.Add(rowDic);
                        }
                        index++;
                    }
                }


                return rowList;
            }
            catch (Exception ex)
            {

                errMsg = $"Uexpected error has occurred.Exception Message : {ex.Message}";
                return null;
            }
        }
        private bool ValidateFile(string filePath, out string errMsg)
        {
            if (string.IsNullOrEmpty(filePath))
            {
                errMsg = "File path cannot be empty";
                return false;
            }

            errMsg = string.Empty;
            if (!System.IO.File.Exists(filePath))
            {
                errMsg = $"Could not be found file.(File Path : {filePath})";
                return false;
            }

            if (!Path.GetExtension(filePath).Equals(".csv", StringComparison.InvariantCultureIgnoreCase))
            {
                errMsg = $"Filte extension is not available.";
                return false;
            }

            return true;
        }

        private Dictionary<string, string> CreateRowDictionary(string record, List<string> headerList)
        {
            var recordList = record.Split(';').ToList<string>();
            if (recordList != null && recordList.Count > 0)
            {
                var rowDic = new Dictionary<string, string>();
                for (int i = 0; i < recordList.Count; i++)
                {
                    rowDic.Add(headerList[i], recordList[i]);
                }
                return rowDic;
            }
            return null;
        }
    }
}
