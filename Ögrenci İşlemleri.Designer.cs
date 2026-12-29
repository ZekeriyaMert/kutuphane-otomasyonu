
namespace Kütüphane
{
    partial class Öğrenci_İşlemleri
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
            this.gridOgranci = new System.Windows.Forms.DataGridView();
            this.grpBoxİşlemler = new System.Windows.Forms.GroupBox();
            this.btnGüncelle = new System.Windows.Forms.Button();
            this.btnSil = new System.Windows.Forms.Button();
            this.btnKaydett = new System.Windows.Forms.Button();
            this.grpBoxArama = new System.Windows.Forms.GroupBox();
            this.lblÖgrenciAdı = new System.Windows.Forms.Label();
            this.txtÖgrenciAdı = new System.Windows.Forms.TextBox();
            this.grpBoxBilgiGirisi = new System.Windows.Forms.GroupBox();
            this.txtTelefon = new System.Windows.Forms.TextBox();
            this.lblTelefon = new System.Windows.Forms.Label();
            this.lblCinsiyet = new System.Windows.Forms.Label();
            this.lblSınıf = new System.Windows.Forms.Label();
            this.comboCinsiyet = new System.Windows.Forms.ComboBox();
            this.comboSınıf = new System.Windows.Forms.ComboBox();
            this.lblSoyad = new System.Windows.Forms.Label();
            this.lblAd = new System.Windows.Forms.Label();
            this.lblOkulNo = new System.Windows.Forms.Label();
            this.txtSoyad = new System.Windows.Forms.TextBox();
            this.txtAd = new System.Windows.Forms.TextBox();
            this.txtOkulNo = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.gridOgranci)).BeginInit();
            this.grpBoxİşlemler.SuspendLayout();
            this.grpBoxArama.SuspendLayout();
            this.grpBoxBilgiGirisi.SuspendLayout();
            this.SuspendLayout();
            // 
            // gridOgranci
            // 
            this.gridOgranci.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridOgranci.Location = new System.Drawing.Point(13, 242);
            this.gridOgranci.Margin = new System.Windows.Forms.Padding(4);
            this.gridOgranci.Name = "gridOgranci";
            this.gridOgranci.RowHeadersWidth = 51;
            this.gridOgranci.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridOgranci.Size = new System.Drawing.Size(761, 185);
            this.gridOgranci.TabIndex = 11;
            this.gridOgranci.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.gridOgranci_CellClick_1);
            // 
            // grpBoxİşlemler
            // 
            this.grpBoxİşlemler.Controls.Add(this.btnGüncelle);
            this.grpBoxİşlemler.Controls.Add(this.btnSil);
            this.grpBoxİşlemler.Controls.Add(this.btnKaydett);
            this.grpBoxİşlemler.Location = new System.Drawing.Point(307, 127);
            this.grpBoxİşlemler.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.grpBoxİşlemler.Name = "grpBoxİşlemler";
            this.grpBoxİşlemler.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.grpBoxİşlemler.Size = new System.Drawing.Size(476, 100);
            this.grpBoxİşlemler.TabIndex = 10;
            this.grpBoxİşlemler.TabStop = false;
            this.grpBoxİşlemler.Text = "İşlemler";
            // 
            // btnGüncelle
            // 
            this.btnGüncelle.Image = global::Kütüphane.Properties.Resources.repeat_update_refresh_reload_sync_icon_225556;
            this.btnGüncelle.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnGüncelle.Location = new System.Drawing.Point(320, 22);
            this.btnGüncelle.Margin = new System.Windows.Forms.Padding(4);
            this.btnGüncelle.Name = "btnGüncelle";
            this.btnGüncelle.Size = new System.Drawing.Size(127, 65);
            this.btnGüncelle.TabIndex = 2;
            this.btnGüncelle.Text = "Güncelle";
            this.btnGüncelle.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnGüncelle.UseVisualStyleBackColor = true;
            this.btnGüncelle.Click += new System.EventHandler(this.btnGüncelle_Click_1);
            // 
            // btnSil
            // 
            this.btnSil.Image = global::Kütüphane.Properties.Resources.vcsconflicting_93497;
            this.btnSil.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSil.Location = new System.Drawing.Point(179, 22);
            this.btnSil.Margin = new System.Windows.Forms.Padding(4);
            this.btnSil.Name = "btnSil";
            this.btnSil.Size = new System.Drawing.Size(109, 65);
            this.btnSil.TabIndex = 1;
            this.btnSil.Text = "Sil";
            this.btnSil.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnSil.UseVisualStyleBackColor = true;
            this.btnSil.Click += new System.EventHandler(this.btnSil_Click);
            // 
            // btnKaydett
            // 
            this.btnKaydett.Image = global::Kütüphane.Properties.Resources.Save_Icon_icon_icons_com_69139;
            this.btnKaydett.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnKaydett.Location = new System.Drawing.Point(26, 23);
            this.btnKaydett.Margin = new System.Windows.Forms.Padding(4);
            this.btnKaydett.Name = "btnKaydett";
            this.btnKaydett.Size = new System.Drawing.Size(113, 65);
            this.btnKaydett.TabIndex = 0;
            this.btnKaydett.Text = "Kaydet";
            this.btnKaydett.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnKaydett.UseVisualStyleBackColor = true;
            this.btnKaydett.Click += new System.EventHandler(this.btnKaydett_Click);
            // 
            // grpBoxArama
            // 
            this.grpBoxArama.Controls.Add(this.lblÖgrenciAdı);
            this.grpBoxArama.Controls.Add(this.txtÖgrenciAdı);
            this.grpBoxArama.Location = new System.Drawing.Point(18, 127);
            this.grpBoxArama.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.grpBoxArama.Name = "grpBoxArama";
            this.grpBoxArama.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.grpBoxArama.Size = new System.Drawing.Size(244, 100);
            this.grpBoxArama.TabIndex = 9;
            this.grpBoxArama.TabStop = false;
            this.grpBoxArama.Text = "Arama";
            // 
            // lblÖgrenciAdı
            // 
            this.lblÖgrenciAdı.AutoSize = true;
            this.lblÖgrenciAdı.Location = new System.Drawing.Point(19, 47);
            this.lblÖgrenciAdı.Name = "lblÖgrenciAdı";
            this.lblÖgrenciAdı.Size = new System.Drawing.Size(86, 17);
            this.lblÖgrenciAdı.TabIndex = 1;
            this.lblÖgrenciAdı.Text = "Ögrenci Adı:";
            // 
            // txtÖgrenciAdı
            // 
            this.txtÖgrenciAdı.Location = new System.Drawing.Point(131, 44);
            this.txtÖgrenciAdı.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtÖgrenciAdı.Name = "txtÖgrenciAdı";
            this.txtÖgrenciAdı.Size = new System.Drawing.Size(100, 22);
            this.txtÖgrenciAdı.TabIndex = 0;
            this.txtÖgrenciAdı.TextChanged += new System.EventHandler(this.txtÖgrenciAdı_TextChanged_1);
            // 
            // grpBoxBilgiGirisi
            // 
            this.grpBoxBilgiGirisi.Controls.Add(this.txtTelefon);
            this.grpBoxBilgiGirisi.Controls.Add(this.lblTelefon);
            this.grpBoxBilgiGirisi.Controls.Add(this.lblCinsiyet);
            this.grpBoxBilgiGirisi.Controls.Add(this.lblSınıf);
            this.grpBoxBilgiGirisi.Controls.Add(this.comboCinsiyet);
            this.grpBoxBilgiGirisi.Controls.Add(this.comboSınıf);
            this.grpBoxBilgiGirisi.Controls.Add(this.lblSoyad);
            this.grpBoxBilgiGirisi.Controls.Add(this.lblAd);
            this.grpBoxBilgiGirisi.Controls.Add(this.lblOkulNo);
            this.grpBoxBilgiGirisi.Controls.Add(this.txtSoyad);
            this.grpBoxBilgiGirisi.Controls.Add(this.txtAd);
            this.grpBoxBilgiGirisi.Controls.Add(this.txtOkulNo);
            this.grpBoxBilgiGirisi.Location = new System.Drawing.Point(18, 22);
            this.grpBoxBilgiGirisi.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.grpBoxBilgiGirisi.Name = "grpBoxBilgiGirisi";
            this.grpBoxBilgiGirisi.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.grpBoxBilgiGirisi.Size = new System.Drawing.Size(765, 100);
            this.grpBoxBilgiGirisi.TabIndex = 8;
            this.grpBoxBilgiGirisi.TabStop = false;
            this.grpBoxBilgiGirisi.Text = "Bilgi Girişi";
            this.grpBoxBilgiGirisi.Enter += new System.EventHandler(this.grpBoxBilgiGirisi_Enter);
            // 
            // txtTelefon
            // 
            this.txtTelefon.Location = new System.Drawing.Point(596, 71);
            this.txtTelefon.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtTelefon.Name = "txtTelefon";
            this.txtTelefon.Size = new System.Drawing.Size(100, 22);
            this.txtTelefon.TabIndex = 10;
            // 
            // lblTelefon
            // 
            this.lblTelefon.AutoSize = true;
            this.lblTelefon.Location = new System.Drawing.Point(527, 78);
            this.lblTelefon.Name = "lblTelefon";
            this.lblTelefon.Size = new System.Drawing.Size(60, 17);
            this.lblTelefon.TabIndex = 9;
            this.lblTelefon.Text = "Telefon:";
            // 
            // lblCinsiyet
            // 
            this.lblCinsiyet.AutoSize = true;
            this.lblCinsiyet.Location = new System.Drawing.Point(211, 68);
            this.lblCinsiyet.Name = "lblCinsiyet";
            this.lblCinsiyet.Size = new System.Drawing.Size(61, 17);
            this.lblCinsiyet.TabIndex = 8;
            this.lblCinsiyet.Text = "Cinsiyet:";
            // 
            // lblSınıf
            // 
            this.lblSınıf.AutoSize = true;
            this.lblSınıf.Location = new System.Drawing.Point(29, 68);
            this.lblSınıf.Name = "lblSınıf";
            this.lblSınıf.Size = new System.Drawing.Size(39, 17);
            this.lblSınıf.TabIndex = 7;
            this.lblSınıf.Text = "Sınıf:";
            // 
            // comboCinsiyet
            // 
            this.comboCinsiyet.FormattingEnabled = true;
            this.comboCinsiyet.Location = new System.Drawing.Point(289, 62);
            this.comboCinsiyet.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.comboCinsiyet.Name = "comboCinsiyet";
            this.comboCinsiyet.Size = new System.Drawing.Size(100, 24);
            this.comboCinsiyet.TabIndex = 6;
            // 
            // comboSınıf
            // 
            this.comboSınıf.FormattingEnabled = true;
            this.comboSınıf.Items.AddRange(new object[] {
            ""});
            this.comboSınıf.Location = new System.Drawing.Point(80, 62);
            this.comboSınıf.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.comboSınıf.Name = "comboSınıf";
            this.comboSınıf.Size = new System.Drawing.Size(100, 24);
            this.comboSınıf.TabIndex = 1;
            // 
            // lblSoyad
            // 
            this.lblSoyad.AutoSize = true;
            this.lblSoyad.Location = new System.Drawing.Point(524, 38);
            this.lblSoyad.Name = "lblSoyad";
            this.lblSoyad.Size = new System.Drawing.Size(52, 17);
            this.lblSoyad.TabIndex = 5;
            this.lblSoyad.Text = "Soyad:";
            // 
            // lblAd
            // 
            this.lblAd.AutoSize = true;
            this.lblAd.Location = new System.Drawing.Point(243, 34);
            this.lblAd.Name = "lblAd";
            this.lblAd.Size = new System.Drawing.Size(29, 17);
            this.lblAd.TabIndex = 4;
            this.lblAd.Text = "Ad:";
            // 
            // lblOkulNo
            // 
            this.lblOkulNo.AutoSize = true;
            this.lblOkulNo.Location = new System.Drawing.Point(5, 38);
            this.lblOkulNo.Name = "lblOkulNo";
            this.lblOkulNo.Size = new System.Drawing.Size(63, 17);
            this.lblOkulNo.TabIndex = 3;
            this.lblOkulNo.Text = "Okul No:";
            // 
            // txtSoyad
            // 
            this.txtSoyad.Location = new System.Drawing.Point(596, 33);
            this.txtSoyad.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtSoyad.Name = "txtSoyad";
            this.txtSoyad.Size = new System.Drawing.Size(100, 22);
            this.txtSoyad.TabIndex = 2;
            // 
            // txtAd
            // 
            this.txtAd.Location = new System.Drawing.Point(289, 32);
            this.txtAd.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtAd.Name = "txtAd";
            this.txtAd.Size = new System.Drawing.Size(100, 22);
            this.txtAd.TabIndex = 1;
            // 
            // txtOkulNo
            // 
            this.txtOkulNo.Location = new System.Drawing.Point(80, 32);
            this.txtOkulNo.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtOkulNo.Name = "txtOkulNo";
            this.txtOkulNo.Size = new System.Drawing.Size(100, 22);
            this.txtOkulNo.TabIndex = 0;
            // 
            // Öğrenci_İşlemleri
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.gridOgranci);
            this.Controls.Add(this.grpBoxİşlemler);
            this.Controls.Add(this.grpBoxArama);
            this.Controls.Add(this.grpBoxBilgiGirisi);
            this.Name = "Öğrenci_İşlemleri";
            this.Text = "Ögrenci_İşlemleri";
            this.Load += new System.EventHandler(this.Öğrenci_İşlemleri_Load_1);
            ((System.ComponentModel.ISupportInitialize)(this.gridOgranci)).EndInit();
            this.grpBoxİşlemler.ResumeLayout(false);
            this.grpBoxArama.ResumeLayout(false);
            this.grpBoxArama.PerformLayout();
            this.grpBoxBilgiGirisi.ResumeLayout(false);
            this.grpBoxBilgiGirisi.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView gridOgranci;
        private System.Windows.Forms.GroupBox grpBoxİşlemler;
        private System.Windows.Forms.Button btnGüncelle;
        private System.Windows.Forms.Button btnSil;
        private System.Windows.Forms.Button btnKaydett;
        private System.Windows.Forms.GroupBox grpBoxArama;
        private System.Windows.Forms.Label lblÖgrenciAdı;
        private System.Windows.Forms.TextBox txtÖgrenciAdı;
        private System.Windows.Forms.GroupBox grpBoxBilgiGirisi;
        private System.Windows.Forms.TextBox txtTelefon;
        private System.Windows.Forms.Label lblTelefon;
        private System.Windows.Forms.Label lblCinsiyet;
        private System.Windows.Forms.Label lblSınıf;
        private System.Windows.Forms.ComboBox comboCinsiyet;
        private System.Windows.Forms.ComboBox comboSınıf;
        private System.Windows.Forms.Label lblSoyad;
        private System.Windows.Forms.Label lblAd;
        private System.Windows.Forms.Label lblOkulNo;
        private System.Windows.Forms.TextBox txtSoyad;
        private System.Windows.Forms.TextBox txtAd;
        private System.Windows.Forms.TextBox txtOkulNo;
    }
}