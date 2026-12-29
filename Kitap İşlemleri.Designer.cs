
namespace Kütüphane
{
    partial class Kitap_İşlemleri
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
            this.gridKitapİşlemleri = new System.Windows.Forms.DataGridView();
            this.grpBoxİşlemler = new System.Windows.Forms.GroupBox();
            this.btnGüncelle = new System.Windows.Forms.Button();
            this.btnSil = new System.Windows.Forms.Button();
            this.btnKaydet = new System.Windows.Forms.Button();
            this.grpBoxArama = new System.Windows.Forms.GroupBox();
            this.labelKitapAdı = new System.Windows.Forms.Label();
            this.textKitapAdı = new System.Windows.Forms.TextBox();
            this.grpBoxBilgiGirisi = new System.Windows.Forms.GroupBox();
            this.comboTür = new System.Windows.Forms.ComboBox();
            this.txtSayfaSayısı = new System.Windows.Forms.TextBox();
            this.lblTelefon = new System.Windows.Forms.Label();
            this.lblSayfaSayisi = new System.Windows.Forms.Label();
            this.lblTür = new System.Windows.Forms.Label();
            this.lblYatınEvi = new System.Windows.Forms.Label();
            this.lblYazar = new System.Windows.Forms.Label();
            this.lblKitapAdı = new System.Windows.Forms.Label();
            this.txtYayınEvi = new System.Windows.Forms.TextBox();
            this.txtYazar = new System.Windows.Forms.TextBox();
            this.txtKitapAdı = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.gridKitapİşlemleri)).BeginInit();
            this.grpBoxİşlemler.SuspendLayout();
            this.grpBoxArama.SuspendLayout();
            this.grpBoxBilgiGirisi.SuspendLayout();
            this.SuspendLayout();
            // 
            // gridKitapİşlemleri
            // 
            this.gridKitapİşlemleri.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridKitapİşlemleri.Location = new System.Drawing.Point(18, 239);
            this.gridKitapİşlemleri.Margin = new System.Windows.Forms.Padding(4);
            this.gridKitapİşlemleri.Name = "gridKitapİşlemleri";
            this.gridKitapİşlemleri.RowHeadersWidth = 51;
            this.gridKitapİşlemleri.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridKitapİşlemleri.Size = new System.Drawing.Size(797, 185);
            this.gridKitapİşlemleri.TabIndex = 7;
            this.gridKitapİşlemleri.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.gridKitapİşlemleri_CellContentClick);
            // 
            // grpBoxİşlemler
            // 
            this.grpBoxİşlemler.Controls.Add(this.btnGüncelle);
            this.grpBoxİşlemler.Controls.Add(this.btnSil);
            this.grpBoxİşlemler.Controls.Add(this.btnKaydet);
            this.grpBoxİşlemler.Location = new System.Drawing.Point(307, 133);
            this.grpBoxİşlemler.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.grpBoxİşlemler.Name = "grpBoxİşlemler";
            this.grpBoxİşlemler.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.grpBoxİşlemler.Size = new System.Drawing.Size(508, 100);
            this.grpBoxİşlemler.TabIndex = 6;
            this.grpBoxİşlemler.TabStop = false;
            this.grpBoxİşlemler.Text = "İşlemler";
            // 
            // btnGüncelle
            // 
            this.btnGüncelle.Image = global::Kütüphane.Properties.Resources.repeat_update_refresh_reload_sync_icon_225556;
            this.btnGüncelle.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnGüncelle.Location = new System.Drawing.Point(307, 34);
            this.btnGüncelle.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnGüncelle.Name = "btnGüncelle";
            this.btnGüncelle.Size = new System.Drawing.Size(140, 49);
            this.btnGüncelle.TabIndex = 2;
            this.btnGüncelle.Text = "Güncelle";
            this.btnGüncelle.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnGüncelle.UseVisualStyleBackColor = true;
            this.btnGüncelle.Click += new System.EventHandler(this.btnGüncelle_Click);
            // 
            // btnSil
            // 
            this.btnSil.Image = global::Kütüphane.Properties.Resources.vcsconflicting_93497;
            this.btnSil.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSil.Location = new System.Drawing.Point(173, 34);
            this.btnSil.Margin = new System.Windows.Forms.Padding(4);
            this.btnSil.Name = "btnSil";
            this.btnSil.Size = new System.Drawing.Size(111, 49);
            this.btnSil.TabIndex = 3;
            this.btnSil.Text = "Sil";
            this.btnSil.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnSil.Click += new System.EventHandler(this.btnSil_Click);
            // 
            // btnKaydet
            // 
            this.btnKaydet.Image = global::Kütüphane.Properties.Resources.Save_Icon_icon_icons_com_69139;
            this.btnKaydet.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnKaydet.Location = new System.Drawing.Point(5, 34);
            this.btnKaydet.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnKaydet.Name = "btnKaydet";
            this.btnKaydet.Size = new System.Drawing.Size(137, 49);
            this.btnKaydet.TabIndex = 0;
            this.btnKaydet.Text = "Kaydet";
            this.btnKaydet.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnKaydet.UseVisualStyleBackColor = true;
            this.btnKaydet.Click += new System.EventHandler(this.btnKaydet_Click);
            // 
            // grpBoxArama
            // 
            this.grpBoxArama.Controls.Add(this.labelKitapAdı);
            this.grpBoxArama.Controls.Add(this.textKitapAdı);
            this.grpBoxArama.Location = new System.Drawing.Point(18, 133);
            this.grpBoxArama.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.grpBoxArama.Name = "grpBoxArama";
            this.grpBoxArama.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.grpBoxArama.Size = new System.Drawing.Size(244, 100);
            this.grpBoxArama.TabIndex = 5;
            this.grpBoxArama.TabStop = false;
            this.grpBoxArama.Text = "Kitap Arama";
            // 
            // labelKitapAdı
            // 
            this.labelKitapAdı.AutoSize = true;
            this.labelKitapAdı.Location = new System.Drawing.Point(19, 47);
            this.labelKitapAdı.Name = "labelKitapAdı";
            this.labelKitapAdı.Size = new System.Drawing.Size(68, 17);
            this.labelKitapAdı.TabIndex = 1;
            this.labelKitapAdı.Text = "Kitap Adı:";
            // 
            // textKitapAdı
            // 
            this.textKitapAdı.Location = new System.Drawing.Point(131, 44);
            this.textKitapAdı.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textKitapAdı.Name = "textKitapAdı";
            this.textKitapAdı.Size = new System.Drawing.Size(100, 22);
            this.textKitapAdı.TabIndex = 0;
            this.textKitapAdı.TextChanged += new System.EventHandler(this.textKitapAdı_TextChanged_1);
            // 
            // grpBoxBilgiGirisi
            // 
            this.grpBoxBilgiGirisi.Controls.Add(this.comboTür);
            this.grpBoxBilgiGirisi.Controls.Add(this.txtSayfaSayısı);
            this.grpBoxBilgiGirisi.Controls.Add(this.lblTelefon);
            this.grpBoxBilgiGirisi.Controls.Add(this.lblSayfaSayisi);
            this.grpBoxBilgiGirisi.Controls.Add(this.lblTür);
            this.grpBoxBilgiGirisi.Controls.Add(this.lblYatınEvi);
            this.grpBoxBilgiGirisi.Controls.Add(this.lblYazar);
            this.grpBoxBilgiGirisi.Controls.Add(this.lblKitapAdı);
            this.grpBoxBilgiGirisi.Controls.Add(this.txtYayınEvi);
            this.grpBoxBilgiGirisi.Controls.Add(this.txtYazar);
            this.grpBoxBilgiGirisi.Controls.Add(this.txtKitapAdı);
            this.grpBoxBilgiGirisi.Location = new System.Drawing.Point(18, 27);
            this.grpBoxBilgiGirisi.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.grpBoxBilgiGirisi.Name = "grpBoxBilgiGirisi";
            this.grpBoxBilgiGirisi.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.grpBoxBilgiGirisi.Size = new System.Drawing.Size(797, 100);
            this.grpBoxBilgiGirisi.TabIndex = 4;
            this.grpBoxBilgiGirisi.TabStop = false;
            this.grpBoxBilgiGirisi.Text = "Bilgi Girişi";
            // 
            // comboTür
            // 
            this.comboTür.FormattingEnabled = true;
            this.comboTür.Location = new System.Drawing.Point(73, 65);
            this.comboTür.Name = "comboTür";
            this.comboTür.Size = new System.Drawing.Size(100, 24);
            this.comboTür.TabIndex = 11;
            // 
            // txtSayfaSayısı
            // 
            this.txtSayfaSayısı.Location = new System.Drawing.Point(313, 64);
            this.txtSayfaSayısı.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtSayfaSayısı.Name = "txtSayfaSayısı";
            this.txtSayfaSayısı.Size = new System.Drawing.Size(100, 22);
            this.txtSayfaSayısı.TabIndex = 10;
            // 
            // lblTelefon
            // 
            this.lblTelefon.AutoSize = true;
            this.lblTelefon.Location = new System.Drawing.Point(527, 78);
            this.lblTelefon.Name = "lblTelefon";
            this.lblTelefon.Size = new System.Drawing.Size(0, 17);
            this.lblTelefon.TabIndex = 9;
            // 
            // lblSayfaSayisi
            // 
            this.lblSayfaSayisi.AutoSize = true;
            this.lblSayfaSayisi.Location = new System.Drawing.Point(219, 71);
            this.lblSayfaSayisi.Name = "lblSayfaSayisi";
            this.lblSayfaSayisi.Size = new System.Drawing.Size(89, 17);
            this.lblSayfaSayisi.TabIndex = 8;
            this.lblSayfaSayisi.Text = "Sayfa Sayısı:";
            // 
            // lblTür
            // 
            this.lblTür.AutoSize = true;
            this.lblTür.Location = new System.Drawing.Point(29, 68);
            this.lblTür.Name = "lblTür";
            this.lblTür.Size = new System.Drawing.Size(38, 17);
            this.lblTür.TabIndex = 7;
            this.lblTür.Text = "Tür :";
            // 
            // lblYatınEvi
            // 
            this.lblYatınEvi.AutoSize = true;
            this.lblYatınEvi.Location = new System.Drawing.Point(515, 38);
            this.lblYatınEvi.Name = "lblYatınEvi";
            this.lblYatınEvi.Size = new System.Drawing.Size(74, 17);
            this.lblYatınEvi.TabIndex = 5;
            this.lblYatınEvi.Text = "Yayın Evi :";
            // 
            // lblYazar
            // 
            this.lblYazar.AutoSize = true;
            this.lblYazar.Location = new System.Drawing.Point(247, 37);
            this.lblYazar.Name = "lblYazar";
            this.lblYazar.Size = new System.Drawing.Size(49, 17);
            this.lblYazar.TabIndex = 4;
            this.lblYazar.Text = "Yazar:";
            // 
            // lblKitapAdı
            // 
            this.lblKitapAdı.AutoSize = true;
            this.lblKitapAdı.Location = new System.Drawing.Point(5, 38);
            this.lblKitapAdı.Name = "lblKitapAdı";
            this.lblKitapAdı.Size = new System.Drawing.Size(72, 17);
            this.lblKitapAdı.TabIndex = 3;
            this.lblKitapAdı.Text = "Kitap Adı :";
            // 
            // txtYayınEvi
            // 
            this.txtYayınEvi.Location = new System.Drawing.Point(596, 33);
            this.txtYayınEvi.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtYayınEvi.Name = "txtYayınEvi";
            this.txtYayınEvi.Size = new System.Drawing.Size(100, 22);
            this.txtYayınEvi.TabIndex = 2;
            // 
            // txtYazar
            // 
            this.txtYazar.Location = new System.Drawing.Point(313, 33);
            this.txtYazar.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtYazar.Name = "txtYazar";
            this.txtYazar.Size = new System.Drawing.Size(100, 22);
            this.txtYazar.TabIndex = 1;
            // 
            // txtKitapAdı
            // 
            this.txtKitapAdı.Location = new System.Drawing.Point(80, 32);
            this.txtKitapAdı.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtKitapAdı.Name = "txtKitapAdı";
            this.txtKitapAdı.Size = new System.Drawing.Size(100, 22);
            this.txtKitapAdı.TabIndex = 0;
            // 
            // Kitap_İşlemleri
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(845, 448);
            this.Controls.Add(this.gridKitapİşlemleri);
            this.Controls.Add(this.grpBoxİşlemler);
            this.Controls.Add(this.grpBoxArama);
            this.Controls.Add(this.grpBoxBilgiGirisi);
            this.Name = "Kitap_İşlemleri";
            this.Text = "Kitap_İşlemleri";
            this.Load += new System.EventHandler(this.Kitap_İşlemleri_Load);
            ((System.ComponentModel.ISupportInitialize)(this.gridKitapİşlemleri)).EndInit();
            this.grpBoxİşlemler.ResumeLayout(false);
            this.grpBoxArama.ResumeLayout(false);
            this.grpBoxArama.PerformLayout();
            this.grpBoxBilgiGirisi.ResumeLayout(false);
            this.grpBoxBilgiGirisi.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView gridKitapİşlemleri;
        private System.Windows.Forms.GroupBox grpBoxİşlemler;
        private System.Windows.Forms.Button btnGüncelle;
        private System.Windows.Forms.Button btnSil;
        private System.Windows.Forms.Button btnKaydet;
        private System.Windows.Forms.GroupBox grpBoxArama;
        private System.Windows.Forms.Label labelKitapAdı;
        private System.Windows.Forms.TextBox textKitapAdı;
        private System.Windows.Forms.GroupBox grpBoxBilgiGirisi;
        private System.Windows.Forms.TextBox txtSayfaSayısı;
        private System.Windows.Forms.Label lblTelefon;
        private System.Windows.Forms.Label lblSayfaSayisi;
        private System.Windows.Forms.Label lblTür;
        private System.Windows.Forms.Label lblYatınEvi;
        private System.Windows.Forms.Label lblYazar;
        private System.Windows.Forms.Label lblKitapAdı;
        private System.Windows.Forms.TextBox txtYayınEvi;
        private System.Windows.Forms.TextBox txtYazar;
        private System.Windows.Forms.TextBox txtKitapAdı;
        private System.Windows.Forms.ComboBox comboTür;
    }
}