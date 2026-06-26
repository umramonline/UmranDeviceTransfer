using System.Diagnostics;
using System.Text.RegularExpressions;

namespace UmranDeviceTransfer.Core.Model
{
    public abstract class BaseSearchModel : BaseRequestModel
    {
        [DebuggerStepThrough]
        protected BaseSearchModel()
        {
            page = 1;
            limit = 20;
        }
        public int page { get; set; }
        public int limit { get; set; }
        public string callback { get; set; }
        public string sort { get; set; }
        public string Property
        {
            get
            {
                if (string.IsNullOrEmpty(sort))
                    return string.Empty;

                var match = Regex.Match(sort, "\"property\":\"(?<property>[^\"]+)\"");
                if (match.Success)
                    return match.Groups["property"].Value;

                return string.Empty;
            }
        }
        public string Direction
        {
            get
            {
                if (string.IsNullOrEmpty(sort))
                    return string.Empty;

                var match = Regex.Match(sort, "\"direction\":\"(?<direction>[^\"]+)\"");
                if (match.Success)
                    return match.Groups["direction"].Value;

                return string.Empty;
            }
        }
    }
}
