namespace algoproje1
{
    partial class SurucuForm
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
            txtPlaka = new TextBox();
            dataGridView1 = new DataGridView();
            dateTimePicker1 = new DateTimePicker();
            dateTimePicker2 = new DateTimePicker();
            checkBoxSarj = new CheckBox();
            button1 = new Button();
            lblToplamTutar = new Label();
            btnAnaMenu = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(29, 33);
            label1.Name = "label1";
            label1.Size = new Size(76, 20);
            label1.TabIndex = 0;
            label1.Text = "Ad Soyad:";
            // 
            // txtAdSoyad
            // 
            txtAdSoyad.Location = new Point(120, 29);
            txtAdSoyad.Margin = new Padding(3, 4, 3, 4);
            txtAdSoyad.Name = "txtAdSoyad";
            txtAdSoyad.Size = new Size(188, 27);
            txtAdSoyad.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(29, 83);
            label2.Name = "label2";
            label2.Size = new Size(47, 20);
            label2.TabIndex = 2;
            label2.Text = "Plaka:";
            // 
            // txtPlaka
            // 
            txtPlaka.Location = new Point(120, 79);
            txtPlaka.Margin = new Padding(3, 4, 3, 4);
            txtPlaka.Name = "txtPlaka";
            txtPlaka.Size = new Size(188, 27);
            txtPlaka.TabIndex = 3;
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(29, 136);
            dataGridView1.Margin = new Padding(3, 4, 3, 4);
            dataGridView1.MultiSelect = false;
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.Size = new Size(869, 280);
            dataGridView1.TabIndex = 4;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(29, 440);
            dateTimePicker1.Margin = new Padding(3, 4, 3, 4);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(251, 27);
            dateTimePicker1.TabIndex = 5;
            // 
            // dateTimePicker2
            // 
            dateTimePicker2.Location = new Point(314, 440);
            dateTimePicker2.Margin = new Padding(3, 4, 3, 4);
            dateTimePicker2.Name = "dateTimePicker2";
            dateTimePicker2.Size = new Size(251, 27);
            dateTimePicker2.TabIndex = 6;
            // 
            // checkBoxSarj
            // 
            checkBoxSarj.AutoSize = true;
            checkBoxSarj.Location = new Point(29, 496);
            checkBoxSarj.Margin = new Padding(3, 4, 3, 4);
            checkBoxSarj.Name = "checkBoxSarj";
            checkBoxSarj.Size = new Size(177, 24);
            checkBoxSarj.TabIndex = 7;
            checkBoxSarj.Text = "Şarj Hizmeti İstiyorum";
            checkBoxSarj.UseVisualStyleBackColor = true;
            // 
            // button1
            // 
            button1.Location = new Point(234, 491);
            button1.Margin = new Padding(3, 4, 3, 4);
            button1.Name = "button1";
            button1.Size = new Size(217, 37);
            button1.TabIndex = 8;
            button1.Text = "Rezervasyon Yap";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // lblToplamTutar
            // 
            lblToplamTutar.AutoSize = true;
            lblToplamTutar.Font = new Font("Segoe UI", 12F);
            lblToplamTutar.Location = new Point(29, 560);
            lblToplamTutar.Name = "lblToplamTutar";
            lblToplamTutar.Size = new Size(120, 28);
            lblToplamTutar.TabIndex = 9;
            lblToplamTutar.Text = "Toplam: 0 TL";
            // 
            // btnAnaMenu
            // 
            btnAnaMenu.Location = new Point(738, 24);
            btnAnaMenu.Margin = new Padding(3, 4, 3, 4);
            btnAnaMenu.Name = "btnAnaMenu";
            btnAnaMenu.Size = new Size(160, 37);
            btnAnaMenu.TabIndex = 10;
            btnAnaMenu.Text = "Ana Menü";
            btnAnaMenu.UseVisualStyleBackColor = true;
            btnAnaMenu.Click += btnAnaMenu_Click;
            // 
            // SurucuForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(928, 624);
            Controls.Add(lblToplamTutar);
            Controls.Add(button1);
            Controls.Add(checkBoxSarj);
            Controls.Add(dateTimePicker2);
            Controls.Add(dateTimePicker1);
            Controls.Add(dataGridView1);
            Controls.Add(txtPlaka);
            Controls.Add(label2);
            Controls.Add(txtAdSoyad);
            Controls.Add(label1);
            Controls.Add(btnAnaMenu);
            Margin = new Padding(3, 4, 3, 4);
            Name = "SurucuForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "ParkShare - Akıllı Park Sistemi";
            Activated += SurucuForm_Activated;
            Load += SurucuForm_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private void SurucuForm_Load(object sender, EventArgs e)
        {
            VeriDeposu.BaslangicVerileriniYukle();
        }

        #endregion

        private Label label1;
        private TextBox txtAdSoyad;
        private Label label2;
        private TextBox txtPlaka;
        private DataGridView dataGridView1;
        private DateTimePicker dateTimePicker1;
        private DateTimePicker dateTimePicker2;
        private CheckBox checkBoxSarj;
        private Button button1;
        private Label lblToplamTutar;
        private Button btnAnaMenu;
    }
}