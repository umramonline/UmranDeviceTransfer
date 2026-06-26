using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using UmranDeviceTransfer.Core.Extensions;
using UmranDeviceTransfer.Model.Aktest;
using UmranDeviceTransfer.Model.Ekspertiz;
using UmranDeviceTransfer.Model.Login;
using UmranDeviceTransfer.Repository.Aktest;
using UmranDeviceTransfer.Repository.Ekspertiz;

namespace UmranDeviceTransfer.UI
{
    public partial class Aktest : Form
    {
        private LoginResponse _loginResponse;

        public Aktest(LoginResponse loginResponse)
        {
            InitializeComponent();
            _loginResponse = loginResponse;

        }

        private void btnSorgula_Click(object sender, EventArgs e)
        {
            if (File.Exists(_loginResponse.AktestUrl))
            {
                FileInfo fileInfo = new FileInfo(_loginResponse.AktestUrl);

                txtTarih.Text = fileInfo.LastWriteTime.ToString("dd.MM.yyyy");

                string json = File.ReadAllText(_loginResponse.AktestUrl);
                Rootobject aktest = JsonConvert.DeserializeObject<Rootobject>(json.Replace("SA�", "SAG"));
                if (aktest.success)
                {
                    if (aktest.vehicle != null)
                    {
                        txtPlaka.Text = aktest.vehicle.plate;
                        txtSase.Text = aktest.vehicle.VIN;
                    }

                    //FREN TEST
                    if (aktest.result != null && aktest.result.brakeTest != null)
                    {
                        if (aktest.result.brakeTest.front.success)// ÖN AKS
                        {
                            //ÖN AKS SOL
                            txtFTOASolServisFreni.Text = aktest.result.brakeTest.front.left.force.ToString();
                            txtFTOASagServisFreni.Text = aktest.result.brakeTest.front.right.force.ToString();
                            txtFTOAFark.Text = aktest.result.brakeTest.front.imbalance.ToString();

                            txtFTOASolServisVerim.Text = aktest.result.brakeTest.front.left.efficiency.ToString();
                            txtFTOASagServisVerim.Text = aktest.result.brakeTest.front.right.efficiency.ToString();
                        }

                        if (aktest.result.brakeTest.rear.success)// ARKA AKS
                        {
                            //ARKA AKS SERVİS
                            txtFTAASolServisFreni.Text = aktest.result.brakeTest.rear.left.force.ToString();
                            txtFTAASagServisFreni.Text = aktest.result.brakeTest.rear.right.force.ToString();
                            txtFTAAServisFark.Text = aktest.result.brakeTest.rear.imbalance.ToString();
                            txtFTAASolServisVerim.Text = aktest.result.brakeTest.rear.left.efficiency.ToString();
                            txtFTAASagServisVerim.Text = aktest.result.brakeTest.rear.right.efficiency.ToString();

                            //ARKA AKS PARK
                            txtFTAASolParkFreni.Text = aktest.result.brakeTest.park.left.force.ToString();
                            txtFTAASagParkFreni.Text = aktest.result.brakeTest.park.right.force.ToString();
                            txtFTAAParkFark.Text = aktest.result.brakeTest.park.imbalance.ToString();
                            txtFTAASolParkVerim.Text = aktest.result.brakeTest.park.left.efficiency.ToString();
                            txtFTAASagParkVerim.Text = aktest.result.brakeTest.park.right.efficiency.ToString();
                        }
                    }

                    //SÜSPANSİYON TEST
                    if (aktest.result != null && aktest.result.suspensionTest != null) 
                    {

                        if (aktest.result.suspensionTest.front.left.success)// ÖN AKS SOL
                        {
                            txtSOASolAksAgirlik.Text = aktest.result.suspensionTest.front.left.axisWeight.ToString();
                            txtSOASolMinAgirlik.Text = aktest.result.suspensionTest.front.left.graphics.series.Min().ToString();
                            txtSOASolVerim.Text = aktest.result.suspensionTest.front.left.grip.ToString();
                        }
                        if (aktest.result.suspensionTest.front.right.success)// ÖN AKS SAĞ
                        {
                            txtSOASagAksAgirlik.Text = aktest.result.suspensionTest.front.right.axisWeight.ToString();
                            txtSOASagMinAgirlik.Text = aktest.result.suspensionTest.front.right.graphics.series.Min().ToString();
                            txtSOASagVerim.Text = aktest.result.suspensionTest.front.right.grip.ToString();
                        }

                        if (aktest.result.suspensionTest.rear.left.success)// ARKA AKS SOL
                        {
                            txtSAASolAksAgirlik.Text = aktest.result.suspensionTest.rear.left.axisWeight.ToString();
                            txtSAASolMinAgirlik.Text = aktest.result.suspensionTest.rear.left.graphics.series.Min().ToString();
                            txtSAASolVerim.Text = aktest.result.suspensionTest.rear.left.grip.ToString();
                        }
                        if (aktest.result.suspensionTest.rear.right.success)// ARKA AKS SAĞ
                        {
                            txtSAASagAksAgirlik.Text = aktest.result.suspensionTest.rear.right.axisWeight.ToString();
                            txtSAASagMinAgirlik.Text = aktest.result.suspensionTest.rear.right.graphics.series.Min().ToString();
                            txtSAASagVerim.Text = aktest.result.suspensionTest.rear.right.grip.ToString();
                        }
                    }
                    //YANAL KAYMA TEST
                    if (aktest.result != null && aktest.result.sideSlipTest != null)
                    {

                        if (aktest.result.sideSlipTest.front.success)// ÖN AKS
                        {
                            txtYKOAYanalKayma.Text = aktest.result.sideSlipTest.front.slip.ToString();
                            txtYKOAKaymaYonu.Text = aktest.result.sideSlipTest.front.slipDirection.ToString();
                            txtYKOAOlcumAracHizi.Text = aktest.result.sideSlipTest.front.testSpeed.ToString();
                        }

                        if (aktest.result.sideSlipTest.rear.success)// ARKA AKS
                        {
                            txtYKAAYanalKayma.Text = aktest.result.sideSlipTest.rear.slip.ToString();
                            txtYKAAKaymaYonu.Text = aktest.result.sideSlipTest.rear.slipDirection.ToString();
                            txtYKAAOlcumAracHizi.Text = aktest.result.sideSlipTest.rear.testSpeed.ToString();
                        }
                    }

                }
            }
            else
            {
                MessageBox.Show("Dosya bulunamadı.");
            }
        }

        private void btnGonder_Click(object sender, EventArgs e)
        {

            if (txtPlaka.Text.IsNullOrEmpty()|| txtSase.Text.IsNullOrEmpty())
            {
                MessageBox.Show("Plaka veya Şase dolu olmalıdır.");
                return;
            }
            var data =new UpdateEkspertizBrakeRequest();
            data.BranchCode = _loginResponse.UserBranchCode;
            data.Token = _loginResponse.Token;

            data.Plaka = txtPlaka.Text;
            data.SaseNo = txtSase.Text;

            data.BelgeTarihi =Convert.ToDateTime( txtTarih.Text);

            data.YanalKaymaOn = txtYKOAYanalKayma.Text;
            data.YanalKaymaArka = txtYKAAYanalKayma.Text;

            data.ElFreniDengesizlikOrani = txtFTAAParkFark.Text;
            data.ElFreniKuvvetA = txtFTAASolParkFreni.Text;
            data.ElFreniKuvvetB = txtFTAASagParkFreni.Text;

            data.SuspansiyonOn1 = txtSOASolVerim.Text;
            data.SuspansiyonOn2 = txtSOASagVerim.Text;

            data.SuspansiyonArka1 = txtSAASolVerim.Text;
            data.SuspansiyonArka2 = txtSAASagVerim.Text;


            data.MaxKuvvetOn1 = txtFTOASolServisFreni.Text;
            data.MaxKuvvetOn2 = txtFTOASagServisFreni.Text;
            data.DengesizlikOraniOn = txtFTOAFark.Text;

            data.MaxKuvvetArka1 = txtFTAASolServisFreni.Text;
            data.MaxKuvvetArka2 = txtFTAASagServisFreni.Text;
            data.DengesizlikOraniArka = txtFTAAServisFark.Text;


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
