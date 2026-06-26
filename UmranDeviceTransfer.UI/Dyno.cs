using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using UmranDeviceTransfer.Core.SessionStorage;
using UmranDeviceTransfer.Model.Login;
using UmranDeviceTransfer.Repository.Ekspertiz;
using UmranDeviceTransfer.Repository.Mssql;
using UmranDeviceTransfer.Repository.Mysql;

namespace UmranDeviceTransfer.UI
{
    public partial class Dyno : Form
    {
        private LoginResponse _loginResponse;

        public Dyno(LoginResponse loginResponse)
        {
            InitializeComponent();
            _loginResponse = loginResponse;

        }

        private void btnAra_Click(object sender, EventArgs e)
        {
            var config = ProgramsAppConfig.AppConfig();
            try
            {
                if (config.AppSettings.Settings["Program"]?.Value == "1") // mssql
                {

                }
                if (config.AppSettings.Settings["Program"]?.Value == "2") // mssql
                {
                    var data = MssqlRepository.Instance.MssqlDynoOlcumleriListe(new Model.Mssql.MssqlOlcumlerListRequest()
                    {
                        Plaka = txtPlaka.Text,
                        Sasi = txtSasi.Text,
                        Tarih = dateTimeTarih.Value,
                        Tarih2 = dateTimeTarih2.Value,

                    });
                    dynoGrid.DataSource = data;
                }

            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.ToString());
            }
        }

        private void btnGonder_Click(object sender, EventArgs e)
        {
            try
            {
                var config = ProgramsAppConfig.AppConfig();

                if (dynoGrid.SelectedRows.Count > 0)
                {
                    DataGridViewRow selectedRow = dynoGrid.SelectedRows[0];

                    if (config.AppSettings.Settings["Program"]?.Value == "1") // mssql
                    {

                    }

                    if (config.AppSettings.Settings["Program"]?.Value == "2") // mysql
                    {
                        DateTime Tarih = Convert.ToDateTime(selectedRow.Cells["Tarih"].Value);
                        string Plaka = Convert.ToString(selectedRow.Cells["Plaka"].Value);
                        string Sasi = Convert.ToString(selectedRow.Cells["Sasi"].Value);
                        if (Plaka == null || Plaka == "" || Sasi == null || Sasi == "")
                        {
                            MessageBox.Show("Plaka veya Sasi veya Tarih boş olamaz.");
                            return;
                        }
                        else
                        {
                            var data = MssqlRepository.Instance.MssqDynolOlcumleriGetir(new Model.Mssql.MssqlOlcumlerListRequest()
                            {
                                Tarih = Tarih,
                                Tarih2 = Tarih,
                                Plaka = Plaka,
                                Sasi = Sasi
                            });
                            if (data != null)
                            {
                                data.BranchCode = _loginResponse.UserBranchCode;
                                data.Token = _loginResponse.Token;
                                var updateekspertiz = EkspertizRepository.Instance.EkspertizDynoUpdate(data);
                                if (updateekspertiz.Success) MessageBox.Show(updateekspertiz.Message, "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                else
                                {
                                    MessageBox.Show(updateekspertiz.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                    return;
                                }
                            }
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Lütfen satır seçiniz.");
                }
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.ToString());
            }
        }
    }
}
