using System;
using System.Security.Cryptography;
using System.Text;

namespace UmranDeviceTransfer.Core.Helpers
{
    public class Sha512Password
    {
        public static byte[] ByteDonustur(string deger)
        {

            UnicodeEncoding ByteConverter = new UnicodeEncoding();
            return ByteConverter.GetBytes(deger);

        }

        public static string SHA512(string strGiris)
        {
            SHA512Managed sifre = new SHA512Managed();
            byte[] arySifre = ByteDonustur(strGiris);
            byte[] aryHash = sifre.ComputeHash(arySifre);
            return BitConverter.ToString(aryHash);

        }
    }

}
