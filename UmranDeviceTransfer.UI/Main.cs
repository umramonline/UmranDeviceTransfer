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
    public partial class Main : Form
    {
        private LoginResponse _loginResponse;

        public Main(LoginResponse loginResponse)
        {
            InitializeComponent();
            _loginResponse = loginResponse;

        }
        private void btnAra_Click(object sender, EventArgs e)
        {
            try
            {
                if (_loginResponse.Program==1) // mssql
                {
                    var data = MysqlRepository.Instance.MysqlOlcumleriListe(new Model.Mysql.MysqlOlcumlerListRequest()
                    {
                        Plaka = txtPlaka.Text,
                        Sasi = txtSasi.Text,
                        Tarih = dateTimeTarih.Value,
                        Tarih2 = dateTimeTarih2.Value,

                    });
                    dataGridView1.DataSource = data;
                }
                if (_loginResponse.Program == 2) // mssql
                {
                    var data = MssqlRepository.Instance.MssqlOlcumleriListe(new Model.Mssql.MssqlOlcumlerListRequest()
                    {
                        Plaka = txtPlaka.Text,
                        Sasi = txtSasi.Text,
                        Tarih = dateTimeTarih.Value,
                        Tarih2 = dateTimeTarih2.Value,

                    });
                    dataGridView1.DataSource = data;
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
                if (dataGridView1.SelectedRows.Count > 0)
                {
                    DataGridViewRow selectedRow = dataGridView1.SelectedRows[0];

                    if (_loginResponse.Program == 1) // mssql
                    {
                        int Id = Convert.ToInt32(selectedRow.Cells["Id"].Value);
                        if (Id > 0)
                        {
                            var data = MysqlRepository.Instance.MysqlOlcumGetir(Id);
                            if (data != null)
                            {
                                data.BranchCode = _loginResponse.UserBranchCode;
                                data.Token = _loginResponse.Token;
                                var updateekspertiz = EkspertizRepository.Instance.EkspertizUpdate(data);
                                if (updateekspertiz.Success) MessageBox.Show(updateekspertiz.Message, "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                else
                                {
                                    MessageBox.Show(updateekspertiz.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                    return;
                                }
                            }
                        }
                        else
                        {
                            MessageBox.Show("Lütfen satır seçiniz.");
                            return;
                        }
                    }

                    if (_loginResponse.Program == 2) // mysql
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
                            var data = MssqlRepository.Instance.MssqlOlcumleriGetir(new Model.Mssql.MssqlOlcumlerListRequest()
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
                                var updateekspertiz = EkspertizRepository.Instance.EkspertizUpdate(data);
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

        private void btnDyno_Click(object sender, EventArgs e)
        {
            Dyno dynoForm = new Dyno(_loginResponse);
            dynoForm.ShowDialog();
        }
    }
}
