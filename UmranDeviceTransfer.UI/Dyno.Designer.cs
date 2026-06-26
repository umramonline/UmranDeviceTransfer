namespace UmranDeviceTransfer.UI
{
    partial class Dyno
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Dyno));
            this.dynoGrid = new System.Windows.Forms.DataGridView();
            this.groupBoxAramalar = new System.Windows.Forms.GroupBox();
            this.btnGonder = new System.Windows.Forms.Button();
            this.btnAra = new System.Windows.Forms.Button();
            this.txtSasi = new System.Windows.Forms.TextBox();
            this.lblSasi = new System.Windows.Forms.Label();
            this.txtPlaka = new System.Windows.Forms.TextBox();
            this.lblPlaka = new System.Windows.Forms.Label();
            this.dateTimeTarih2 = new System.Windows.Forms.DateTimePicker();
            this.lblTarihAra = new System.Windows.Forms.Label();
            this.dateTimeTarih = new System.Windows.Forms.DateTimePicker();
            ((System.ComponentModel.ISupportInitialize)(this.dynoGrid)).BeginInit();
            this.groupBoxAramalar.SuspendLayout();
            this.SuspendLayout();
            // 
            // dynoGrid
            // 
            this.dynoGrid.AllowUserToAddRows = false;
            this.dynoGrid.AllowUserToDeleteRows = false;
            this.dynoGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dynoGrid.Location = new System.Drawing.Point(12, 140);
            this.dynoGrid.MultiSelect = false;
            this.dynoGrid.Name = "dynoGrid";
            this.dynoGrid.ReadOnly = true;
            this.dynoGrid.Size = new System.Drawing.Size(1244, 470);
            this.dynoGrid.TabIndex = 3;
            // 
            // groupBoxAramalar
            // 
            this.groupBoxAramalar.Controls.Add(this.btnGonder);
            this.groupBoxAramalar.Controls.Add(this.btnAra);
            this.groupBoxAramalar.Controls.Add(this.txtSasi);
            this.groupBoxAramalar.Controls.Add(this.lblSasi);
            this.groupBoxAramalar.Controls.Add(this.txtPlaka);
            this.groupBoxAramalar.Controls.Add(this.lblPlaka);
            this.groupBoxAramalar.Controls.Add(this.dateTimeTarih2);
            this.groupBoxAramalar.Controls.Add(this.lblTarihAra);
            this.groupBoxAramalar.Controls.Add(this.dateTimeTarih);
            this.groupBoxAramalar.Location = new System.Drawing.Point(12, 12);
            this.groupBoxAramalar.Name = "groupBoxAramalar";
            this.groupBoxAramalar.Size = new System.Drawing.Size(1244, 108);
            this.groupBoxAramalar.TabIndex = 2;
            this.groupBoxAramalar.TabStop = false;
            this.groupBoxAramalar.Text = "Aramalar";
            // 
            // btnGonder
            // 
            this.btnGonder.Location = new System.Drawing.Point(464, 77);
            this.btnGonder.Name = "btnGonder";
            this.btnGonder.Size = new System.Drawing.Size(75, 23);
            this.btnGonder.TabIndex = 7;
            this.btnGonder.Text = "Gönder";
            this.btnGonder.UseVisualStyleBackColor = true;
            this.btnGonder.Click += new System.EventHandler(this.btnGonder_Click);
            // 
            // btnAra
            // 
            this.btnAra.Location = new System.Drawing.Point(369, 77);
            this.btnAra.Name = "btnAra";
            this.btnAra.Size = new System.Drawing.Size(75, 23);
            this.btnAra.TabIndex = 6;
            this.btnAra.Text = "Ara";
            this.btnAra.UseVisualStyleBackColor = true;
            this.btnAra.Click += new System.EventHandler(this.btnAra_Click);
            // 
            // txtSasi
            // 
            this.txtSasi.Location = new System.Drawing.Point(81, 80);
            this.txtSasi.Name = "txtSasi";
            this.txtSasi.Size = new System.Drawing.Size(229, 20);
            this.txtSasi.TabIndex = 5;
            // 
            // lblSasi
            // 
            this.lblSasi.AutoSize = true;
            this.lblSasi.Location = new System.Drawing.Point(13, 84);
            this.lblSasi.Name = "lblSasi";
            this.lblSasi.Size = new System.Drawing.Size(27, 13);
            this.lblSasi.TabIndex = 4;
            this.lblSasi.Text = "Şasi";
            // 
            // txtPlaka
            // 
            this.txtPlaka.Location = new System.Drawing.Point(81, 52);
            this.txtPlaka.Name = "txtPlaka";
            this.txtPlaka.Size = new System.Drawing.Size(229, 20);
            this.txtPlaka.TabIndex = 3;
            // 
            // lblPlaka
            // 
            this.lblPlaka.AutoSize = true;
            this.lblPlaka.Location = new System.Drawing.Point(13, 55);
            this.lblPlaka.Name = "lblPlaka";
            this.lblPlaka.Size = new System.Drawing.Size(34, 13);
            this.lblPlaka.TabIndex = 1;
            this.lblPlaka.Text = "Plaka";
            // 
            // dateTimeTarih2
            // 
            this.dateTimeTarih2.CustomFormat = "dd.MM.yyyy";
            this.dateTimeTarih2.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dateTimeTarih2.Location = new System.Drawing.Point(203, 19);
            this.dateTimeTarih2.Name = "dateTimeTarih2";
            this.dateTimeTarih2.Size = new System.Drawing.Size(107, 20);
            this.dateTimeTarih2.TabIndex = 2;
            // 
            // lblTarihAra
            // 
            this.lblTarihAra.AutoSize = true;
            this.lblTarihAra.Location = new System.Drawing.Point(13, 25);
            this.lblTarihAra.Name = "lblTarihAra";
            this.lblTarihAra.Size = new System.Drawing.Size(62, 13);
            this.lblTarihAra.TabIndex = 1;
            this.lblTarihAra.Text = "Tarih Aralığı";
            // 
            // dateTimeTarih
            // 
            this.dateTimeTarih.CustomFormat = "dd.MM.yyyy";
            this.dateTimeTarih.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dateTimeTarih.Location = new System.Drawing.Point(81, 19);
            this.dateTimeTarih.Name = "dateTimeTarih";
            this.dateTimeTarih.Size = new System.Drawing.Size(116, 20);
            this.dateTimeTarih.TabIndex = 0;
            // 
            // Dyno
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1271, 634);
            this.Controls.Add(this.dynoGrid);
            this.Controls.Add(this.groupBoxAramalar);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Dyno";
            this.Text = "Dyno";
            ((System.ComponentModel.ISupportInitialize)(this.dynoGrid)).EndInit();
            this.groupBoxAramalar.ResumeLayout(false);
            this.groupBoxAramalar.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dynoGrid;
        private System.Windows.Forms.GroupBox groupBoxAramalar;
        private System.Windows.Forms.Button btnGonder;
        private System.Windows.Forms.Button btnAra;
        private System.Windows.Forms.TextBox txtSasi;
        private System.Windows.Forms.Label lblSasi;
        private System.Windows.Forms.TextBox txtPlaka;
        private System.Windows.Forms.Label lblPlaka;
        private System.Windows.Forms.DateTimePicker dateTimeTarih2;
        private System.Windows.Forms.Label lblTarihAra;
        private System.Windows.Forms.DateTimePicker dateTimeTarih;
    }
}