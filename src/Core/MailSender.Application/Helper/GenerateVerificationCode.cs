namespace MailSender.Application.Helper
{
    public static class GenerateVerificationCode
    {
        public static string Compute(int size)
        {
            Random random = new Random();
            string verificationCode = "";

            for (int i = 0; i < size; i++)
            {
                int randomNumber = random.Next(36);
                if (randomNumber < 10)
                {
                    verificationCode += randomNumber.ToString();
                }
                else
                {
                    char randomChar = (char)('A' + randomNumber - 10);
                    verificationCode += randomChar.ToString();
                }
            }

            return verificationCode;
        }
    }
}
