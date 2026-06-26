using System;

namespace UmranDeviceTransfer.Core.Helpers
{
    public class RasgeleSifreUret
    {
        public static string RasgeleSifre(int length = 8)
        {
            string validChars = "ABCDEFGHJKLMNPQRSTUVWXYZabcdefghijkmnpqrstuvwxyz123456789";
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
