using System.Collections.Generic;

namespace UmranDeviceTransfer.Core.Model
{
    public class GeneralListResponse<T> : BaseResponse
    {
        public List<T> Items { get; set; }

        public int Count { get; set; }
    }
}
