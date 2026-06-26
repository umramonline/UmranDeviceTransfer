using System;

namespace UmranDeviceTransfer.Core.Helpers
{
    public static class YasHesapla
    {
        public static int YasHesaplama(DateTime dogumtarih)
        {

            DateTime buGun = DateTime.Today;
            int yas = buGun.Year - dogumtarih.Year;

            if (dogumtarih > buGun.AddYears(-yas))
                yas--;
            return yas;
        }
    }
}
