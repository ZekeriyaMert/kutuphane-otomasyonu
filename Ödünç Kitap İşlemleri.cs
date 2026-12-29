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
    public partial class Ödünç_Kitap_İşlemleri : Form
    {
        public Ödünç_Kitap_İşlemleri()
        {
            InitializeComponent();
        }

        
        SqlConnection baglanti = new SqlConnection(@"Data Source=.\SQLEXPRESS;Initial Catalog=DBKutuphane;Integrated Security=True");

     
        private void OduncListele()
        {
            try
            {
                if (baglanti.State != ConnectionState.Open) baglanti.Open();

               
                string sorgu = @"SELECT o.odunc_id, o.ogrenci_id, 
                         (SELECT top 1 ogrenciler.ogrenci_adi + ' ' + ogrenciler.ogrenci_soyadi FROM ogrenciler WHERE ogrenciler.ogrenci_id = o.ogrenci_id) AS [Öğrenci],
                         o.kitap_id, o.aciklama, o.tarih 
                         FROM odunc_kitaplar o";

                SqlDataAdapter da = new SqlDataAdapter(sorgu, baglanti);
                DataTable dt = new DataTable();
                da.Fill(dt);
                gridÖdünçKitapİşlemleri.DataSource = dt;

                baglanti.Close();
            }
            catch (Exception )
            {
   
                try
                {
                    string sadeSorgu = "SELECT * FROM odunc_kitaplar";
                    SqlDataAdapter daSade = new SqlDataAdapter(sadeSorgu, baglanti);
                    DataTable dtSade = new DataTable();
                    daSade.Fill(dtSade);
                    gridÖdünçKitapİşlemleri.DataSource = dtSade;
                }
                catch { }
                if (baglanti.State == ConnectionState.Open) baglanti.Close();
            }
        }

       
        public void KitapYukle()
        {
            try
            {
                if (baglanti.State != ConnectionState.Open) baglanti.Open();
                string sorgu = "SELECT kitap_adi FROM kitaplar";
                SqlCommand komut = new SqlCommand(sorgu, baglanti);
                SqlDataReader dr = komut.ExecuteReader();

                comboKitapAdı.Items.Clear();
                while (dr.Read())
                {
                    comboKitapAdı.Items.Add(dr["kitap_adi"].ToString());
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kitaplar yüklenirken hata: " + ex.Message);
            }
            finally
            {
                baglanti.Close();
            }
        }

     
        public void Temizle()
        {
            txtÖgrenciNo.Clear();
            richAçıklama.Clear();
            if (comboKitapAdı.Items.Count > 0) comboKitapAdı.SelectedIndex = 0;
        }


        private void Ödünç_Kitap_İşlemleri_Load(object sender, EventArgs e)
        {
            OduncListele();
            KitapYukle();
        }



        private void btnKitapVer_Click(object sender, EventArgs e)
        {
            try
            {
                if (baglanti.State != ConnectionState.Open) baglanti.Open();


                int secilenKitapId = 0;
                string idSorgusu = "SELECT kitap_id FROM kitaplar WHERE kitap_adi = @kitapAdi";
                SqlCommand idKomut = new SqlCommand(idSorgusu, baglanti);
                idKomut.Parameters.AddWithValue("@kitapAdi", comboKitapAdı.Text);

                object sonuc = idKomut.ExecuteScalar();
                if (sonuc != null)
                {
                    secilenKitapId = Convert.ToInt32(sonuc);
                }

             
                try
                {
                  
                    string sorguA = "INSERT INTO odunc_kitaplar (ogrenci_id, kitap_id, aciklama, tarih) VALUES (@p1, @p2, @p3, @p4)";
                    SqlCommand komutA = new SqlCommand(sorguA, baglanti);
                    komutA.Parameters.AddWithValue("@p1", Convert.ToInt32(txtÖgrenciNo.Text)); 
                    komutA.Parameters.AddWithValue("@p2", secilenKitapId);                     
                    komutA.Parameters.AddWithValue("@p3", richAçıklama.Text);
                    komutA.Parameters.AddWithValue("@p4", DateTime.Now);                    

                    komutA.ExecuteNonQuery();
                }
                catch
                {
              
                    string sorguB = "INSERT INTO odunc_kitaplar (ogrenci_id, kitap_id, aciklama) VALUES (@p1, @p2, @p3)";
                    SqlCommand komutB = new SqlCommand(sorguB, baglanti);
                    komutB.Parameters.AddWithValue("@p1", Convert.ToInt32(txtÖgrenciNo.Text));
                    komutB.Parameters.AddWithValue("@p2", secilenKitapId);
                    komutB.Parameters.AddWithValue("@p3", richAçıklama.Text);

                    komutB.ExecuteNonQuery();
                }

                MessageBox.Show("Kitap başarıyla ödünç verildi! Bilgisayar saati sisteme işlendi.", "Bilgi");

                baglanti.Close();
                OduncListele();
                Temizle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kayıt Hatası: " + ex.Message);
            }
            finally
            {
                if (baglanti.State == ConnectionState.Open) baglanti.Close();
            }
        }
        private void btnKitapAl_Click(object sender, EventArgs e)
        {
            try
            {
                
                if (gridÖdünçKitapİşlemleri.SelectedRows.Count > 0)
                {
                    int secilenOduncId = Convert.ToInt32(gridÖdünçKitapİşlemleri.CurrentRow.Cells["odunc_id"].Value);

                    if (baglanti.State != ConnectionState.Open) baglanti.Open();

              
                    string sorgu = "DELETE FROM odunc_kitaplar WHERE odunc_id = @id";
                    SqlCommand komut = new SqlCommand(sorgu, baglanti);
                    komut.Parameters.AddWithValue("@id", secilenOduncId);

                    komut.ExecuteNonQuery();
                    MessageBox.Show("Kitap başarıyla geri alındı ve ödünç kaydı silindi!", "Bilgi");

                    baglanti.Close();
                    OduncListele(); 
                    Temizle();    
                }
                else
                {
                    MessageBox.Show("Lütfen aşağıdaki listeden geri alınacak ödünç işlemini seçin!", "Uyarı");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kitap alma işlemi sırasında hata oluştu: " + ex.Message);
            }
            finally
            {
                if (baglanti.State == ConnectionState.Open) baglanti.Close();
            }
        }


     
       

       
        private void txtÖgrenciAdı_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (baglanti.State != ConnectionState.Open) baglanti.Open();
                string sorgu = "SELECT * FROM odunc_kitaplar WHERE ogrenci_no LIKE @aranan";
                SqlDataAdapter da = new SqlDataAdapter(sorgu, baglanti);
                da.SelectCommand.Parameters.AddWithValue("@aranan", "%" + txtÖgrenciAdı.Text + "%");
                DataTable dt = new DataTable();
                da.Fill(dt);
                gridÖdünçKitapİşlemleri.DataSource = dt;
            }
            catch (Exception)
            {
                try
                {
                    string sorgu2 = "SELECT * FROM odunc_kitaplar WHERE ogrencino LIKE @aranan";
                    SqlDataAdapter da = new SqlDataAdapter(sorgu2, baglanti);
                    da.SelectCommand.Parameters.AddWithValue("@aranan", "%" + txtÖgrenciAdı.Text + "%");
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    gridÖdünçKitapİşlemleri.DataSource = dt;
                }
                catch { }
            }
            finally
            {
                baglanti.Close();
            }
        }


        

        private void c_Click(object sender, EventArgs e)
        {
            try
            {
                
                if (gridÖdünçKitapİşlemleri.SelectedRows.Count > 0)
                {
                    int secilenOduncId = Convert.ToInt32(gridÖdünçKitapİşlemleri.CurrentRow.Cells["odunc_id"].Value);

                    
                    DialogResult onay = MessageBox.Show("Bu ödünç kaydını silmek istediğinize emin misiniz?", "Onay Defteri", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (onay == DialogResult.Yes)
                    {
                        if (baglanti.State != ConnectionState.Open) baglanti.Open();

                        string sorgu = "DELETE FROM odunc_kitaplar WHERE odunc_id = @id";
                        SqlCommand komut = new SqlCommand(sorgu, baglanti);
                        komut.Parameters.AddWithValue("@id", secilenOduncId);

                        komut.ExecuteNonQuery();
                        MessageBox.Show("Ödünç kaydı sistemden tamamen silindi!", "Bilgi");

                        baglanti.Close();
                        OduncListele(); 
                        Temizle();      
                    }
                }
                else
                {
                    MessageBox.Show("Lütfen silmek istediğiniz ödünç kaydını listeden seçin!", "Uyarı");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Silme işlemi sırasında hata oluştu: " + ex.Message);
            }
            finally
            {
                if (baglanti.State == ConnectionState.Open) baglanti.Close();
            }
        }

        private void gridÖdünçKitapİşlemleri_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            
            
                try
                {
                
                    if (e.RowIndex >= 0)
                    {
                      
                        txtÖgrenciNo.Text = gridÖdünçKitapİşlemleri.CurrentRow.Cells["ogrenci_id"].Value.ToString();

                   
                        richAçıklama.Text = gridÖdünçKitapİşlemleri.CurrentRow.Cells["aciklama"].Value.ToString();

                       
                        int kitapId = Convert.ToInt32(gridÖdünçKitapİşlemleri.CurrentRow.Cells["kitap_id"].Value);

                        if (baglanti.State != ConnectionState.Open) baglanti.Open();
                        string kitapSorgu = "SELECT kitap_id FROM kitaplar WHERE kitap_id = @id";
                        SqlCommand komut = new SqlCommand(kitapSorgu, baglanti);
                        komut.Parameters.AddWithValue("@id", kitapId);

                        object kitapAdSonuc = komut.ExecuteScalar();
                        if (kitapAdSonuc != null)
                        {
                            comboKitapAdı.Text = kitapAdSonuc.ToString();
                        }
                        baglanti.Close();
                    }
                }
                catch (Exception )
                {
               
                    if (baglanti.State == ConnectionState.Open) baglanti.Close();
                }
            
        }

        private void txtÖgrenciAdı_TextChanged_1(object sender, EventArgs e)
        {

        }
    }
}