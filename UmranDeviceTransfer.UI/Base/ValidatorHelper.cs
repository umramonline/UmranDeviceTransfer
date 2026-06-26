using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UmranDeviceTransfer.UI.Base
{
    public class ValidatorHelper
    {

        private ErrorProvider errorProvider;

        public ValidatorHelper(ErrorProvider errorProvider)
        {
            this.errorProvider = errorProvider;
        }
        public void ClearError(Control control)
        {
            errorProvider.SetError(control, string.Empty);
        }
        public bool ValidateRequiredField(NumericUpDown textBox, string fieldName)
        {
            if (Convert.ToInt32(textBox.Text)<=0)
            {
                errorProvider.SetError(textBox, $"{fieldName} zorunlu bir alandır.");
                return false;
            }
            else
            {
                errorProvider.SetError(textBox, string.Empty); // Hata mesajını temizle
                return true;
            }
        }
        public bool ValidateRequiredField(TextBox textBox, string fieldName)
        {
            if (string.IsNullOrWhiteSpace(textBox.Text))
            {
                errorProvider.SetError(textBox, $"{fieldName} zorunlu bir alandır.");
                return false;
            }
            else
            {
                errorProvider.SetError(textBox, string.Empty); // Hata mesajını temizle
                return true;
            }
        }
        public bool ValidateRequiredField(ComboBox comboBox, string fieldName)
        {
            if (comboBox == null) throw new ArgumentNullException(nameof(comboBox));

            if (comboBox.SelectedIndex == -1 || string.IsNullOrWhiteSpace(comboBox.Text))
            {
                errorProvider.SetError(comboBox, $"{fieldName} zorunlu bir alandır.");
                return false;
            }

            errorProvider.SetError(comboBox, string.Empty); // Hata mesajını temizle
            return true;
        }

        public bool ValidateEmailFormat(TextBox textBox)
        {
            var emailRegex = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$");
            if (!emailRegex.IsMatch(textBox.Text))
            {
                errorProvider.SetError(textBox, "Geçersiz e-posta formatı.");
                return false;
            }
            else
            {
                errorProvider.SetError(textBox, string.Empty); // Hata mesajını temizle
                return true;
            }
        }
    }

}
