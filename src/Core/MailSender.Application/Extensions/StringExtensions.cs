using MailSender.Application.Helper;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace MailSender.Application.Extensions
{
    public static class StringExtensions
    {
        public static bool IsValidGsmForTr(this string gsmNo)
        {
            if(string.IsNullOrWhiteSpace(gsmNo))
                return false;

            Regex validatePhoneNumberRegex = new Regex("^5[0-9][0-9][1-9]([0-9]){2}([0-9]){4}$");
            return validatePhoneNumberRegex.IsMatch(gsmNo);
        }

        public static string GetSmiliarString(this string word, IList<string> compareList)
        {
            Dictionary<string, int> resultset = new Dictionary<string, int>();
            foreach (string compareString in compareList)
            {
                if (resultset.ContainsKey(compareString))
                    continue;

                resultset.Add(compareString, LevenshteinDistance.Compute(word, compareString));
            }
            //get the minimum number of modifications needed to arrive at the basestring
            int minimumModifications = resultset.Min(c => c.Value);
            //gives you a list with all strings that need a minimum of modifications to become the
            //same as the baseString
            var closestWord = resultset.First(c => c.Value == minimumModifications);
            return closestWord.Key;
        }

        public static string Encrypt(this string code, string key)
        {
            byte[] iv = new byte[16];
            byte[] array;

            using (Aes aes = Aes.Create())
            {
                aes.Key = Encoding.UTF8.GetBytes(key);
                aes.IV = iv;

                ICryptoTransform encryptor = aes.CreateEncryptor(aes.Key, aes.IV);

                using (MemoryStream memoryStream = new MemoryStream())
                {
                    using (CryptoStream cryptoStream = new CryptoStream((Stream)memoryStream, encryptor, CryptoStreamMode.Write))
                    {
                        using (StreamWriter streamWriter = new StreamWriter((Stream)cryptoStream))
                        {
                            streamWriter.Write(code);
                        }
                        array = memoryStream.ToArray();
                    }
                }
            }
            return Convert.ToBase64String(array);
        }

        public static string Decrypt(this string code, string key)
        {
            byte[] iv = new byte[16];
            byte[] buffer = Convert.FromBase64String(code);

            using (Aes aes = Aes.Create())
            {
                aes.Key = Encoding.UTF8.GetBytes(key);
                aes.IV = iv;
                ICryptoTransform decryptor = aes.CreateDecryptor(aes.Key, aes.IV);

                using (MemoryStream memoryStream = new MemoryStream(buffer))
                {
                    using (CryptoStream cryptoStream = new CryptoStream((Stream)memoryStream, decryptor, CryptoStreamMode.Read))
                    {
                        using (StreamReader streamReader = new StreamReader((Stream)cryptoStream))
                        {
                            return streamReader.ReadToEnd();
                        }
                    }
                }
            }
        }
    }

}
