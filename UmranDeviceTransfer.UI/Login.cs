using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Deployment.Application;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using UmranDeviceTransfer.Core.Extensions;
using UmranDeviceTransfer.Core.Helpers;
using UmranDeviceTransfer.Core.SessionStorage;
using UmranDeviceTransfer.Model.Login;
using UmranDeviceTransfer.Repository.Login;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace UmranDeviceTransfer.UI
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void btnGirisYap_Click(object sender, EventArgs e)
        {
            var config = ProgramsAppConfig.AppConfig();

            if (txtCepNo.Text.Replace("0","").Replace("_","").Replace("(","").Replace(")","").Replace(" ","").IsNullOrEmpty())
            {
                errorLogin.SetError(txtCepNo, "Zorunlu alanları doldurunuz.");
                return;
            }
           
            if (txtSifre.Text.IsNullOrEmpty())
            {
                errorLogin.SetError(txtSifre, "Zorunlu alanları doldurunuz.");
                return;
            }
            var data = LoginRepository.Instance.Login(new LoginRequest()
            {
                CepNo = txtCepNo.Text,
                Sifre = txtSifre.Text,
            });
            if (!data.Success)
            {
                MessageBox.Show(data.Message,"Hata",MessageBoxButtons.OK,MessageBoxIcon.Warning);
                return;
            }
            else
            {
                string kodValue = config.AppSettings.Settings["Kod"]?.Value;

                if (!data.UserBranchCodes.Contains(kodValue))
                {
                    MessageBox.Show("Bayi kodu hatalı.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                data.UserBranchCode = kodValue;
                data.Program =Convert.ToInt32(config.AppSettings.Settings["Program"]?.Value);
                data.AktestUrl = config.AppSettings.Settings["AktestUrl"]?.Value;
                if (data.Program==3)
                {
                    Aktest aktestForm = new Aktest(data);
                    this.Hide();
                    aktestForm.ShowDialog();
                    this.Close();
                }
                else
                {
                    Main mainForm = new Main(data);
                    this.Hide();
                    mainForm.ShowDialog();
                    this.Close();
                }

              
            }
        }
        private void txtCepNo_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }
        private void btnSifreGoster_Click(object sender, EventArgs e)
        {
            if (txtSifre.PasswordChar=='*') txtSifre.PasswordChar = '\0';
            else
            {
                txtSifre.PasswordChar = '*';
            }
        }
        private void Login_Load(object sender, EventArgs e)
        {
            var config = ProgramsAppConfig.AppConfigControl();
            if (!config)
            {
                SettingsForm settingsForm = new SettingsForm();
                this.Hide();
                settingsForm.ShowDialog();
                this.Close();
            }    
            if (ApplicationDeployment.IsNetworkDeployed)
            {
                Version version = ApplicationDeployment.CurrentDeployment.CurrentVersion;
                this.Text = $"Umram Cihaz Transfer - Version: {version.Major}.{version.Minor}.{version.Build}.{version.Revision}";
            }
        }
    }
}
