using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace Kütüphane
{
    public partial class FrmGiris : Form
    {
        // Bağlantı cümlesi (Eğer SQL'de hata alırsan buradaki DataSource'u ".\SQLEXPRESS" yap)
        SqlConnection baglanti = new SqlConnection(@"Data Source=.\SQLEXPRESS; Initial Catalog=KutuphaneOtomasyonu; Integrated Security=True");

        public FrmGiris()
        {
            InitializeComponent();
        }

        private void FrmGiris_Load(object sender, EventArgs e)
        {
            // Form açılırken bağlantıyı bir kez kontrol et, hata varsa söyle
            try
            {
                baglanti.Open();
                baglanti.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veritabanına bağlanılamadı! SQL Server bağlantını kontrol et. Hata: " + ex.Message);
            }
        }

        private void btnGiris_Click(object sender, EventArgs e)
        {
            baglanti.Open();
            // SQL Injection korumalı sorgu
            SqlCommand komut = new SqlCommand("SELECT * FROM Kullanicilar WHERE kullanici_adi=@p1 AND sifre=@p2", baglanti);
            komut.Parameters.AddWithValue("@p1",   txtKullanıcıAdı.Text);
            komut.Parameters.AddWithValue("@p2", txtSifre.Text);

            SqlDataReader dr = komut.ExecuteReader();

            if (dr.Read())
            {
                // Giriş başarılıysa diğer forma geç
                FrmAnaSayfa anaEkran = new  FrmAnaSayfa();
                anaEkran.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Hatalı Giriş!");
            }
            baglanti.Close();
        }
    }
}

