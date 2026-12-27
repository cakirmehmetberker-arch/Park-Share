namespace algoproje1
{
    partial class OtoparkSahibiForm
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
            label1 = new Label();
            txtAdSoyad = new TextBox();
            label2 = new Label();
            txtSirketAdi = new TextBox();
            label3 = new Label();
            txtKonum = new TextBox();
            label4 = new Label();
            txtSaatlikUcret = new TextBox();
            checkBoxSarj = new CheckBox();
            label5 = new Label();
            txtSarjTipi = new TextBox();
            label6 = new Label();
            txtSarjBirimFiyat = new TextBox();
            button1 = new Button();
            lblBilgi = new Label();
            label7 = new Label();
            dataGridView1 = new DataGridView();
            label8 = new Label();
            dataGridView2 = new DataGridView();
            btnAnaMenu = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView2).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(23, 29);
            label1.Name = "label1";
            label1.Size = new Size(76, 20);
            label1.TabIndex = 18;
            label1.Text = "Ad Soyad:";
            // 
            // txtAdSoyad
            // 
            txtAdSoyad.Location = new Point(126, 24);
            txtAdSoyad.Margin = new Padding(3, 4, 3, 4);
            txtAdSoyad.Name = "txtAdSoyad";
            txtAdSoyad.Size = new Size(205, 27);
            txtAdSoyad.TabIndex = 17;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(354, 29);
            label2.Name = "label2";
            label2.Size = new Size(49, 20);
            label2.TabIndex = 16;
            label2.Text = "Şirket:";
            // 
            // txtSirketAdi
            // 
            txtSirketAdi.Location = new Point(423, 24);
            txtSirketAdi.Margin = new Padding(3, 4, 3, 4);
            txtSirketAdi.Name = "txtSirketAdi";
            txtSirketAdi.Size = new Size(205, 27);
            txtSirketAdi.TabIndex = 15;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(23, 77);
            label3.Name = "label3";
            label3.Size = new Size(59, 20);
            label3.TabIndex = 14;
            label3.Text = "Konum:";
            // 
            // txtKonum
            // 
            txtKonum.Location = new Point(126, 72);
            txtKonum.Margin = new Padding(3, 4, 3, 4);
            txtKonum.Name = "txtKonum";
            txtKonum.Size = new Size(205, 27);
            txtKonum.TabIndex = 13;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(354, 77);
            label4.Name = "label4";
            label4.Size = new Size(85, 20);
            label4.TabIndex = 12;
            label4.Text = "Saatlik (TL):";
            // 
            // txtSaatlikUcret
            // 
            txtSaatlikUcret.Location = new Point(451, 72);
            txtSaatlikUcret.Margin = new Padding(3, 4, 3, 4);
            txtSaatlikUcret.Name = "txtSaatlikUcret";
            txtSaatlikUcret.Size = new Size(102, 27);
            txtSaatlikUcret.TabIndex = 11;
            // 
            // checkBoxSarj
            // 
            checkBoxSarj.AutoSize = true;
            checkBoxSarj.Location = new Point(577, 75);
            checkBoxSarj.Margin = new Padding(3, 4, 3, 4);
            checkBoxSarj.Name = "checkBoxSarj";
            checkBoxSarj.Size = new Size(146, 24);
            checkBoxSarj.TabIndex = 10;
            checkBoxSarj.Text = "Şarj İstasyonu Var";
            checkBoxSarj.UseVisualStyleBackColor = true;
            checkBoxSarj.CheckedChanged += checkBoxSarj_CheckedChanged;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(23, 125);
            label5.Name = "label5";
            label5.Size = new Size(66, 20);
            label5.TabIndex = 9;
            label5.Text = "Şarj Tipi:";
            // 
            // txtSarjTipi
            // 
            txtSarjTipi.Enabled = false;
            txtSarjTipi.Location = new Point(126, 120);
            txtSarjTipi.Margin = new Padding(3, 4, 3, 4);
            txtSarjTipi.Name = "txtSarjTipi";
            txtSarjTipi.Size = new Size(159, 27);
            txtSarjTipi.TabIndex = 8;
            txtSarjTipi.Text = "AC Fast";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(309, 125);
            label6.Name = "label6";
            label6.Size = new Size(66, 20);
            label6.TabIndex = 7;
            label6.Text = "Şarj (TL):";
            // 
            // txtSarjBirimFiyat
            // 
            txtSarjBirimFiyat.Enabled = false;
            txtSarjBirimFiyat.Location = new Point(389, 120);
            txtSarjBirimFiyat.Margin = new Padding(3, 4, 3, 4);
            txtSarjBirimFiyat.Name = "txtSarjBirimFiyat";
            txtSarjBirimFiyat.Size = new Size(91, 27);
            txtSarjBirimFiyat.TabIndex = 6;
            txtSarjBirimFiyat.Text = "50";
            // 
            // button1
            // 
            button1.Location = new Point(509, 117);
            button1.Margin = new Padding(3, 4, 3, 4);
            button1.Name = "button1";
            button1.Size = new Size(166, 40);
            button1.TabIndex = 5;
            button1.Text = "Park Alanı Ekle";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // lblBilgi
            // 
            lblBilgi.AutoSize = true;
            lblBilgi.Location = new Point(703, 127);
            lblBilgi.Name = "lblBilgi";
            lblBilgi.Size = new Size(214, 20);
            lblBilgi.TabIndex = 4;
            lblBilgi.Text = "Toplam Park: 0 | Rezervasyon: 0";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(23, 179);
            label7.Name = "label7";
            label7.Size = new Size(91, 20);
            label7.TabIndex = 3;
            label7.Text = "Park Alanları";
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(23, 208);
            dataGridView1.Margin = new Padding(3, 4, 3, 4);
            dataGridView1.MultiSelect = false;
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.Size = new Size(1080, 260);
            dataGridView1.TabIndex = 2;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(23, 488);
            label8.Name = "label8";
            label8.Size = new Size(108, 20);
            label8.TabIndex = 1;
            label8.Text = "Rezervasyonlar";
            // 
            // dataGridView2
            // 
            dataGridView2.AllowUserToAddRows = false;
            dataGridView2.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView2.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView2.Location = new Point(23, 517);
            dataGridView2.Margin = new Padding(3, 4, 3, 4);
            dataGridView2.MultiSelect = false;
            dataGridView2.Name = "dataGridView2";
            dataGridView2.ReadOnly = true;
            dataGridView2.RowHeadersWidth = 51;
            dataGridView2.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView2.Size = new Size(1080, 273);
            dataGridView2.TabIndex = 0;
            // 
            // btnAnaMenu
            // 
            btnAnaMenu.Location = new Point(960, 19);
            btnAnaMenu.Margin = new Padding(3, 4, 3, 4);
            btnAnaMenu.Name = "btnAnaMenu";
            btnAnaMenu.Size = new Size(143, 40);
            btnAnaMenu.TabIndex = 19;
            btnAnaMenu.Text = "Ana Menü";
            btnAnaMenu.UseVisualStyleBackColor = true;
            btnAnaMenu.Click += btnAnaMenu_Click;
            // 
            // OtoparkSahibiForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1126, 820);
            Controls.Add(dataGridView2);
            Controls.Add(label8);
            Controls.Add(dataGridView1);
            Controls.Add(label7);
            Controls.Add(lblBilgi);
            Controls.Add(button1);
            Controls.Add(txtSarjBirimFiyat);
            Controls.Add(label6);
            Controls.Add(txtSarjTipi);
            Controls.Add(label5);
            Controls.Add(checkBoxSarj);
            Controls.Add(txtSaatlikUcret);
            Controls.Add(label4);
            Controls.Add(txtKonum);
            Controls.Add(label3);
            Controls.Add(txtSirketAdi);
            Controls.Add(label2);
            Controls.Add(txtAdSoyad);
            Controls.Add(label1);
            Controls.Add(btnAnaMenu);
            Margin = new Padding(3, 4, 3, 4);
            Name = "OtoparkSahibiForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "ParkShare - Otopark Ekleme Formu";
            Activated += OtoparkSahibiForm_Activated;
            Load += OtoparkSahibiForm_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private void OtoparkSahibiForm_Load(object sender, EventArgs e)
        {
            VeriDeposu.BaslangicVerileriniYukle();
        }

        #endregion

        private Label label1;
        private TextBox txtAdSoyad;
        private Label label2;
        private TextBox txtSirketAdi;
        private Label label3;
        private TextBox txtKonum;
        private Label label4;
        private TextBox txtSaatlikUcret;
        private CheckBox checkBoxSarj;
        private Label label5;
        private TextBox txtSarjTipi;
        private Label label6;
        private TextBox txtSarjBirimFiyat;
        private Button button1;
        private Label lblBilgi;
        private Label label7;
        private DataGridView dataGridView1;
        private Label label8;
        private DataGridView dataGridView2;
        private Button btnAnaMenu;
    }
}