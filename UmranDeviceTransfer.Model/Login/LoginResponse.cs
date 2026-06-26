using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UmranDeviceTransfer.Model.Login
{
    public class LoginResponse
    {
        public List<string> UserBranchCodes { get; set; }
        public string UserBranchCode { get; set; }
        public bool Success { get; set; }   
        public string Token { get; set; }   
        public string Message { get; set; }   
        public int Program { get; set; }
        public string AktestUrl { get; set; }
    }
}
