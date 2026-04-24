using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Sistem_Analizi_2___Apart_Yonetimi
{
    public partial class AnaMenu : Form
    {
        public AnaMenu()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void GirisButton_Click(object sender, EventArgs e)
        {
            BilgiEkle EkleFrm = new BilgiEkle();
            EkleFrm.ShowDialog();
        }

        private void ApartmanSilButton_Click(object sender, EventArgs e)
        {
            BilgiSil SilFrm = new BilgiSil();
            SilFrm.ShowDialog();
        }

        private void BilgiGuncelleButton_Click(object sender, EventArgs e)
        {
            BilgiGuncelle GuncelleFrm = new BilgiGuncelle();
            GuncelleFrm.ShowDialog();
        }
    }
}
