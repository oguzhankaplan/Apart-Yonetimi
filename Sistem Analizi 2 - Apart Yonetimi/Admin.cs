using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace Sistem_Analizi_2___Apart_Yonetimi
{
    public partial class Admin : Form
    {
        public Admin()
        {
            InitializeComponent();
            //dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }

        private void Admin_Load(object sender, EventArgs e)
        {
            this.Size = new Size(895 , 650);

            dataGridView2.Visible = false;
            ApartmanGrup.Visible = false;
            DaireGrup.Visible = false;
            KisiGrup.Visible = false;
            GelirGrup.Visible = false;
            OdemeGrup.Visible = false;
            PersonelGrup.Visible = false;
            GiderGrup.Visible = false;
            GiderTuruGrup.Visible = false;
            GelirTuruGrup.Visible = false;

            //this.BackColor = ColorTranslator.FromHtml("#111F35");
            //ApartmanGrup.BackColor = ColorTranslator.FromHtml("#8A244B");
            //DaireGrup.BackColor = ColorTranslator.FromHtml("#8A244B");
            //dataGridView1.BackgroundColor = ColorTranslator.FromHtml("#D02752");
            //dataGridView2.BackgroundColor = ColorTranslator.FromHtml("#D02752");
            //ApartmanButton.BackColor = ColorTranslator.FromHtml("#F63049");
            //DaireButton.BackColor = ColorTranslator.FromHtml("#F63049");
            //KisiButton.BackColor = ColorTranslator.FromHtml("#F63049");
            //GelirButton.BackColor = ColorTranslator.FromHtml("#F63049");
            //OdemeButton.BackColor = ColorTranslator.FromHtml("#F63049");
            //PersonelButton.BackColor = ColorTranslator.FromHtml("#F63049");
            //GiderButton.BackColor = ColorTranslator.FromHtml("#F63049");
            //GiderTuruButton.BackColor = ColorTranslator.FromHtml("#F63049");
            //GelirTuruButton.BackColor = ColorTranslator.FromHtml("#F63049");



            this.BackColor = ColorTranslator.FromHtml("#15173D");
            ApartmanGrup.BackColor = ColorTranslator.FromHtml("#982598");
            DaireGrup.BackColor = ColorTranslator.FromHtml("#982598");
            KisiGrup.BackColor = ColorTranslator.FromHtml("#982598");
            GelirGrup.BackColor = ColorTranslator.FromHtml("#982598");
            OdemeGrup.BackColor = ColorTranslator.FromHtml("#982598");
            PersonelGrup.BackColor = ColorTranslator.FromHtml("#982598");
            GiderGrup.BackColor = ColorTranslator.FromHtml("#982598");
            GiderTuruGrup.BackColor = ColorTranslator.FromHtml("#982598");
            GelirTuruGrup.BackColor = ColorTranslator.FromHtml("#982598");
            dataGridView1.BackgroundColor = ColorTranslator.FromHtml("#E491C9");
            dataGridView2.BackgroundColor = ColorTranslator.FromHtml("#E491C9");
            ApartmanButton.BackColor = ColorTranslator.FromHtml("#F1E9E9");
            DaireButton.BackColor = ColorTranslator.FromHtml("#F1E9E9");
            KisiButton.BackColor = ColorTranslator.FromHtml("#F1E9E9");
            GelirButton.BackColor = ColorTranslator.FromHtml("#F1E9E9");
            OdemeButton.BackColor = ColorTranslator.FromHtml("#F1E9E9");
            PersonelButton.BackColor = ColorTranslator.FromHtml("#F1E9E9");
            GiderButton.BackColor = ColorTranslator.FromHtml("#F1E9E9");
            GiderTuruButton.BackColor = ColorTranslator.FromHtml("#F1E9E9");
            GelirTuruButton.BackColor = ColorTranslator.FromHtml("#F1E9E9");



            //this.BackColor = ColorTranslator.FromHtml("#2C2C2C");
            //ApartmanGrup.BackColor = ColorTranslator.FromHtml("#612D53");
            //DaireGrup.BackColor = ColorTranslator.FromHtml("#612D53");
            //dataGridView1.BackgroundColor = ColorTranslator.FromHtml("#853953");
            //dataGridView2.BackgroundColor = ColorTranslator.FromHtml("#853953");
            //ApartmanButton.BackColor = ColorTranslator.FromHtml("#F3F4F4");
            //DaireButton.BackColor = ColorTranslator.FromHtml("#F3F4F4");
            //KisiButton.BackColor = ColorTranslator.FromHtml("#F3F4F4");
            //GelirButton.BackColor = ColorTranslator.FromHtml("#F3F4F4");
            //OdemeButton.BackColor = ColorTranslator.FromHtml("#F3F4F4");
            //PersonelButton.BackColor = ColorTranslator.FromHtml("#F3F4F4");
            //GiderButton.BackColor = ColorTranslator.FromHtml("#F3F4F4");
            //GiderTuruButton.BackColor = ColorTranslator.FromHtml("#F3F4F4");
            //GelirTuruButton.BackColor = ColorTranslator.FromHtml("#F3F4F4");




            //dataGridView1.EnableHeadersVisualStyles = false;

            //dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(44, 44, 62);
            //dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;

            //dataGridView1.RowsDefaultCellStyle.BackColor = Color.FromArgb(42, 42, 64);
            //dataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(35, 35, 54);

            //dataGridView1.DefaultCellStyle.ForeColor = Color.White;




            //dataGridView2.EnableHeadersVisualStyles = false;

            //dataGridView2.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(44, 44, 62);
            //dataGridView2.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;

            //dataGridView2.RowsDefaultCellStyle.BackColor = Color.FromArgb(42, 42, 64);
            //dataGridView2.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(35, 35, 54);

            //dataGridView2.DefaultCellStyle.ForeColor = Color.White;

        }

        MySqlConnection conn = new MySqlConnection("SERVER=127.0.0.1;DATABASE=apart2;UID=root;PASSWORD=oguzhan*1903;");

        private void ApartmanButton_Click(object sender, EventArgs e)
        {
            conn.Open();

            ApartmanListele();

            conn.Close();

            dataGridView2.Visible = false;
            ApartmanGrup.Visible = true;
            DaireGrup.Visible = false;
            KisiGrup.Visible = false;
            GelirGrup.Visible = false;
            OdemeGrup.Visible = false;
            PersonelGrup.Visible = false;
            GiderGrup.Visible = false;
            GiderTuruGrup.Visible = false;
            GelirTuruGrup.Visible = false;
        }

        public void ApartmanListele()
        {
            MySqlCommand cmd2 = new MySqlCommand("select * from apartman", conn);
            MySqlDataAdapter da = new MySqlDataAdapter(cmd2);
            DataTable dt = new DataTable();
            da.Fill(dt);

            dataGridView1.DataSource = dt;
            dataGridView2.DataSource = null;
        }

        private void DaireButton_Click(object sender, EventArgs e)
        {
            conn.Open();
            DaireListele();
            ApartmanComboBoxYukle(ApartmanComboBox);

            ApartmanGetir();

            conn.Close();

            DaireGrup.Visible = true;
            ApartmanGrup.Visible = false;
            dataGridView2.Visible = true;
            KisiGrup.Visible = false;
            GelirGrup.Visible = false;
            OdemeGrup.Visible = false;
            PersonelGrup.Visible = false;
            GiderGrup.Visible = false;
            GiderTuruGrup.Visible = false;
            GelirTuruGrup.Visible = false;
        }

        public void DaireListele()
        {
            MySqlCommand cmd2 = new MySqlCommand("select * from daire", conn);
            MySqlDataAdapter da = new MySqlDataAdapter(cmd2);
            DataTable dt = new DataTable();
            da.Fill(dt);

            dataGridView1.DataSource = dt;
        }

        private void KisiButton_Click(object sender, EventArgs e)
        {
            conn.Open();
            DaireComboBoxYukle(KisiDaireIDComboBox);
            KisiListele();

            DaireGetir();

            conn.Close();

            dataGridView2.Visible = true;
            ApartmanGrup.Visible = false;
            DaireGrup.Visible = false;
            KisiGrup.Visible = true;
            GelirGrup.Visible = false;
            OdemeGrup.Visible = false;
            PersonelGrup.Visible = false;
            GiderGrup.Visible = false;
            GiderTuruGrup.Visible = false;
            GelirTuruGrup.Visible = false;
        }

        public void KisiListele()
        {
            MySqlCommand cmd2 = new MySqlCommand("select * from kisi", conn);
            MySqlDataAdapter da = new MySqlDataAdapter(cmd2);
            DataTable dt = new DataTable();
            da.Fill(dt);

            dataGridView1.DataSource = dt;
        }

        private void GelirButton_Click(object sender, EventArgs e)
        {
            conn.Open();
            GelirListele();
            OdemeGetir();
            ApartmanComboBoxYukle(GelirApartmanComboBox);
            GelirTuruComboBoxYukle(GelirGelirTuruComboBox);
            OdemeComboBoxYukle(GelirOdemeIDComboBox);


            conn.Close();

            dataGridView2.Visible = true;
            ApartmanGrup.Visible = false;
            DaireGrup.Visible = false;
            KisiGrup.Visible = false;
            GelirGrup.Visible = true;
            OdemeGrup.Visible = false;
            PersonelGrup.Visible = false;
            GiderGrup.Visible = false;
            GiderTuruGrup.Visible = false;
            GelirTuruGrup.Visible = false;
        }

        public void GelirListele()
        {
            MySqlCommand cmd2 = new MySqlCommand("select * from gelir", conn);
            MySqlDataAdapter da = new MySqlDataAdapter(cmd2);
            DataTable dt = new DataTable();
            da.Fill(dt);

            dataGridView1.DataSource = dt;
        }

        private void OdemeButton_Click(object sender, EventArgs e)
        {
            OdemeListele();
            DaireComboBoxYukle(OdemeDaireIDComboBox);

            DaireGetir();

            conn.Close();

            dataGridView2.Visible = true;
            ApartmanGrup.Visible = false;
            DaireGrup.Visible = false;
            KisiGrup.Visible = false;
            GelirGrup.Visible = false;
            OdemeGrup.Visible = true;
            PersonelGrup.Visible = false;
            GiderGrup.Visible = false;
            GiderTuruGrup.Visible = false;
            GelirTuruGrup.Visible = false;
        }

        public void OdemeListele()
        {
            MySqlCommand cmd2 = new MySqlCommand("select * from odeme", conn);
            MySqlDataAdapter da = new MySqlDataAdapter(cmd2);
            DataTable dt = new DataTable();
            da.Fill(dt);

            dataGridView1.DataSource = dt;
        }

        private void PersonelButton_Click(object sender, EventArgs e)
        {
            conn.Open();
            PersonelListele();
            ApartmanComboBoxYukle(PersonelApartmanComboBox);
            ApartmanGetir();

            conn.Close();

            dataGridView2.Visible = true;
            ApartmanGrup.Visible = false;
            DaireGrup.Visible = false;
            KisiGrup.Visible = false;
            GelirGrup.Visible = false;
            OdemeGrup.Visible = false;
            PersonelGrup.Visible = true;
            GiderGrup.Visible = false;
            GiderTuruGrup.Visible = false;
            GelirTuruGrup.Visible = false;
        }

        public void PersonelListele()
        {
            MySqlCommand cmd2 = new MySqlCommand("select * from personel", conn);
            MySqlDataAdapter da = new MySqlDataAdapter(cmd2);
            DataTable dt = new DataTable();
            da.Fill(dt);

            dataGridView1.DataSource = dt;
        }

        private void GiderButton_Click(object sender, EventArgs e)
        {
            conn.Open();
            GiderListele();
            GiderTuruGetir();
            GiderTuruComboBoxYukle(GiderGiderTuruIDComboBox);
            ApartmanComboBoxYukle(GiderApartmanComboBox);
            PersonelComboBoxYukle(GiderPersonelComboBox);

            conn.Close();

            dataGridView2.Visible = true;
            ApartmanGrup.Visible = false;
            DaireGrup.Visible = false;
            KisiGrup.Visible = false;
            GelirGrup.Visible = false;
            OdemeGrup.Visible = false;
            PersonelGrup.Visible = false;
            GiderGrup.Visible = true;
            GiderTuruGrup.Visible = false;
            GelirTuruGrup.Visible = false;
        }

        public void GiderListele()
        {
            MySqlCommand cmd2 = new MySqlCommand("select * from gider", conn);
            MySqlDataAdapter da = new MySqlDataAdapter(cmd2);
            DataTable dt = new DataTable();
            da.Fill(dt);

            dataGridView1.DataSource = dt;
        }

        private void GiderTuruButton_Click(object sender, EventArgs e)
        {
            conn.Open();
            GiderTuruListele();

            conn.Close();

            dataGridView2.Visible = false;
            ApartmanGrup.Visible = false;
            DaireGrup.Visible = false;
            KisiGrup.Visible = false;
            GelirGrup.Visible = false;
            OdemeGrup.Visible = false;
            PersonelGrup.Visible = false;
            GiderGrup.Visible = false;
            GiderTuruGrup.Visible = true;
            GelirTuruGrup.Visible = false;
        }

        public void GiderTuruListele()
        {
            MySqlCommand cmd2 = new MySqlCommand("select * from giderturu", conn);
            MySqlDataAdapter da = new MySqlDataAdapter(cmd2);
            DataTable dt = new DataTable();
            da.Fill(dt);

            dataGridView1.DataSource = dt;
            dataGridView2.DataSource = null;
        }

        private void GelirTuruButton_Click(object sender, EventArgs e)
        {
            conn.Open();
            GelirTuruListele();

            conn.Close();

            dataGridView2.Visible = false;
            ApartmanGrup.Visible = false;
            DaireGrup.Visible = false;
            KisiGrup.Visible = false;
            GelirGrup.Visible = false;
            OdemeGrup.Visible = false;
            PersonelGrup.Visible = false;
            GiderGrup.Visible = false;
            GiderTuruGrup.Visible = false;
            GelirTuruGrup.Visible = true;
        }

        public void GelirTuruListele()
        {
            MySqlCommand cmd2 = new MySqlCommand("select * from gelirturu", conn);
            MySqlDataAdapter da = new MySqlDataAdapter(cmd2);
            DataTable dt = new DataTable();
            da.Fill(dt);

            dataGridView1.DataSource = dt;
            dataGridView2.DataSource = null;
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            //int DaireSecilen = dataGridView1.SelectedCells[0].RowIndex;

            //conn.Open();
            //MySqlCommand cmd2 = new MySqlCommand("select * from apartman where ApartmanID = @prm1", conn);
            //cmd2.Parameters.AddWithValue("@prm1", dataGridView1.Rows[DaireSecilen].Cells[5].Value.ToString());
            //MySqlDataAdapter da = new MySqlDataAdapter(cmd2);
            //DataTable dt = new DataTable();
            //da.Fill(dt);

            //dataGridView2.DataSource = dt;

            //conn.Close();

        }

        public void ApartmanGetir()
        {
            MySqlCommand cmd2 = new MySqlCommand("select * from apartman", conn);
            MySqlDataAdapter da = new MySqlDataAdapter(cmd2);
            DataTable dt = new DataTable();
            da.Fill(dt);

            dataGridView2.DataSource = dt;

            conn.Close();
        }

        public void DaireGetir()
        {
            conn.Open();
            MySqlCommand cmd2 = new MySqlCommand("select * from daire", conn);
            MySqlDataAdapter da = new MySqlDataAdapter(cmd2);
            DataTable dt = new DataTable();
            da.Fill(dt);

            dataGridView2.DataSource = dt;

            conn.Close();
        }

        public void GelirGetir()
        {
            conn.Open();
            MySqlCommand cmd2 = new MySqlCommand("select * from gelir", conn);
            MySqlDataAdapter da = new MySqlDataAdapter(cmd2);
            DataTable dt = new DataTable();
            da.Fill(dt);

            dataGridView2.DataSource = dt;

            conn.Close();
        }

        public void OdemeGetir()
        {
            MySqlCommand cmd2 = new MySqlCommand("select * from odeme", conn);
            MySqlDataAdapter da = new MySqlDataAdapter(cmd2);
            DataTable dt = new DataTable();
            da.Fill(dt);

            dataGridView2.DataSource = dt;

            conn.Close();
        }

        public void GiderTuruGetir()
        {
            MySqlCommand cmd2 = new MySqlCommand("select * from giderturu", conn);
            MySqlDataAdapter da = new MySqlDataAdapter(cmd2);
            DataTable dt = new DataTable();
            da.Fill(dt);

            dataGridView2.DataSource = dt;

            conn.Close();
        }

        private void ApartmanEkleButton_Click(object sender, EventArgs e)
        {
            if (ApartmanAdiTextBox.Text == "" || ApartmanAdresTextBox.Text == "")
            {
                MessageBox.Show("Lüften boş bilgi bırakmayınız!", "Uyarı !", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                conn.Open();
                MySqlCommand cmd = new MySqlCommand("insert into apartman (ApartmanAdi , ApartmanAdres) values (@prm1 , @prm2)", conn);
                cmd.Parameters.AddWithValue("@prm1", ApartmanAdiTextBox.Text);
                cmd.Parameters.AddWithValue("@prm2", ApartmanAdresTextBox.Text);
                cmd.ExecuteNonQuery();
                conn.Close();

                MessageBox.Show("İşlem başarıyla tamamlandı.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                ApartmanAdiTextBox.Text = "";
                ApartmanAdresTextBox.Text = "";

                ApartmanListele();

                conn.Close();
            }
        }

        private void DaireEkleButton_Click(object sender, EventArgs e)
        {
            if (DaireNumaraTextBox.Text == "" || DaireKatTextBox.Text == "" || DaireSahiplikComboBox.SelectedIndex == -1 || DaireDurumComboBox.SelectedIndex == -1 || ApartmanComboBox.SelectedIndex == -1)
            {
                MessageBox.Show("Lüften boş bilgi bırakmayınız!", "Uyarı !", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                conn.Open();
                MySqlCommand cmd = new MySqlCommand("insert into daire (DaireNumara , DaireKat , DaireSahiplik , DaireDurum , ApartmanID) values (@prm1 , @prm2 , @prm3 , @prm4 , @prm5)", conn);
                cmd.Parameters.AddWithValue("@prm1", Convert.ToUInt32(DaireNumaraTextBox.Text));
                cmd.Parameters.AddWithValue("@prm2", Convert.ToUInt32(DaireKatTextBox.Text));
                cmd.Parameters.AddWithValue("@prm3", DaireSahiplikComboBox.Text);
                cmd.Parameters.AddWithValue("@prm4", DaireDurumComboBox.Text);
                cmd.Parameters.AddWithValue("@prm5", ApartmanComboBox.SelectedValue);
                cmd.ExecuteNonQuery();
                

                MessageBox.Show("İşlem başarıyla tamamlandı.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                DaireNumaraTextBox.Text = "";
                DaireKatTextBox.Text = "";
                DaireSahiplikComboBox.SelectedIndex = -1;
                DaireDurumComboBox.SelectedIndex = -1;
                ApartmanComboBox.SelectedIndex = -1;

                DaireListele();

                conn.Close();
            }
        }

        public void ApartmanComboBoxYukle(ComboBox ApartmanComboBox)
        {
            MySqlDataAdapter da = new MySqlDataAdapter("SELECT ApartmanID, CONCAT(ApartmanAdi, ' - ', ApartmanAdres) AS ApartmanBilgi FROM apartman",conn);

            DataTable dt = new DataTable();
            da.Fill(dt);

            ApartmanComboBox.DataSource = dt;
            ApartmanComboBox.DisplayMember = "ApartmanBilgi";
            ApartmanComboBox.ValueMember = "ApartmanID";
            ApartmanComboBox.SelectedIndex = -1;

            conn.Close();
        }

        private void KisiEkleButton_Click(object sender, EventArgs e)
        {
            if (KisiAdTextBox.Text == "" || KisiSoyadTextBox.Text == "" || KisiTelefonTextBox.Text == "" || KisiEmailTextBox.Text == "" || KisiDaireIDComboBox.SelectedIndex == -1)
            {
                MessageBox.Show("Lüften boş bilgi bırakmayınız!", "Uyarı !", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                conn.Open();
                MySqlCommand cmd = new MySqlCommand("insert into kisi (KisiAd , KisiSoyad , KisiTelefon , KisiEmail , KisiTasinmaTarihi , DaireID) values (@prm1 , @prm2 , @prm3 , @prm4 , @prm5 , @prm6)", conn);
                cmd.Parameters.AddWithValue("@prm1", KisiAdTextBox.Text);
                cmd.Parameters.AddWithValue("@prm2", KisiSoyadTextBox.Text);
                cmd.Parameters.AddWithValue("@prm3", KisiTelefonTextBox.Text);
                cmd.Parameters.AddWithValue("@prm4", KisiEmailTextBox.Text);
                cmd.Parameters.AddWithValue("@prm5", KisiTarihDateTime.Value);
                cmd.Parameters.AddWithValue("@prm6", KisiDaireIDComboBox.SelectedValue);
                cmd.ExecuteNonQuery();

                MessageBox.Show("İşlem başarıyla tamamlandı.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                KisiAdTextBox.Text = "";
                KisiSoyadTextBox.Text = "";
                KisiTelefonTextBox.Text = "";
                KisiEmailTextBox.Text = "";
                KisiTarihDateTime.Text = "";
                KisiDaireIDComboBox.SelectedIndex = -1;

                KisiListele();

                conn.Close();
            }
        }

        public void DaireComboBoxYukle(ComboBox DaireComboBox)
        {
            MySqlDataAdapter da = new MySqlDataAdapter("SELECT DaireID FROM daire", conn);
            DataTable dt = new DataTable();
            da.Fill(dt);

            DaireComboBox.DataSource = dt;
            DaireComboBox.DisplayMember = "DaireID";
            DaireComboBox.ValueMember = "DaireID";
            DaireComboBox.SelectedIndex = -1;

            conn.Close();
        }

        private void GelirEkleButton_Click(object sender, EventArgs e)
        {
            if (GelirApartmanComboBox.SelectedIndex == -1 || GelirGelirTuruComboBox.SelectedIndex == -1 || GelirOdemeIDComboBox.SelectedIndex == -1)
            {
                MessageBox.Show("Lüften boş bilgi bırakmayınız!", "Uyarı !", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                conn.Open();
                MySqlCommand cmd = new MySqlCommand("insert into gelir (GelirTarih , ApartmanID , OdemeID , GelirTuruID) values (@prm1 , @prm2 , @prm3 , @prm4)", conn);
                cmd.Parameters.AddWithValue("@prm1", GelirTarihDateTime.Value);
                cmd.Parameters.AddWithValue("@prm2" , GelirApartmanComboBox.SelectedValue);
                cmd.Parameters.AddWithValue("@prm3", GelirOdemeIDComboBox.SelectedValue);
                cmd.Parameters.AddWithValue("@prm4", GelirGelirTuruComboBox.SelectedValue);
                cmd.ExecuteNonQuery();

                MessageBox.Show("İşlem başarıyla tamamlandı.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                GelirApartmanComboBox.SelectedIndex = -1;
                GelirGelirTuruComboBox.SelectedIndex = -1;
                GelirOdemeIDComboBox.SelectedIndex = -1;

                GelirListele();

                conn.Close();
            }
        }

        public void GelirTuruComboBoxYukle(ComboBox GelirTuruComboBox)
        {
            MySqlDataAdapter da = new MySqlDataAdapter("SELECT GelirTuruID , CONCAT(GelirTuruID , ' - ' , GelirTuruTarih , ' - ' , GelirTuruAd , ' - ' , GelirTutar) AS GelirTuruBilgi FROM gelirturu", conn);
            DataTable dt = new DataTable();
            da.Fill(dt);

            GelirTuruComboBox.DataSource = dt;
            GelirTuruComboBox.DisplayMember = "GelirTuruBilgi";
            GelirTuruComboBox.ValueMember = "GelirTuruID";
            GelirTuruComboBox.SelectedIndex = -1;

            conn.Close();
        }

        public void OdemeComboBoxYukle(ComboBox OdemeKomboBox)
        {
            MySqlDataAdapter da = new MySqlDataAdapter("SELECT OdemeID FROM odeme", conn);
            DataTable dt = new DataTable();
            da.Fill(dt);

            OdemeKomboBox.DataSource = dt;
            OdemeKomboBox.DisplayMember = "OdemeID";
            OdemeKomboBox.ValueMember = "OdemeID";
            OdemeKomboBox.SelectedIndex = -1;

            conn.Close();
        }

        private void OdemeEkleButton_Click(object sender, EventArgs e)
        {
            if (OdemeTutarTextBox.Text == "" || OdemeTurComboBox.SelectedIndex == -1 || OdemeDaireIDComboBox.SelectedIndex == -1 || OdemeAcıklamaTextBox.Text == "")
            {
                MessageBox.Show("Lüften boş bilgi bırakmayınız!", "Uyarı !", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                conn.Open();
                MySqlCommand cmd = new MySqlCommand("insert into odeme (OdemeTarih , OdemeTutar , OdemeTür , OdemeAciklama , DaireID) values (@prm1 , @prm2 , @prm3 , @prm4 , @prm5)", conn);
                cmd.Parameters.AddWithValue("@prm1", OdemeDateTime.Value);
                cmd.Parameters.AddWithValue("@prm2", Convert.ToDouble(OdemeTutarTextBox.Text));
                cmd.Parameters.AddWithValue("@prm3", OdemeTurComboBox.Text);
                cmd.Parameters.AddWithValue("@prm4", OdemeAcıklamaTextBox.Text);
                cmd.Parameters.AddWithValue("@prm5", OdemeDaireIDComboBox.SelectedValue);
                cmd.ExecuteNonQuery();

                MessageBox.Show("İşlem başarıyla tamamlandı.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                OdemeTutarTextBox.Text = "";
                OdemeTurComboBox.SelectedValue = -1;
                OdemeAcıklamaTextBox.Text = "";
                OdemeDaireIDComboBox.SelectedValue = -1;

                OdemeListele();

                conn.Close();
            }
        }

        private void PersonelEkleButton_Click(object sender, EventArgs e)
        {
            if (PersonelAdTextBox.Text == "" || PersonelSoyadTextBox.Text == "" || PersonelGorevTextBox.Text == "" || PersonelMaasTextBox.Text == "" || PersonelApartmanComboBox.SelectedIndex == -1)
            {
                MessageBox.Show("Lüften boş bilgi bırakmayınız!", "Uyarı !", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                conn.Open();
                MySqlCommand cmd = new MySqlCommand("insert into personel (PersonelAd , PersonelSoyad , PersonelGörev , PersonelMaas , ApartmanID) values (@prm1 , @prm2 , @prm3 , @prm4 , @prm5)", conn);
                cmd.Parameters.AddWithValue("@prm1", PersonelAdTextBox.Text);
                cmd.Parameters.AddWithValue("@prm2", PersonelSoyadTextBox.Text);
                cmd.Parameters.AddWithValue("@prm3", PersonelGorevTextBox.Text);
                cmd.Parameters.AddWithValue("@prm4", Convert.ToDouble(PersonelMaasTextBox.Text));
                cmd.Parameters.AddWithValue("@prm5", PersonelApartmanComboBox.SelectedValue);
                cmd.ExecuteNonQuery();

                MessageBox.Show("İşlem başarıyla tamamlandı.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                PersonelAdTextBox.Text = "";
                PersonelSoyadTextBox.Text = "";
                PersonelGorevTextBox.Text = "";
                PersonelMaasTextBox.Text = "";
                PersonelApartmanComboBox.SelectedIndex = -1;

                PersonelListele();

                conn.Close();
            }
        }

        private void GiderEkleButton_Click(object sender, EventArgs e)
        {
            if (GiderGiderTuruIDComboBox.SelectedIndex == -1 || GiderApartmanComboBox.SelectedIndex == -1 || GiderPersonelComboBox.SelectedIndex == -1)
            {
                MessageBox.Show("Lüften boş bilgi bırakmayınız!", "Uyarı !", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                conn.Open();
                MySqlCommand cmd = new MySqlCommand("insert into gider (GiderTarih , ApartmanID , PersonelID , GiderTuruID) values (@prm1 , @prm2 , @prm3 , @prm4)", conn);
                cmd.Parameters.AddWithValue("@prm1", GiderDateTime.Value);
                cmd.Parameters.AddWithValue("@prm2", GiderApartmanComboBox.SelectedValue);
                cmd.Parameters.AddWithValue("@prm3", GiderPersonelComboBox.SelectedValue);
                cmd.Parameters.AddWithValue("@prm4", GiderGiderTuruIDComboBox.SelectedValue);
                cmd.ExecuteNonQuery();

                MessageBox.Show("İşlem başarıyla tamamlandı.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                GiderGiderTuruIDComboBox.SelectedIndex = -1;
                GiderApartmanComboBox.SelectedIndex = -1;
                GiderPersonelComboBox.SelectedIndex = -1;

                GiderListele();

                conn.Close();
            }
        }

        public void GiderTuruComboBoxYukle(ComboBox GiderTuruComboBox)
        {
            MySqlDataAdapter da = new MySqlDataAdapter("SELECT GiderTuruID FROM GiderTuru", conn);
            DataTable dt = new DataTable();
            da.Fill(dt);

            GiderTuruComboBox.DataSource = dt;
            GiderTuruComboBox.DisplayMember = "GiderTuruID";
            GiderTuruComboBox.ValueMember = "GiderTuruID";
            GiderTuruComboBox.SelectedIndex = -1;

            conn.Close();
        }

        public void PersonelComboBoxYukle(ComboBox PersonelComboBox)
        {
            MySqlDataAdapter da = new MySqlDataAdapter("SELECT PersonelID , CONCAT(PersonelID , ' - ' , PersonelAd , ' ' , PersonelSoyad , ' - ' , PersonelGörev) AS PersonelBilgi FROM Personel", conn);
            DataTable dt = new DataTable();
            da.Fill(dt);

            PersonelComboBox.DataSource = dt;
            PersonelComboBox.DisplayMember = "PersonelBilgi";
            PersonelComboBox.ValueMember = "PersonelID";
            PersonelComboBox.SelectedIndex = -1;

            conn.Close();
        }

        private void GiderTuruEkleButton_Click(object sender, EventArgs e)
        {
            if (GiderTuruAdTextBox.Text == "" || GiderTuruTutarTextBox.Text == "" || GiderTuruAciklamaTextBox.Text == "")
            {
                MessageBox.Show("Lüften boş bilgi bırakmayınız!", "Uyarı !", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                conn.Open();
                MySqlCommand cmd = new MySqlCommand("insert into giderturu (GiderTuruAd , GiderTuruAciklama , GiderTuruTarih , GiderTuruTutar) values (@prm1 , @prm2 , @prm3 , @prm4)", conn);
                cmd.Parameters.AddWithValue("@prm1", GiderTuruAdTextBox.Text);
                cmd.Parameters.AddWithValue("@prm2", GiderTuruAciklamaTextBox.Text);
                cmd.Parameters.AddWithValue("@prm3", GiderTuruTarihDateTime.Value);
                cmd.Parameters.AddWithValue("@prm4", Convert.ToDouble(GiderTuruTutarTextBox.Text));
                cmd.ExecuteNonQuery();

                MessageBox.Show("İşlem başarıyla tamamlandı.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                GiderTuruAdTextBox.Text = "";
                GiderTuruTutarTextBox.Text = "";
                GiderTuruAciklamaTextBox.Text = "";

                GiderTuruListele();

                conn.Close();
            }
        }

        private void GelirTuruEkleButton_Click(object sender, EventArgs e)
        {
            if (GelirTuruAciklamaTextBox.Text == "" || GelirTuruAdTextBox.Text == "" || GelirTuruTutarTextBox.Text == "")
            {
                MessageBox.Show("Lüften boş bilgi bırakmayınız!", "Uyarı !", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                conn.Open();
                MySqlCommand cmd = new MySqlCommand("insert into gelirturu (GelirTuruAd, GelirTuruAciklama, GelirTuruTarih, GelirTutar) values (@prm1 , @prm2 , @prm3 , @prm4)", conn);
                cmd.Parameters.AddWithValue("@prm1", GelirTuruAdTextBox.Text);
                cmd.Parameters.AddWithValue("@prm2", GelirTuruAciklamaTextBox.Text);
                cmd.Parameters.AddWithValue("@prm3", GelirTuruDateTime.Value);
                cmd.Parameters.AddWithValue("@prm4", Convert.ToDouble(GelirTuruTutarTextBox.Text));
                cmd.ExecuteNonQuery();

                MessageBox.Show("İşlem başarıyla tamamlandı.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                GelirTuruAciklamaTextBox.Text = "";
                GelirTuruAdTextBox.Text = "";
                GelirTuruTutarTextBox.Text = "";

                GelirTuruListele();

                conn.Clone();
            }
        }
    }
}
