using System;

namespace UmranDeviceTransfer.Core.Extensions
{
    public class CommonUtils
    {
        public static string GetContentType(string extension)
        {
            switch (extension.ToLowerInvariant())
            {
                case ".jpg": return "image/jpeg";
                case ".png": return "image/png";
                case ".gif": return "image/gif";
                case ".bmp": return "image/bmp";
                case ".tif": return "image/tiff";
                case ".pdf": return "application/pdf";
                case ".wmf": return "image/wmf";
                case ".ico": return "image/vnd.microsoft.icon";
                case ".zip": return "application/x-zip-compressed";
                case ".rar": return "application/x-rar-compressed";
                default:
                    return "application/octet-stream";

            }
        }

        public static DateTime AySonIlkSonGunu(string Ay, bool IlkGunMu, int Yil)
        {
            if (Ay.Length == 1)
                Ay = "0" + Ay;

            if (IlkGunMu)
                return Convert.ToDateTime("01/" + Ay + "/" + Yil.ToString());
            else
                return Convert.ToDateTime("01/" + Ay + "/" + Yil.ToString()).AddMonths(1).AddDays(-1);


        }
        public static string ReplaceForLikeWithSetParameter(string val, bool icindeAra)
        {
            if (!String.IsNullOrWhiteSpace(val))
            {
                val = val.Replace('i', '_').Replace('İ', '_').Replace('ı', '_').Replace('I', '_').Replace('Ğ', '_').Replace('ğ', '_');
            }
            return string.Format(icindeAra ? "%{0}%" : "{0}%", val);
        }
    }
}