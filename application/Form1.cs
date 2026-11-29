using System;
using System.Data;
using System.Data.OleDb;
using System.Windows.Forms;

namespace ZooManagementApp
{
    public partial class Form1 : Form
    {
        string baglantiCumlesi = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=ZooManagementSystem.accdb;";

        public Form1()
        {
            InitializeComponent();
        }

        private void VerileriListele()
        {
            try
            {
                using (OleDbConnection baglanti = new OleDbConnection(baglantiCumlesi))
                {
                    OleDbDataAdapter da = new OleDbDataAdapter("SELECT * FROM HAYVAN", baglanti);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvHayvanlar.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veritabanı okuma hatası: " + ex.Message);
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            VerileriListele();
        }

        private void btnListele_Click(object sender, EventArgs e)
        {
            VerileriListele();
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            try
            {
                using (OleDbConnection baglanti = new OleDbConnection(baglantiCumlesi))
                {
                    baglanti.Open();
                    string sorgu = "INSERT INTO HAYVAN (HayvanKod, Ad, Irk, Cinsiyet, Yas, KimlikNo) VALUES (?, ?, ?, ?, ?, ?)";
                    OleDbCommand komut = new OleDbCommand(sorgu, baglanti);
                    komut.Parameters.AddWithValue("?", txtHayvanKod.Text);
                    komut.Parameters.AddWithValue("?", txtAd.Text);
                    komut.Parameters.AddWithValue("?", txtIrk.Text);
                    komut.Parameters.AddWithValue("?", txtCinsiyet.Text);
                    komut.Parameters.AddWithValue("?", int.Parse(txtYas.Text));
                    komut.Parameters.AddWithValue("?", txtKimlikNo.Text);

                    komut.ExecuteNonQuery();
                    MessageBox.Show("Hayvan eklendi.");
                    VerileriListele();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            try
            {
                using (OleDbConnection baglanti = new OleDbConnection(baglantiCumlesi))
                {
                    baglanti.Open();
                    string sorgu = "UPDATE HAYVAN SET Ad = ?, Irk = ?, Cinsiyet = ?, Yas = ?, KimlikNo = ? WHERE HayvanKod = ?";
                    OleDbCommand komut = new OleDbCommand(sorgu, baglanti);
                    komut.Parameters.AddWithValue("?", txtAd.Text);
                    komut.Parameters.AddWithValue("?", txtIrk.Text);
                    komut.Parameters.AddWithValue("?", txtCinsiyet.Text);
                    komut.Parameters.AddWithValue("?", int.Parse(txtYas.Text));
                    komut.Parameters.AddWithValue("?", txtKimlikNo.Text);
                    komut.Parameters.AddWithValue("?", txtHayvanKod.Text);

                    komut.ExecuteNonQuery();
                    MessageBox.Show("Hayvan güncellendi.");
                    VerileriListele();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            try
            {
                using (OleDbConnection baglanti = new OleDbConnection(baglantiCumlesi))
                {
                    baglanti.Open();
                    string sorgu = "DELETE FROM HAYVAN WHERE HayvanKod = ?";
                    OleDbCommand komut = new OleDbCommand(sorgu, baglanti);
                    komut.Parameters.AddWithValue("?", txtHayvanKod.Text);

                    komut.ExecuteNonQuery();
                    MessageBox.Show("Hayvan silindi.");
                    VerileriListele();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }
    }
}