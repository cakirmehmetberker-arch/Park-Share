using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
namespace algoproje1
{
    public partial class AnaPanelForm : Form
    {
        public AnaPanelForm()
        {
            InitializeComponent();
            VeriDeposu.BaslangicVerileriniYukle();
        }
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
        }
        private void button1_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem != null)
            {
                string secilenRol = comboBox1.SelectedItem.ToString();
                if (secilenRol == "Sürücü")
                {
                    SurucuForm surucuForm = new SurucuForm();
                    surucuForm.FormClosed += AltForm_FormClosed;
                    surucuForm.Show();
                    Hide();
                }
                else if (secilenRol == "Otopark Sahibi")
                {
                    OtoparkSahibiForm sahipForm = new OtoparkSahibiForm();
                    sahipForm.FormClosed += AltForm_FormClosed;
                    sahipForm.Show();
                    Hide();
                }
            }
            else
            {
                MessageBox.Show("Lütfen bir kullanıcı türü seçiniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        private void AltForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            Show();
        }
    }
}