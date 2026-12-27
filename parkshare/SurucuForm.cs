using System;
using System.Collections.Generic;
using System.Windows.Forms;
using OtoparkKutuphanesi;
namespace algoproje1
{
    public partial class SurucuForm : Form
    {
        private List<ParkAlani> parkListesi = VeriDeposu.ParkListesi;
        private List<Rezervasyon> rezervasyonListesi = VeriDeposu.RezervasyonListesi;
        public SurucuForm()
        {
            InitializeComponent();
            VeriDeposu.BaslangicVerileriniYukle();
            TablolariYenile();
        }
        private void btnAnaMenu_Click(object sender, EventArgs e)
        {
            Close();
        }
        private void SurucuForm_Activated(object sender, EventArgs e)
        {
            TablolariYenile();
        }
        private void TablolariYenile()
        {
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = parkListesi;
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
            if (dataGridView1.Columns["SahipBilgisi"] != null)
            {
                dataGridView1.Columns["SahipBilgisi"].HeaderText = "Otopark Sahibi (1. İstemci)";
            }
            if (dataGridView1.Columns["SarjBilgisi"] != null)
            {
                dataGridView1.Columns["SarjBilgisi"].HeaderText = "Şarj Özelliği";
            }
            if (dataGridView1.Columns["Durum"] != null)
            {
                dataGridView1.Columns["Durum"].HeaderText = "Park Durumu";
            }
        }
        private void button1_Click(object sender, EventArgs e)
        {
            string adSoyad = txtAdSoyad.Text;
            string plaka = txtPlaka.Text;
            if (string.IsNullOrWhiteSpace(adSoyad) || string.IsNullOrWhiteSpace(plaka))
            {
                MessageBox.Show("Lütfen Ad Soyad ve Plaka bilgilerini giriniz!");
                return;
            }
            if (dataGridView1.SelectedRows.Count > 0)
            {
                int secilenIndex = dataGridView1.SelectedRows[0].Index;
                ParkAlani secilenPark = parkListesi[secilenIndex];
                if (secilenPark.Durum == "Dolu")
                {
                    MessageBox.Show("Seçilen park alanı dolu!");
                    return;
                }
                DateTime baslangic = dateTimePicker1.Value;
                DateTime bitis = dateTimePicker2.Value;
                if (bitis.Date < baslangic.Date)
                {
                    MessageBox.Show("Bitiş tarihi başlangıç tarihinden önce olamaz!");
                    return;
                }
                if (checkBoxSarj.Checked && secilenPark.SarjUnitesi == null)
                {
                    MessageBox.Show("Seçilen otoparkta şarj istasyonu yok!");
                    return;
                }
                Surucu aktifSurucu = new Surucu(
                    rezervasyonListesi.Count + 1,
                    adSoyad,
                    plaka,
                    checkBoxSarj.Checked
                );
                IUcretHesaplayici hesaplayici;
                if (checkBoxSarj.Checked)
                {
                    hesaplayici = new SarjliParkHesaplayici();
                }
                else
                {
                    hesaplayici = new StandartParkHesaplayici();
                }
                Rezervasyon yeniRezervasyon = new Rezervasyon(
                    rezervasyonListesi.Count + 1,
                    aktifSurucu,
                    secilenPark,
                    baslangic,
                    bitis,
                    checkBoxSarj.Checked,
                    hesaplayici
                );
                rezervasyonListesi.Add(yeniRezervasyon);
                secilenPark.Durum = "Dolu";
                TablolariYenile();
                lblToplamTutar.Text = "Toplam: " + yeniRezervasyon.ToplamTutar + " TL";
                MessageBox.Show(
                    "Rezervasyon Başarıyla Oluşturuldu!\n\n" +
                    "Sürücü (2. İstemci): " + yeniRezervasyon.SurucuInfo.AdSoyad + " (" + yeniRezervasyon.SurucuInfo.Plaka + ")\n" +
                    "Otopark: " + yeniRezervasyon.ParkAlaniInfo.Konum + "\n" +
                    "Otopark Sahibi (1. İstemci): " + yeniRezervasyon.ParkAlaniInfo.SahipInfo.AdSoyad + " - " + yeniRezervasyon.ParkAlaniInfo.SahipInfo.SirketAdi + "\n" +
                    "Toplam Tutar: " + yeniRezervasyon.ToplamTutar + " TL",
                    "ParkShare Bilgilendirme",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            else
            {
                MessageBox.Show("Lütfen tablodan bir otopark alanı seçin!");
            }
        }
    }
}