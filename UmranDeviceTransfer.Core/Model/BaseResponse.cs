using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

namespace UmranDeviceTransfer.Core.Model
{
    public abstract class BaseResponse
    {
        public string successMessage = "İşlem Başarılı";
        private bool _success = false;
        public bool Success
        {
            get
            {
                if (ErrorMessages.Count > 0) return false;
                if (Messages.Count > 0) return true;

                return _success;

            }
            set
            {
                _success = value;


            }



        }
        public List<BusinessRule> ErrorMessages { get; set; }
        public List<BusinessRule> Messages { get; set; }

        public bool HasError
        {
            get { return this.ErrorMessages != null && this.ErrorMessages.Count > 0; }
        }

        public string ErrorMessage
        {
            get { return string.Join("<br>", this.ErrorMessages.Select(x => x.Rule)); }
        }

        public string Message
        {
            get { return string.Join("<br>", this.Messages.Select(x => x.Rule)); }
        }

        [DebuggerHidden]
        [DebuggerStepThrough]
        protected BaseResponse()
        {
            this.ErrorMessages = new List<BusinessRule>();
            this.Messages = new List<BusinessRule>();
        }

        public void AddError(string error)
        {
            AddError(new BusinessRule("", error));
        }

        public void AddError(BusinessRule error)
        {
            this.ErrorMessages.Add(error);
            this.Success = false;
        }

        public void AddError(Exception error)
        {
            this.AddError(new BusinessRule("Hata", error.Message));
        }

        public void AddMessage(string message)
        {
            this.Messages.Add(new BusinessRule("Hata", message));
        }
    }
}
