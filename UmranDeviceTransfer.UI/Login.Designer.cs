namespace UmranDeviceTransfer.UI
{
    partial class Login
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Login));
            this.txtSifre = new System.Windows.Forms.TextBox();
            this.lblCepNo = new System.Windows.Forms.Label();
            this.lblSifre = new System.Windows.Forms.Label();
            this.errorLogin = new System.Windows.Forms.ErrorProvider(this.components);
            this.txtCepNo = new System.Windows.Forms.MaskedTextBox();
            this.lblCepNote = new System.Windows.Forms.Label();
            this.btnGirisYap = new System.Windows.Forms.Button();
            this.btnSifreGoster = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.errorLogin)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // txtSifre
            // 
            this.txtSifre.Location = new System.Drawing.Point(353, 276);
            this.txtSifre.Name = "txtSifre";
            this.txtSifre.PasswordChar = '*';
            this.txtSifre.Size = new System.Drawing.Size(164, 20);
            this.txtSifre.TabIndex = 2;
            // 
            // lblCepNo
            // 
            this.lblCepNo.AutoSize = true;
            this.lblCepNo.Location = new System.Drawing.Point(274, 226);
            this.lblCepNo.Name = "lblCepNo";
            this.lblCepNo.Size = new System.Drawing.Size(43, 13);
            this.lblCepNo.TabIndex = 6;
            this.lblCepNo.Text = "Cep No";
            // 
            // lblSifre
            // 
            this.lblSifre.AutoSize = true;
            this.lblSifre.Location = new System.Drawing.Point(274, 279);
            this.lblSifre.Name = "lblSifre";
            this.lblSifre.Size = new System.Drawing.Size(28, 13);
            this.lblSifre.TabIndex = 7;
            this.lblSifre.Text = "Şifre";
            // 
            // errorLogin
            // 
            this.errorLogin.ContainerControl = this;
            // 
            // txtCepNo
            // 
            this.txtCepNo.Location = new System.Drawing.Point(353, 223);
            this.txtCepNo.Mask = "0(999) 000 0000";
            this.txtCepNo.Name = "txtCepNo";
            this.txtCepNo.Size = new System.Drawing.Size(164, 20);
            this.txtCepNo.TabIndex = 1;
            this.txtCepNo.Text = "0";
            // 
            // lblCepNote
            // 
            this.lblCepNote.AutoSize = true;
            this.lblCepNote.Location = new System.Drawing.Point(350, 244);
            this.lblCepNote.Name = "lblCepNote";
            this.lblCepNote.Size = new System.Drawing.Size(120, 13);
            this.lblCepNote.TabIndex = 9;
            this.lblCepNote.Text = "Örnek : 0555 555 5555 ";
            // 
            // btnGirisYap
            // 
            this.btnGirisYap.Image = global::UmranDeviceTransfer.UI.Properties.Resources.icons8_login_button_32;
            this.btnGirisYap.Location = new System.Drawing.Point(353, 325);
            this.btnGirisYap.Name = "btnGirisYap";
            this.btnGirisYap.Size = new System.Drawing.Size(129, 43);
            this.btnGirisYap.TabIndex = 5;
            this.btnGirisYap.Text = "Giriş Yap";
            this.btnGirisYap.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnGirisYap.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnGirisYap.UseVisualStyleBackColor = true;
            this.btnGirisYap.Click += new System.EventHandler(this.btnGirisYap_Click);
            // 
            // btnSifreGoster
            // 
            this.btnSifreGoster.Image = global::UmranDeviceTransfer.UI.Properties.Resources.eye__1_;
            this.btnSifreGoster.Location = new System.Drawing.Point(523, 275);
            this.btnSifreGoster.Name = "btnSifreGoster";
            this.btnSifreGoster.Size = new System.Drawing.Size(29, 22);
            this.btnSifreGoster.TabIndex = 3;
            this.btnSifreGoster.UseVisualStyleBackColor = true;
            this.btnSifreGoster.Click += new System.EventHandler(this.btnSifreGoster_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::UmranDeviceTransfer.UI.Properties.Resources.umram4;
            this.pictureBox1.Location = new System.Drawing.Point(289, 65);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(400, 88);
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // Login
            // 
            this.AcceptButton = this.btnGirisYap;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnSifreGoster);
            this.Controls.Add(this.lblCepNote);
            this.Controls.Add(this.txtCepNo);
            this.Controls.Add(this.lblSifre);
            this.Controls.Add(this.lblCepNo);
            this.Controls.Add(this.txtSifre);
            this.Controls.Add(this.btnGirisYap);
            this.Controls.Add(this.pictureBox1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "Login";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Umram Cihaz Transfer";
            this.Load += new System.EventHandler(this.Login_Load);
            ((System.ComponentModel.ISupportInitialize)(this.errorLogin)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button btnGirisYap;
        private System.Windows.Forms.TextBox txtSifre;
        private System.Windows.Forms.Label lblCepNo;
        private System.Windows.Forms.Label lblSifre;
        private System.Windows.Forms.ErrorProvider errorLogin;
        private System.Windows.Forms.MaskedTextBox txtCepNo;
        private System.Windows.Forms.Label lblCepNote;
        private System.Windows.Forms.Button btnSifreGoster;
    }
}

