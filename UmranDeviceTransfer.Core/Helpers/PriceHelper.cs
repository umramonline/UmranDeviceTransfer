using System;

namespace UmranDeviceTransfer.Core.Helpers
{
    public static class PriceHelper
    {
        public static string ParaBirimineDonustur(this decimal price)
        {
            return String.Format("{0} TL", price);
        }
    }
}
