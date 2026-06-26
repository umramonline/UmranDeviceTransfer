namespace UmranDeviceTransfer.Core.Model
{
    public class GeneralResponse<T> : BaseResponse
    {
        public T Object { get; set; }
    }

    public class GeneralResponse : BaseResponse
    {

    }
}
