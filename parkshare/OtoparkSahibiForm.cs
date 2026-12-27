using System;
using System.Collections.Generic;
using System.Windows.Forms;
using OtoparkKutuphanesi;
namespace algoproje1
{
    public partial class OtoparkSahibiForm : Form
    {
        public OtoparkSahibiForm()
        {
            InitializeComponent();
            VeriDeposu.BaslangicVerileriniYukle();
            TablolariYenile();
        }
        private void checkBoxSarj_CheckedChanged(object sender, EventArgs e)
        {
            bool aktif = checkBoxSarj.Checked;
            txtSarjTipi.Enabled = aktif;
            txtSarjBirimFiyat.Enabled = aktif;
        }
        private void btnAnaMenu_Click(object sender, EventArgs e)
        {
            Close();
        }
        private void OtoparkSahibiForm_Activated(object sender, EventArgs e)
        {
            TablolariYenile();
        }
        private void TablolariYenile()
        {
            List<ParkAlani> parklar = VeriDeposu.ParkListesi;
            List<Rezervasyon> rezervasyonlar = VeriDeposu.RezervasyonListesi;

            dataGridView1.DataSource = null;
            dataGridView1.DataSource = parklar;
            if (dataGridView1.Columns["SarjUnitesi"] != null)
            {
                dataGridView1.Columns["SarjUnitesi"].Visible = false;
            }
            if (dataGridView1.Columns["SahipInfo"] != null)
            {
                dataGridView1.Columns["SahipInfo"].Visible = false;
            }
            if (dataGridView1.Columns["Id"] != null)
            {
                dataGridView1.Columns["Id"].Visible = false;
            }
            if (dataGridView1.Columns["Konum"] != null)
            {
                dataGridView1.Columns["Konum"].HeaderText = "Otopark Konumu";
            }
            if (dataGridView1.Columns["SaatlikUcret"] != null)
            {
                dataGridView1.Columns["SaatlikUcret"].HeaderText = "Saatlik Ücret (TL)";
            }
            if (dataGridView1.Columns["Durum"] != null)
            {
                dataGridView1.Columns["Durum"].HeaderText = "Durum";
            }
            dataGridView2.DataSource = null;
            dataGridView2.DataSource = rezervasyonlar;
            if (dataGridView2.Columns["SurucuInfo"] != null)
            {
                dataGridView2.Columns["SurucuInfo"].Visible = false;
            }
            if (dataGridView2.Columns["ParkAlaniInfo"] != null)
            {
                dataGridView2.Columns["ParkAlaniInfo"].Visible = false;
            }
            if (dataGridView2.Columns["UcretHesaplayici"] != null)
            {
                dataGridView2.Columns["UcretHesaplayici"].Visible = false;
            }
            if (dataGridView2.Columns["Id"] != null)
            {
                dataGridView2.Columns["Id"].HeaderText = "No";
            }
            if (dataGridView2.Columns["SurucuAdPlaka"] != null)
            {
                dataGridView2.Columns["SurucuAdPlaka"].HeaderText = "Sürücü / Plaka";
            }
            if (dataGridView2.Columns["OtoparkKonum"] != null)
            {
                dataGridView2.Columns["OtoparkKonum"].HeaderText = "Otopark";
            }
            if (dataGridView2.Columns["ToplamTutar"] != null)
            {
                dataGridView2.Columns["ToplamTutar"].HeaderText = "Tutar (TL)";
            }

            lblBilgi.Text = "Toplam Park: " + parklar.Count + " | Rezervasyon: " + rezervasyonlar.Count;
        }
        private void button1_Click(object sender, EventArgs e)
        {
            string adSoyad = txtAdSoyad.Text;
            string sirketAdi = txtSirketAdi.Text;
            string konum = txtKonum.Text;
            if (string.IsNullOrWhiteSpace(adSoyad) || string.IsNullOrWhiteSpace(sirketAdi) || string.IsNullOrWhiteSpace(konum))
            {
                MessageBox.Show("Lütfen Ad Soyad, Şirket ve Konum alanlarını doldurun!");
                return;
            }
            int saatlikUcret;
            bool ucretGecerli = int.TryParse(txtSaatlikUcret.Text, out saatlikUcret);
            if (!ucretGecerli || saatlikUcret <= 0)
            {
                MessageBox.Show("Lütfen pozitif bir saatlik ücret girin!");
                return;
            }
            int yeniId = VeriDeposu.ParkListesi.Count + 1;
            OtoparkSahibi yeniSahip = new OtoparkSahibi(yeniId + 10, adSoyad, sirketAdi);
            SarjIstasyonu sarjUnitesi = null;
            if (checkBoxSarj.Checked)
            {
                int birimFiyat;
                bool fiyatGecerli = int.TryParse(txtSarjBirimFiyat.Text, out birimFiyat);
                if (!fiyatGecerli || birimFiyat <= 0)
                {
                    MessageBox.Show("Lütfen pozitif bir şarj birim fiyatı girin!");
                    return;
                }
                string sarjTipi = txtSarjTipi.Text;
                if (string.IsNullOrWhiteSpace(sarjTipi))
                {
                    sarjTipi = "AC Fast";
                }
                sarjUnitesi = new SarjIstasyonu(yeniId, sarjTipi, birimFiyat);
            }
            ParkAlani yeniPark = new ParkAlani(yeniId, konum, saatlikUcret, yeniSahip, sarjUnitesi);
            VeriDeposu.ParkListesi.Add(yeniPark);
            TablolariYenile();
            txtKonum.Clear();
            txtSaatlikUcret.Clear();
            MessageBox.Show("Park alanı eklendi.");
        }
    }
}