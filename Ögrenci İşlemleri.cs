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
    
    public partial class Öğrenci_İşlemleri : Form
    {
      
        
           public Öğrenci_İşlemleri()
            {
                InitializeComponent();

               

            }
        

    
        SqlConnection baglanti = new SqlConnection(@"Data Source=.\SQLEXPRESS;Initial Catalog=DBKutuphane;Integrated Security=True");

        
        private void Öğrenci_İşlemleri_Load(object sender, EventArgs e)
        {
            OgrenciListele();
        }

       
        public void OgrenciListele()
        {
            try
            {
                if (baglanti.State != ConnectionState.Open) baglanti.Open();
                string sorgu = "SELECT * FROM ogrenciler";
                SqlDataAdapter da = new SqlDataAdapter(sorgu, baglanti);
                DataTable dt = new DataTable();
                da.Fill(dt);
                gridOgranci.DataSource = dt; 
            }
            catch (Exception ex)
            {
                MessageBox.Show("Listeleme hatası: " + ex.Message);
            }
            finally
            {
                baglanti.Close();
            }
        }


        public void Temizle()
        {
            txtOkulNo.Clear();
            txtAd.Clear();
            txtSoyad.Clear();
            txtTelefon.Clear();
            if (comboSınıf.Items.Count > 0) comboSınıf.SelectedIndex = 0;
            if (comboCinsiyet.Items.Count > 0) comboCinsiyet.SelectedIndex = 0;
        }

   
        private void btnKaydett_Click(object sender, EventArgs e)
        {
            try
            {
                baglanti.Open();
             
                string sorgu = "INSERT INTO Ogrenciler (okul_no, ad, soyad, sinif, cinsiyet, telefon) VALUES (@p1, @p2, @p3, @p4, @p5, @p6)";

                SqlCommand komut = new SqlCommand(sorgu, baglanti);

             
                komut.Parameters.AddWithValue("@p1", txtOkulNo.Text);
                komut.Parameters.AddWithValue("@p2", txtAd.Text);
                komut.Parameters.AddWithValue("@p3", txtSoyad.Text);
                komut.Parameters.AddWithValue("@p4", comboSınıf.Text); 
                komut.Parameters.AddWithValue("@p5", comboCinsiyet.Text);
                komut.Parameters.AddWithValue("@p6", txtTelefon.Text);

                komut.ExecuteNonQuery();
                baglanti.Close();
                string listeleSorgu = "SELECT * FROM Ogrenciler";
                SqlDataAdapter da = new SqlDataAdapter(listeleSorgu, baglanti);
                DataTable dt = new DataTable();
                da.Fill(dt);
                gridOgranci.DataSource = dt;

                MessageBox.Show("Öğrenci başarıyla kaydedildi!");
         
            }
            catch (Exception hata)
            {
                MessageBox.Show("Kayıt hatası: " + hata.Message);
            }
        }

        private void OgrenciForm_Load(object sender, EventArgs e)
        {
           
            
              
                comboCinsiyet.Items.Clear();
                comboCinsiyet.Items.Add("Kız");
                comboCinsiyet.Items.Add("Erkek");

          
                try
                {
                    if (baglanti.State != ConnectionState.Open) baglanti.Open();
                    string sorgu = "SELECT DISTINCT sinif FROM ogrenciler";
                    SqlCommand komut = new SqlCommand(sorgu, baglanti);
                    SqlDataReader dr = komut.ExecuteReader();
                    comboSınıf.Items.Clear();
                    while (dr.Read()) { comboSınıf.Items.Add(dr["sinif"].ToString()); }
                    baglanti.Close();
                }
                catch { }
            
        }

        private void grpBoxBilgiGirisi_Enter(object sender, EventArgs e)
        {

        }

        private void txtÖgrenciAdı_TextChanged_1(object sender, EventArgs e)
        {
            try
            {
                if (baglanti.State != ConnectionState.Open) baglanti.Open();

                string sorgu = "SELECT * FROM ogrenciler WHERE ad LIKE @aranan";
                SqlDataAdapter da = new SqlDataAdapter(sorgu, baglanti);
                da.SelectCommand.Parameters.AddWithValue("@aranan", "%" + txtÖgrenciAdı.Text + "%");
                DataTable dt = new DataTable();
                da.Fill(dt);
                gridOgranci.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Arama hatası: " + ex.Message);
            }
            finally
            {
                baglanti.Close();
            }
        }

       
        
        

        private void gridOgranci_CellClick_1(object sender, DataGridViewCellEventArgs e)
        {
            if (gridOgranci.CurrentRow != null)
            {

                txtOkulNo.Text = gridOgranci.CurrentRow.Cells[1].Value.ToString();
                txtAd.Text = gridOgranci.CurrentRow.Cells[2].Value.ToString();
                txtSoyad.Text = gridOgranci.CurrentRow.Cells[3].Value.ToString();
                comboSınıf.Text = gridOgranci.CurrentRow.Cells[4].Value.ToString();
                comboCinsiyet.Text = gridOgranci.CurrentRow.Cells[5].Value.ToString();
                txtTelefon.Text = gridOgranci.CurrentRow.Cells[6].Value.ToString();
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            try
            {
                if (gridOgranci.CurrentRow == null) return;
                if (baglanti.State != ConnectionState.Open) baglanti.Open();

                string sorgu = "DELETE FROM ogrenciler WHERE ogrenci_id=@id";
                SqlCommand komut = new SqlCommand(sorgu, baglanti);
                komut.Parameters.AddWithValue("@id", Convert.ToInt32(gridOgranci.CurrentRow.Cells[0].Value));

                komut.ExecuteNonQuery();
                MessageBox.Show("Öğrenci silindi.", "Bilgi");
                OgrenciListele();
                Temizle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Silme hatası: " + ex.Message);
            }
            finally
            {
                baglanti.Close();
            }
        }

        private void Öğrenci_İşlemleri_Load_1(object sender, EventArgs e)
        {
            OgrenciListele();


            comboCinsiyet.Items.AddRange(new string[] { "Kız", "Erkek" });
            comboSınıf.Items.AddRange(new string[] { "9/A", "9/B", "9/C", "9/D", "9/E", "10/A", "10/B", "10/C", "10/D", "10/E", "11/A", "11/B", "11/C", "11/D", "11/E", "12/A", "12/B", "12/C", "12/D", "12/E" });
        }

        private void btnGüncelle_Click_1(object sender, EventArgs e)
        {
            try
            {
                if (gridOgranci.CurrentRow == null) return;
                if (baglanti.State != ConnectionState.Open) baglanti.Open();

                string sorgu = "UPDATE ogrenciler SET okul_no=@p1, ad=@p2, soyad=@p3, sinif=@p4, cinsiyet=@p5, telefon=@p6 WHERE ogrenci_id=@id";
                SqlCommand komut = new SqlCommand(sorgu, baglanti);


                komut.Parameters.AddWithValue("@id", Convert.ToInt32(gridOgranci.CurrentRow.Cells[0].Value));
                komut.Parameters.AddWithValue("@p1", txtOkulNo.Text);
                komut.Parameters.AddWithValue("@p2", txtAd.Text);
                komut.Parameters.AddWithValue("@p3", txtSoyad.Text);
                komut.Parameters.AddWithValue("@p4", comboSınıf.Text);
                komut.Parameters.AddWithValue("@p5", comboCinsiyet.Text);
                komut.Parameters.AddWithValue("@p6", txtTelefon.Text);

                komut.ExecuteNonQuery();
                MessageBox.Show("Öğrenci bilgileri güncellendi.", "Bilgi");
                OgrenciListele();
                Temizle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Güncelleme hatası: " + ex.Message);
            }
            finally
            {
                baglanti.Close();
            }
        }
    }
}
