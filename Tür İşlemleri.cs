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
    public partial class Tür_İşlemleri : Form
    {
        public Tür_İşlemleri()
        {
            InitializeComponent();
        }

        
        SqlConnection baglanti = new SqlConnection(@"Data Source=.\SQLEXPRESS;Initial Catalog=DBKutuphane;Integrated Security=True");

        
        public void TurListele()
        {
            try
            {
                if (baglanti.State != ConnectionState.Open)
                    baglanti.Open();

                string sorgu = "SELECT * FROM kitap_turleri";
                SqlDataAdapter da = new SqlDataAdapter(sorgu, baglanti);
                DataTable dt = new DataTable();
                da.Fill(dt);

                gridKitapTürleri.DataSource = dt; 
            }
            catch (Exception ex)
            {
                MessageBox.Show("Listeleme hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                baglanti.Close();
            }
        }

       
        private void Tür_İşlemleri_Load(object sender, EventArgs e)
        {
            TurListele();
        }

        
        private void btnKaydet_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtTürAdı.Text.Trim() == "")
                {
                    MessageBox.Show("Lütfen bir tür adı giriniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (baglanti.State != ConnectionState.Open)
                    baglanti.Open();

                string sorgu = "INSERT INTO kitap_turleri (tur_adi) VALUES (@tur_adi)";
                SqlCommand komut = new SqlCommand(sorgu, baglanti);
                komut.Parameters.AddWithValue("@tur_adi", txtTürAdı.Text);

                komut.ExecuteNonQuery();
                MessageBox.Show("Kitap türü başarıyla eklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                TurListele(); 
                txtTürAdı.Clear(); 
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kayıt hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                baglanti.Close();
            }
        }

        
      

      

        
        private void gridKitapTürleri_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (gridKitapTürleri.CurrentRow != null)
            {
                txtTürAdı.Text = gridKitapTürleri.CurrentRow.Cells[1].Value.ToString();
            }
        }

        private void gridKitapTürleri_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
       
            if (gridKitapTürleri.CurrentRow != null)
            {
             
                txtTürAdı.Text = gridKitapTürleri.CurrentRow.Cells[1].Value.ToString();
            }
        }

        private void btnSil_Click_1(object sender, EventArgs e)
        {
            try
            {
               
                if (gridKitapTürleri.CurrentRow == null) return;

                if (baglanti.State != ConnectionState.Open)
                    baglanti.Open();

                string sorgu = "DELETE FROM kitap_turleri WHERE tur_id = @id";
                SqlCommand komut = new SqlCommand(sorgu, baglanti);

             
                komut.Parameters.AddWithValue("@id", gridKitapTürleri.CurrentRow.Cells[0].Value.ToString());

                komut.ExecuteNonQuery();
                MessageBox.Show("Kitap türü başarıyla silindi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                TurListele(); 
                txtTürAdı.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Silme hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                baglanti.Close();
            }
        }

        private void btnGüncelle_Click(object sender, EventArgs e)
        {
            try
            {
                if (gridKitapTürleri.CurrentRow == null) return;

                if (baglanti.State != ConnectionState.Open)
                    baglanti.Open();

                string sorgu = "UPDATE kitap_turleri SET tur_adi = @tur_adi WHERE tur_id = @id";
                SqlCommand komut = new SqlCommand(sorgu, baglanti);

                komut.Parameters.AddWithValue("@tur_adi", txtTürAdı.Text);
                komut.Parameters.AddWithValue("@id", gridKitapTürleri.CurrentRow.Cells[0].Value.ToString());

                komut.ExecuteNonQuery();
                MessageBox.Show("Kitap türü başarıyla güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                TurListele(); 
                txtTürAdı.Clear(); 
            }
            catch (Exception ex)
            {
                MessageBox.Show("Güncelleme hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                baglanti.Close();
            }
        }
    }
}