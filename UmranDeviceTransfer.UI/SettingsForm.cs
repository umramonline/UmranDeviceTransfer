using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using UmranDeviceTransfer.Core.Extensions;
using UmranDeviceTransfer.Core.SessionStorage;
using UmranDeviceTransfer.UI.Base;

namespace UmranDeviceTransfer.UI
{
    public partial class SettingsForm : Form
    {
        private ValidatorHelper validator;
        private ErrorProvider errorProvider;
        public SettingsForm()
        {
            errorProvider = new ErrorProvider();
            validator = new ValidatorHelper(errorProvider);
            InitializeComponent();
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            string aktestUrl = string.Empty;
            int program = 0;
            int belgekodu =0;
            if (comboBoxProgram.SelectedIndex == -1)
            {
                if (!validator.ValidateRequiredField(comboBoxProgram, "Program"))
                {
                    MessageBox.Show("Zorunlu alanları doldurunuz.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }
            else
            {
                program = (comboBoxProgram.SelectedIndex) + 1;

            }
            if ((int)numericProgramBelgeKodu.Value <= 0)
            {
                if (!validator.ValidateRequiredField(numericProgramBelgeKodu, "Şube Belge Kodu"))
                {
                    MessageBox.Show("Zorunlu alanları doldurunuz.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }
            else
            {
                belgekodu = (int)numericProgramBelgeKodu.Value;

            }
            if (comboBoxProgram.SelectedIndex>=0 && comboBoxProgram.SelectedIndex <= 1)
            {
                if (!validator.ValidateRequiredField(txtDataSource, "Data Soruce")
                    || !validator.ValidateRequiredField(txtVeritabani, "Veri Tabanı")
                    || !validator.ValidateRequiredField(txtDbKullaniciAdi, "Veri Tabanı Kullanıcı Adı")
                    || !validator.ValidateRequiredField(txtDbSifre, "Veri Tabanı Şifre"))
                {
                    MessageBox.Show("Zorunlu alanları doldurunuz.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                else
                {
                    ProgramsAppConfig.AddNhConfig(program,
                        txtDataSource.Text.Trim(),
                        txtVeritabani.Text.Trim(),
                        txtDbKullaniciAdi.Text.Trim(), 
                        txtDbSifre.Text.Trim());
                }
            }

          
           if (comboBoxProgram.SelectedIndex ==2 && txtAktestUrl.Text.IsNullOrEmpty())
            {
                if (!validator.ValidateRequiredField(txtAktestUrl, "Aktest Url"))
                {
                    MessageBox.Show("Zorunlu alanları doldurunuz.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }
            else
            {
                aktestUrl = txtAktestUrl.Text.Trim();
            }

                ProgramsAppConfig.AddAppConfig(program, belgekodu,aktestUrl);
                Application.Restart();  

            
        }

        private void comboBoxProgram_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBoxProgram.SelectedIndex == 2)
            {
                txtDataSource.Visible=false;
                lblDataSource.Visible = false;
                txtDataSource.Text = string.Empty;

                txtVeritabani.Visible = false;
                lblVeritabani.Visible = false;
                txtVeritabani.Text = string.Empty;

                txtDbKullaniciAdi.Visible = false;
                lblDBuser.Visible = false;
                txtDbKullaniciAdi.Text = string.Empty;

                txtDbSifre.Visible = false;
                lblDBPassword.Visible = false;
                txtDbSifre.Text = string.Empty;
            }
            else
            {
                txtDataSource.Visible = true;
                lblDataSource.Visible = true;

                txtVeritabani.Visible = true;
                lblVeritabani.Visible = true;

                txtDbKullaniciAdi.Visible = true;
                lblDBuser.Visible = true;

                txtDbSifre.Visible = true;
                lblDBPassword.Visible = true;

            }
            if (comboBoxProgram.SelectedIndex >= 0 && comboBoxProgram.SelectedIndex <= 1)
            {
                txtAktestUrl.Visible = false;
                lblAktestUrl.Visible = false;
                txtAktestUrl.Text = string.Empty;


            }
            else
            {
                txtAktestUrl.Visible = true;
                lblAktestUrl.Visible = true;

            }
        }
    }
}
