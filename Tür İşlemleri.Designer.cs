
namespace Kütüphane
{
    partial class Tür_İşlemleri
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
            this.gridKitapTürleri = new System.Windows.Forms.DataGridView();
            this.grpBoxİşlemler = new System.Windows.Forms.GroupBox();
            this.btnGüncelle = new System.Windows.Forms.Button();
            this.btnSil = new System.Windows.Forms.Button();
            this.btnKaydet = new System.Windows.Forms.Button();
            this.grpBilgiGirişi = new System.Windows.Forms.GroupBox();
            this.txtTürAdı = new System.Windows.Forms.TextBox();
            this.lblTürAdıEkle = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.gridKitapTürleri)).BeginInit();
            this.grpBoxİşlemler.SuspendLayout();
            this.grpBilgiGirişi.SuspendLayout();
            this.SuspendLayout();
            // 
            // gridKitapTürleri
            // 
            this.gridKitapTürleri.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridKitapTürleri.Location = new System.Drawing.Point(47, 263);
            this.gridKitapTürleri.Margin = new System.Windows.Forms.Padding(4);
            this.gridKitapTürleri.Name = "gridKitapTürleri";
            this.gridKitapTürleri.RowHeadersWidth = 51;
            this.gridKitapTürleri.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridKitapTürleri.Size = new System.Drawing.Size(496, 185);
            this.gridKitapTürleri.TabIndex = 7;
            this.gridKitapTürleri.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.gridKitapTürleri_CellContentClick);
            // 
            // grpBoxİşlemler
            // 
            this.grpBoxİşlemler.Controls.Add(this.btnGüncelle);
            this.grpBoxİşlemler.Controls.Add(this.btnSil);
            this.grpBoxİşlemler.Controls.Add(this.btnKaydet);
            this.grpBoxİşlemler.Location = new System.Drawing.Point(47, 141);
            this.grpBoxİşlemler.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.grpBoxİşlemler.Name = "grpBoxİşlemler";
            this.grpBoxİşlemler.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.grpBoxİşlemler.Size = new System.Drawing.Size(496, 100);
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
            this.btnSil.Location = new System.Drawing.Point(168, 34);
            this.btnSil.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnSil.Name = "btnSil";
            this.btnSil.Size = new System.Drawing.Size(120, 49);
            this.btnSil.TabIndex = 1;
            this.btnSil.Text = "Sil";
            this.btnSil.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnSil.UseVisualStyleBackColor = true;
            this.btnSil.Click += new System.EventHandler(this.btnSil_Click_1);
            // 
            // btnKaydet
            // 
            this.btnKaydet.Image = global::Kütüphane.Properties.Resources.Save_Icon_icon_icons_com_69139;
            this.btnKaydet.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnKaydet.Location = new System.Drawing.Point(6, 34);
            this.btnKaydet.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnKaydet.Name = "btnKaydet";
            this.btnKaydet.Size = new System.Drawing.Size(137, 49);
            this.btnKaydet.TabIndex = 0;
            this.btnKaydet.Text = "Kaydet";
            this.btnKaydet.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnKaydet.UseVisualStyleBackColor = true;
            this.btnKaydet.Click += new System.EventHandler(this.btnKaydet_Click);
            // 
            // grpBilgiGirişi
            // 
            this.grpBilgiGirişi.Controls.Add(this.txtTürAdı);
            this.grpBilgiGirişi.Controls.Add(this.lblTürAdıEkle);
            this.grpBilgiGirişi.Location = new System.Drawing.Point(47, 12);
            this.grpBilgiGirişi.Margin = new System.Windows.Forms.Padding(4);
            this.grpBilgiGirişi.Name = "grpBilgiGirişi";
            this.grpBilgiGirişi.Padding = new System.Windows.Forms.Padding(4);
            this.grpBilgiGirişi.Size = new System.Drawing.Size(496, 123);
            this.grpBilgiGirişi.TabIndex = 5;
            this.grpBilgiGirişi.TabStop = false;
            this.grpBilgiGirişi.Text = "BilgiGirişi";
            // 
            // txtTürAdı
            // 
            this.txtTürAdı.Location = new System.Drawing.Point(223, 48);
            this.txtTürAdı.Margin = new System.Windows.Forms.Padding(4);
            this.txtTürAdı.Name = "txtTürAdı";
            this.txtTürAdı.Size = new System.Drawing.Size(132, 22);
            this.txtTürAdı.TabIndex = 1;
            // 
            // lblTürAdıEkle
            // 
            this.lblTürAdıEkle.AutoSize = true;
            this.lblTürAdıEkle.Location = new System.Drawing.Point(152, 52);
            this.lblTürAdıEkle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTürAdıEkle.Name = "lblTürAdıEkle";
            this.lblTürAdıEkle.Size = new System.Drawing.Size(62, 17);
            this.lblTürAdıEkle.TabIndex = 0;
            this.lblTürAdıEkle.Text = "Tür Adı :";
            // 
            // Tür_İşlemleri
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(597, 471);
            this.Controls.Add(this.gridKitapTürleri);
            this.Controls.Add(this.grpBoxİşlemler);
            this.Controls.Add(this.grpBilgiGirişi);
            this.Name = "Tür_İşlemleri";
            this.Text = "Tür_İşlemleri";
            this.Load += new System.EventHandler(this.Tür_İşlemleri_Load);
            ((System.ComponentModel.ISupportInitialize)(this.gridKitapTürleri)).EndInit();
            this.grpBoxİşlemler.ResumeLayout(false);
            this.grpBilgiGirişi.ResumeLayout(false);
            this.grpBilgiGirişi.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView gridKitapTürleri;
        private System.Windows.Forms.GroupBox grpBoxİşlemler;
        private System.Windows.Forms.Button btnGüncelle;
        private System.Windows.Forms.Button btnSil;
        private System.Windows.Forms.Button btnKaydet;
        private System.Windows.Forms.GroupBox grpBilgiGirişi;
        private System.Windows.Forms.TextBox txtTürAdı;
        private System.Windows.Forms.Label lblTürAdıEkle;
    }
}