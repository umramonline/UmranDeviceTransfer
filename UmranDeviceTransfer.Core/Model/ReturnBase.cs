using System.Diagnostics;

namespace UmranDeviceTransfer.Core.Model
{
    public class ReturnBase : ReturnBase<ReturnBase>
    {
        [DebuggerStepThrough]
        public ReturnBase()
        {
        }
    }

    public class ReturnBase<T> : BaseRequestModel
    {
        public string Query { get; set; }
        public string GUID { get; set; }

        [DebuggerStepThrough]
        public ReturnBase()
        {
        }
    }

    public class ReturnSearchBase : ReturnSearchBase<ReturnBase>
    {
        [DebuggerStepThrough]
        public ReturnSearchBase()
        {
        }
    }

    public class ReturnSearchBase<T> : BaseSearchModel
    {
        public string GUID { get; set; }

        [DebuggerStepThrough]
        public ReturnSearchBase()
        {
        }
    }

}
