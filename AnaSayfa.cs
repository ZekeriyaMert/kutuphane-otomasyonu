using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Kütüphane
{
    public partial class FrmAnaSayfa : Form
    {
        public FrmAnaSayfa()
        {
            InitializeComponent();
        }

        private void btnKitapİşlemleri_Click(object sender, EventArgs e)
        {
            Kitap_İşlemleri frm = new Kitap_İşlemleri();
            frm.ShowDialog();
        }

        private void btnÖgrenciİşlemleri_Click(object sender, EventArgs e)
        {
            Öğrenci_İşlemleri frm = new Öğrenci_İşlemleri();
            frm.ShowDialog();
        }

        private void btnTürİşlemleri_Click(object sender, EventArgs e)
        {
            Tür_İşlemleri frm = new Tür_İşlemleri();
            frm.ShowDialog();

        }

        private void btnÖdünçKitapİşlemleri_Click(object sender, EventArgs e)
        {
            Ödünç_Kitap_İşlemleri frm = new Ödünç_Kitap_İşlemleri();
            frm.ShowDialog();
        }

        private void FrmAnaSayfa_Load(object sender, EventArgs e)
        {

        }
    }
}
