using System;

namespace UmranDeviceTransfer.Core.Helpers
{
    public class RasgeleSayiUret
    {
        public static string RasgeleSayi(int length = 6)
        {
            string validChars = "0123456789";
            Random random = new Random();
            char[] chars = new char[length];
            for (int i = 0; i < length; i++)
            {
                chars[i] = validChars[random.Next(0, validChars.Length)];
            }
            return new string(chars);
        }
    }
}
