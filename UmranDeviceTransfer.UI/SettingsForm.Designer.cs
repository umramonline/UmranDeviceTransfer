namespace UmranDeviceTransfer.UI
{
    partial class SettingsForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SettingsForm));
            this.lblSubeBelgeKodu = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.numericProgramBelgeKodu = new System.Windows.Forms.NumericUpDown();
            this.comboBoxProgram = new System.Windows.Forms.ComboBox();
            this.btnKaydet = new System.Windows.Forms.Button();
            this.lblVeritabani = new System.Windows.Forms.Label();
            this.txtVeritabani = new System.Windows.Forms.TextBox();
            this.txtDbKullaniciAdi = new System.Windows.Forms.TextBox();
            this.lblDBuser = new System.Windows.Forms.Label();
            this.txtDbSifre = new System.Windows.Forms.TextBox();
            this.lblDBPassword = new System.Windows.Forms.Label();
            this.txtDataSource = new System.Windows.Forms.TextBox();
            this.lblDataSource = new System.Windows.Forms.Label();
            this.lblAktestUrl = new System.Windows.Forms.Label();
            this.txtAktestUrl = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.numericProgramBelgeKodu)).BeginInit();
            this.SuspendLayout();
            // 
            // lblSubeBelgeKodu
            // 
            this.lblSubeBelgeKodu.AutoSize = true;
            this.lblSubeBelgeKodu.Location = new System.Drawing.Point(64, 48);
            this.lblSubeBelgeKodu.Name = "lblSubeBelgeKodu";
            this.lblSubeBelgeKodu.Size = new System.Drawing.Size(90, 13);
            this.lblSubeBelgeKodu.TabIndex = 0;
            this.lblSubeBelgeKodu.Text = "Şube Belge Kodu";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(64, 82);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(46, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "Program";
            // 
            // numericProgramBelgeKodu
            // 
            this.numericProgramBelgeKodu.Location = new System.Drawing.Point(176, 48);
            this.numericProgramBelgeKodu.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.numericProgramBelgeKodu.Name = "numericProgramBelgeKodu";
            this.numericProgramBelgeKodu.Size = new System.Drawing.Size(120, 20);
            this.numericProgramBelgeKodu.TabIndex = 2;
            // 
            // comboBoxProgram
            // 
            this.comboBoxProgram.FormattingEnabled = true;
            this.comboBoxProgram.Items.AddRange(new object[] {
            "Dyno",
            "Dynov2",
            "Aktest"});
            this.comboBoxProgram.Location = new System.Drawing.Point(175, 82);
            this.comboBoxProgram.Name = "comboBoxProgram";
            this.comboBoxProgram.Size = new System.Drawing.Size(121, 21);
            this.comboBoxProgram.TabIndex = 3;
            this.comboBoxProgram.SelectedIndexChanged += new System.EventHandler(this.comboBoxProgram_SelectedIndexChanged);
            // 
            // btnKaydet
            // 
            this.btnKaydet.Location = new System.Drawing.Point(581, 172);
            this.btnKaydet.Name = "btnKaydet";
            this.btnKaydet.Size = new System.Drawing.Size(75, 23);
            this.btnKaydet.TabIndex = 4;
            this.btnKaydet.Text = "Kaydet";
            this.btnKaydet.UseVisualStyleBackColor = true;
            this.btnKaydet.Click += new System.EventHandler(this.btnKaydet_Click);
            // 
            // lblVeritabani
            // 
            this.lblVeritabani.AutoSize = true;
            this.lblVeritabani.Location = new System.Drawing.Point(506, 48);
            this.lblVeritabani.Name = "lblVeritabani";
            this.lblVeritabani.Size = new System.Drawing.Size(54, 13);
            this.lblVeritabani.TabIndex = 5;
            this.lblVeritabani.Text = "Veritabanı";
            this.lblVeritabani.Visible = false;
            // 
            // txtVeritabani
            // 
            this.txtVeritabani.Location = new System.Drawing.Point(566, 45);
            this.txtVeritabani.Name = "txtVeritabani";
            this.txtVeritabani.Size = new System.Drawing.Size(100, 20);
            this.txtVeritabani.TabIndex = 6;
            this.txtVeritabani.Visible = false;
            // 
            // txtDbKullaniciAdi
            // 
            this.txtDbKullaniciAdi.Location = new System.Drawing.Point(566, 75);
            this.txtDbKullaniciAdi.Name = "txtDbKullaniciAdi";
            this.txtDbKullaniciAdi.Size = new System.Drawing.Size(100, 20);
            this.txtDbKullaniciAdi.TabIndex = 8;
            this.txtDbKullaniciAdi.Visible = false;
            // 
            // lblDBuser
            // 
            this.lblDBuser.AutoSize = true;
            this.lblDBuser.Location = new System.Drawing.Point(446, 78);
            this.lblDBuser.Name = "lblDBuser";
            this.lblDBuser.Size = new System.Drawing.Size(114, 13);
            this.lblDBuser.TabIndex = 7;
            this.lblDBuser.Text = "Veritabanı Kullanıcı Adı";
            this.lblDBuser.Visible = false;
            // 
            // txtDbSifre
            // 
            this.txtDbSifre.Location = new System.Drawing.Point(566, 110);
            this.txtDbSifre.Name = "txtDbSifre";
            this.txtDbSifre.Size = new System.Drawing.Size(100, 20);
            this.txtDbSifre.TabIndex = 10;
            this.txtDbSifre.Visible = false;
            // 
            // lblDBPassword
            // 
            this.lblDBPassword.AutoSize = true;
            this.lblDBPassword.Location = new System.Drawing.Point(482, 117);
            this.lblDBPassword.Name = "lblDBPassword";
            this.lblDBPassword.Size = new System.Drawing.Size(78, 13);
            this.lblDBPassword.TabIndex = 9;
            this.lblDBPassword.Text = "Veritabanı Şifre";
            this.lblDBPassword.Visible = false;
            // 
            // txtDataSource
            // 
            this.txtDataSource.Location = new System.Drawing.Point(566, 12);
            this.txtDataSource.Name = "txtDataSource";
            this.txtDataSource.Size = new System.Drawing.Size(100, 20);
            this.txtDataSource.TabIndex = 12;
            this.txtDataSource.Visible = false;
            // 
            // lblDataSource
            // 
            this.lblDataSource.AutoSize = true;
            this.lblDataSource.Location = new System.Drawing.Point(496, 15);
            this.lblDataSource.Name = "lblDataSource";
            this.lblDataSource.Size = new System.Drawing.Size(64, 13);
            this.lblDataSource.TabIndex = 11;
            this.lblDataSource.Text = "DataSource";
            this.lblDataSource.Visible = false;
            // 
            // lblAktestUrl
            // 
            this.lblAktestUrl.AutoSize = true;
            this.lblAktestUrl.Location = new System.Drawing.Point(64, 114);
            this.lblAktestUrl.Name = "lblAktestUrl";
            this.lblAktestUrl.Size = new System.Drawing.Size(53, 13);
            this.lblAktestUrl.TabIndex = 13;
            this.lblAktestUrl.Text = "Aktest Url";
            this.lblAktestUrl.Visible = false;
            // 
            // txtAktestUrl
            // 
            this.txtAktestUrl.Location = new System.Drawing.Point(175, 114);
            this.txtAktestUrl.Name = "txtAktestUrl";
            this.txtAktestUrl.Size = new System.Drawing.Size(214, 20);
            this.txtAktestUrl.TabIndex = 14;
            this.txtAktestUrl.Visible = false;
            // 
            // SettingsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(776, 236);
            this.Controls.Add(this.txtAktestUrl);
            this.Controls.Add(this.lblAktestUrl);
            this.Controls.Add(this.txtDataSource);
            this.Controls.Add(this.lblDataSource);
            this.Controls.Add(this.txtDbSifre);
            this.Controls.Add(this.lblDBPassword);
            this.Controls.Add(this.txtDbKullaniciAdi);
            this.Controls.Add(this.lblDBuser);
            this.Controls.Add(this.txtVeritabani);
            this.Controls.Add(this.lblVeritabani);
            this.Controls.Add(this.btnKaydet);
            this.Controls.Add(this.comboBoxProgram);
            this.Controls.Add(this.numericProgramBelgeKodu);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.lblSubeBelgeKodu);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "SettingsForm";
            this.Text = "Ayarlar";
            ((System.ComponentModel.ISupportInitialize)(this.numericProgramBelgeKodu)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblSubeBelgeKodu;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.NumericUpDown numericProgramBelgeKodu;
        private System.Windows.Forms.ComboBox comboBoxProgram;
        private System.Windows.Forms.Button btnKaydet;
        private System.Windows.Forms.Label lblVeritabani;
        private System.Windows.Forms.TextBox txtVeritabani;
        private System.Windows.Forms.TextBox txtDbKullaniciAdi;
        private System.Windows.Forms.Label lblDBuser;
        private System.Windows.Forms.TextBox txtDbSifre;
        private System.Windows.Forms.Label lblDBPassword;
        private System.Windows.Forms.TextBox txtDataSource;
        private System.Windows.Forms.Label lblDataSource;
        private System.Windows.Forms.Label lblAktestUrl;
        private System.Windows.Forms.TextBox txtAktestUrl;
    }
}