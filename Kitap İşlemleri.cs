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
    public partial class Kitap_İşlemleri : Form
    {
        public Kitap_İşlemleri()
        {
            InitializeComponent();
        }

        SqlConnection baglanti = new SqlConnection(@"Data Source=.\SQLEXPRESS;Initial Catalog=DBKutuphane;Integrated Security=True");

        
        private void Kitap_İşlemleri_Load(object sender, EventArgs e)
        {
            KitapTurYukle();
            KitapListele();  
        }

        
        public void KitapTurYukle()
        {
            try
            {
                if (baglanti.State != ConnectionState.Open) baglanti.Open();

                string komutSatiri = "SELECT * FROM kitap_turleri";
                SqlDataAdapter dataAdapter = new SqlDataAdapter(komutSatiri, baglanti);
                DataTable dataTable = new DataTable();
                dataAdapter.Fill(dataTable);

                comboTür.DataSource = dataTable;
                comboTür.ValueMember = "tur_id";     
                comboTür.DisplayMember = "tur_adi";  
            }
            catch (Exception ex)
            {
                MessageBox.Show("Türler yüklenirken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                baglanti.Close();
            }
        }

       
        public void KitapListele()
        {
            try
            {
                if (baglanti.State != ConnectionState.Open) baglanti.Open();

               
                string komutSatiri = "SELECT k.kitap_id, k.kitap_adi, t.tur_adi, k.yazar, k.yayinevi, k.sayfa_sayisi FROM kitaplar k INNER JOIN kitap_turleri t ON k.tur_id = t.tur_id";

                SqlDataAdapter dataAdapter = new SqlDataAdapter(komutSatiri, baglanti);
                DataTable dataTable = new DataTable();
                dataAdapter.Fill(dataTable);

                gridKitapİşlemleri.DataSource = dataTable; 
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kitaplar listelenirken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                baglanti.Close();
            }
        }

        
        public void Temizle()
        {
            txtKitapAdı.Clear();
            txtYazar.Clear();
            txtYayınEvi.Clear();
            txtSayfaSuffix(); 
            txtSayfaSayısı.Clear();
            if (comboTür.Items.Count > 0) comboTür.SelectedIndex = 0;
        }


        private void btnKaydet_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtKitapAdı.Text.Trim() == "" || comboTür.SelectedValue == null)
                {
                    MessageBox.Show("Lütfen gerekli alanları doldurunuz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (baglanti.State != ConnectionState.Open) baglanti.Open();

                string sorgu = "INSERT INTO kitaplar (tur_id, kitap_adi, yazar, yayinevi, sayfa_sayisi) VALUES (@tur_id, @kitap_adi, @yazar, @yayinevi, @sayfa_sayisi)";
                SqlCommand komut = new SqlCommand(sorgu, baglanti);

                komut.Parameters.AddWithValue("@tur_id", Convert.ToInt32(comboTür.SelectedValue));
                komut.Parameters.AddWithValue("@kitap_adi", txtKitapAdı.Text);
                komut.Parameters.AddWithValue("@yazar", txtYazar.Text);
                komut.Parameters.AddWithValue("@yayinevi", txtYayınEvi.Text);
                komut.Parameters.AddWithValue("@sayfa_sayisi", string.IsNullOrEmpty(txtSayfaSayısı.Text) ? 0 : Convert.ToInt32(txtSayfaSayısı.Text));

                komut.ExecuteNonQuery();
                MessageBox.Show("Kitap başarıyla kaydedildi.", "Mesaj", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);

                KitapListele();
                Temizle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kaydedilirken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                baglanti.Close();
            }
        }

        
        
      
        

       
       

        
        private void gridKitapİşlemleri_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (gridKitapİşlemleri.CurrentRow != null)
            {
                txtKitapAdı.Text = gridKitapİşlemleri.CurrentRow.Cells[1].Value.ToString();
                comboTür.Text = gridKitapİşlemleri.CurrentRow.Cells[2].Value.ToString();
                txtYazar.Text = gridKitapİşlemleri.CurrentRow.Cells[3].Value.ToString();
                txtYayınEvi.Text = gridKitapİşlemleri.CurrentRow.Cells[4].Value.ToString();
                txtSayfaSayısı.Text = gridKitapİşlemleri.CurrentRow.Cells[5].Value.ToString();
            }
        }

        
        private void txtSayfaSuffix() { }

        private void gridKitapİşlemleri_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
           
            
             
                if (gridKitapİşlemleri.CurrentRow != null)
                {
                    
                    txtKitapAdı.Text = gridKitapİşlemleri.CurrentRow.Cells[1].Value.ToString();
                    comboTür.Text = gridKitapİşlemleri.CurrentRow.Cells[2].Value.ToString();
                    txtYazar.Text = gridKitapİşlemleri.CurrentRow.Cells[3].Value.ToString();
                    txtYayınEvi.Text = gridKitapİşlemleri.CurrentRow.Cells[4].Value.ToString();
                    txtSayfaSayısı.Text = gridKitapİşlemleri.CurrentRow.Cells[5].Value.ToString();
                }
            
        }

        private void btnGüncelle_Click(object sender, EventArgs e)
        {
            try
            {
                if (gridKitapİşlemleri.CurrentRow == null) return;

                if (baglanti.State != ConnectionState.Open) baglanti.Open();

               
                string sorgu = "UPDATE kitaplar SET tur_id=@tur_id, kitap_adi=@kitap_adi, yazar=@yazar, yayinevi=@yayinevi, sayfa_sayisi=@sayfa_sayisi WHERE kitap_id=@kitap_id";
                SqlCommand komut = new SqlCommand(sorgu, baglanti);

                komut.Parameters.AddWithValue("@kitap_id", Convert.ToInt32(gridKitapİşlemleri.CurrentRow.Cells[0].Value));
                komut.Parameters.AddWithValue("@tur_id", Convert.ToInt32(comboTür.SelectedValue));
                komut.Parameters.AddWithValue("@kitap_adi", txtKitapAdı.Text);
                komut.Parameters.AddWithValue("@yazar", txtYazar.Text);
                komut.Parameters.AddWithValue("@yayinevi", txtYayınEvi.Text);
                komut.Parameters.AddWithValue("@sayfa_sayisi", string.IsNullOrEmpty(txtSayfaSayısı.Text) ? 0 : Convert.ToInt32(txtSayfaSayısı.Text));

                komut.ExecuteNonQuery();
                MessageBox.Show("Kitap başarıyla güncellendi.", "Mesaj", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);

                KitapListele(); 
                Temizle();      
            }
            catch (Exception ex)
            {
                MessageBox.Show("Güncellenirken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                baglanti.Close();
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            try
            {
              
                if (gridKitapİşlemleri.CurrentRow == null) return;

                if (baglanti.State != ConnectionState.Open) baglanti.Open();

           
                string sorgu = "DELETE FROM kitaplar WHERE kitap_id = @kitap_id";
                SqlCommand komut = new SqlCommand(sorgu, baglanti);

               
                komut.Parameters.AddWithValue("@kitap_id", Convert.ToInt32(gridKitapİşlemleri.CurrentRow.Cells[0].Value));

                komut.ExecuteNonQuery();
                MessageBox.Show("Kitap başarıyla silindi.", "Mesaj", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);

                KitapListele(); 
                Temizle();      
            }
            catch (Exception ex)
            {
                MessageBox.Show("Silinirken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                baglanti.Close();
            }
        }

        private void textKitapAdı_TextChanged_1(object sender, EventArgs e)
        {
            try
            {
            
                if (textKitapAdı.Text.Trim() == "")
                {
                    KitapListele();
                    return;
                }

                if (baglanti.State != ConnectionState.Open)
                    baglanti.Open();

                
                string komutSatiri = "SELECT k.kitap_id, k.kitap_adi, t.tur_adi, k.yazar, k.yayinevi, k.sayfa_sayisi " +
                                     "FROM kitaplar k INNER JOIN kitap_turleri t ON k.tur_id = t.tur_id " +
                                     "WHERE k.kitap_adi LIKE @aranan";

                SqlDataAdapter dataAdapter = new SqlDataAdapter(komutSatiri, baglanti);

                
                dataAdapter.SelectCommand.Parameters.AddWithValue("@aranan", "%" + textKitapAdı.Text + "%");

                DataTable dataTable = new DataTable();
                dataAdapter.Fill(dataTable);

             
                gridKitapİşlemleri.DataSource = dataTable;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Canlı arama yapılırken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                baglanti.Close();
            }
        }
    }
    }
