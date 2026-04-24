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
    public partial class BilgiEkle : Form
    {
        public BilgiEkle()
        {
            InitializeComponent();
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }

        private void Admin_Load(object sender, EventArgs e)
        {
            this.Size = new Size(1195, 660); 

            dataGridView1.Visible = false;
            dataGridView2.Visible = false;
            dataGridView3.Visible = false;
            ApartmanGrup.Visible = false;
            DaireGrup.Visible = false;
            KisiGrup.Visible = false;
            GelirGrup.Visible = false;
            OdemeGrup.Visible = false;
            PersonelGrup.Visible = false;
            GiderGrup.Visible = false;
            GiderTuruGrup.Visible = false;
            GelirTuruGrup.Visible = false;
            label43.Visible = false;
            ApartmanTextBox.Visible = false;

            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.AllowUserToAddRows = false;

            dataGridView2.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView2.RowHeadersVisible = false;
            dataGridView2.AllowUserToAddRows = false;

            dataGridView3.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView3.RowHeadersVisible = false;
            dataGridView3.AllowUserToAddRows = false;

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
            dataGridView3.BackgroundColor = ColorTranslator.FromHtml("#E491C9");
            ApartmanButton.BackColor = ColorTranslator.FromHtml("#F1E9E9");
            DaireButton.BackColor = ColorTranslator.FromHtml("#F1E9E9");
            KisiButton.BackColor = ColorTranslator.FromHtml("#F1E9E9");
            GelirButton.BackColor = ColorTranslator.FromHtml("#F1E9E9");
            OdemeButton.BackColor = ColorTranslator.FromHtml("#F1E9E9");
            PersonelButton.BackColor = ColorTranslator.FromHtml("#F1E9E9");
            GiderButton.BackColor = ColorTranslator.FromHtml("#F1E9E9");
            GiderTuruButton.BackColor = ColorTranslator.FromHtml("#F1E9E9");
            GelirTuruButton.BackColor = ColorTranslator.FromHtml("#F1E9E9");
        }

        MySqlConnection conn = new MySqlConnection("SERVER=127.0.0.1;DATABASE=apart2;UID=root;PASSWORD=oguzhan*1903;");
        string deger = "";
        private void ApartmanButton_Click(object sender, EventArgs e)
        {
            conn.Open();
            deger = "apartman";

            ApartmanListele(dataGridView1);

            conn.Close();

            ApartmanTextBox.Visible = true;
            label43.Visible = true;
            dataGridView1.Visible = true;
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
            dataGridView3.Visible = false;
        }

        public void ApartmanListele(DataGridView dgv)
        {
            MySqlCommand cmd2 = new MySqlCommand("select * from apartman", conn);
            MySqlDataAdapter da = new MySqlDataAdapter(cmd2);
            DataTable dt = new DataTable();
            da.Fill(dt);

            dgv.DataSource = dt;
            dataGridView2.DataSource = null;
            dataGridView3.DataSource = null;
        }

        private void DaireButton_Click(object sender, EventArgs e)
        {
            conn.Open();
            deger = "Daire";
            ApartmanListele(dataGridView1);
            ApartmanComboBoxYukle(ApartmanComboBox);

            conn.Close();

            ApartmanTextBox.Visible = true;
            label43.Visible = true;
            dataGridView1.Visible = true;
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
            dataGridView3.Visible = false;
        }

        public void DaireListele(DataGridView dgv)
        {
            MySqlCommand cmd2 = new MySqlCommand("select * from daire", conn);
            MySqlDataAdapter da = new MySqlDataAdapter(cmd2);
            DataTable dt = new DataTable();
            da.Fill(dt);

            dgv.DataSource = dt;
            dataGridView2.DataSource = null;
            dataGridView3.DataSource = null;
        }

        private void KisiButton_Click(object sender, EventArgs e)
        {
            conn.Open();
            deger = "Kişi";
            DaireComboBoxYukle(KisiDaireIDComboBox);
            ApartmanListele(dataGridView1);

            conn.Close();

            ApartmanTextBox.Visible = true;
            label43.Visible = true;
            dataGridView1.Visible = true;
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
            dataGridView3.Visible = true;
        }

        public void KisiListele(DataGridView dgv)
        {
            MySqlCommand cmd2 = new MySqlCommand("select * from kisi", conn);
            MySqlDataAdapter da = new MySqlDataAdapter(cmd2);
            DataTable dt = new DataTable();
            da.Fill(dt);

            dgv.DataSource = dt;
            dataGridView2.DataSource = null;
            dataGridView3.DataSource = null;
        }

        private void GelirButton_Click(object sender, EventArgs e)
        {
            conn.Open();
            ApartmanListele(dataGridView1);
            ApartmanComboBoxYukle(GelirApartmanComboBox);
            GelirTuruComboBoxYukle(GelirGelirTuruComboBox);
            OdemeComboBoxYukle(GelirOdemeIDComboBox);
            deger = "Gelir";

            conn.Close();

            ApartmanTextBox.Visible = true;
            label43.Visible = true;
            dataGridView1.Visible = true;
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
            dataGridView3.Visible = false;
        }

        public void GelirListele(DataGridView dgv)
        {
            MySqlCommand cmd2 = new MySqlCommand("SELECT g.GelirID, CONCAT(a.ApartmanAdi, ' - ', a.ApartmanAdres) AS ApartmanBilgi, g.GelirTarih, g.GelirTuruID, g.OdemeID FROM Gelir g INNER JOIN Apartman a ON g.ApartmanID = a.ApartmanID;", conn);
            MySqlDataAdapter da = new MySqlDataAdapter(cmd2);
            DataTable dt = new DataTable();
            da.Fill(dt);

            dgv.DataSource = dt;
            dataGridView2.DataSource = null;
            dataGridView3.DataSource = null;
        }

        private void OdemeButton_Click(object sender, EventArgs e)
        {
            ApartmanListele(dataGridView1);
            DaireComboBoxYukle(OdemeDaireIDComboBox);
            deger = "Ödeme";

            conn.Close();

            ApartmanTextBox.Visible = true;
            label43.Visible = true;
            dataGridView1.Visible = true;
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
            dataGridView3.Visible = true;
        }

        public void OdemeListele(DataGridView dgv)
        {
            MySqlCommand cmd2 = new MySqlCommand("select * from odeme", conn);
            MySqlDataAdapter da = new MySqlDataAdapter(cmd2);
            DataTable dt = new DataTable();
            da.Fill(dt);

            dgv.DataSource = dt;
            dataGridView2.DataSource = null;
            dataGridView3.DataSource = null;
        }

        private void PersonelButton_Click(object sender, EventArgs e)
        {
            conn.Open();
            ApartmanListele(dataGridView1);
            ApartmanComboBoxYukle(PersonelApartmanComboBox);
            deger = "Personel";

            conn.Close();

            ApartmanTextBox.Visible = true;
            label43.Visible = true;
            dataGridView1.Visible = true;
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
            dataGridView3.Visible = false;
        }

        public void PersonelListele(DataGridView dgv)
        {
            MySqlCommand cmd2 = new MySqlCommand("select * from personel", conn);
            MySqlDataAdapter da = new MySqlDataAdapter(cmd2);
            DataTable dt = new DataTable();
            da.Fill(dt);

            dgv.DataSource = dt;
            dataGridView2.DataSource = null;
            dataGridView3.DataSource = null;
        }

        private void GiderButton_Click(object sender, EventArgs e)
        {
            conn.Open();
            ApartmanListele(dataGridView1);
            GiderTuruComboBoxYukle(GiderGiderTuruIDComboBox);
            ApartmanComboBoxYukle(GiderApartmanComboBox);
            PersonelComboBoxYukle(GiderPersonelComboBox);
            deger = "Gider";

            conn.Close();

            ApartmanTextBox.Visible = true;
            label43.Visible = true;
            dataGridView1.Visible = true;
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
            dataGridView3.Visible = false;
        }

        public void GiderListele(DataGridView dgv)
        {
            MySqlCommand cmd2 = new MySqlCommand("SELECT g.GiderID, CONCAT(a.ApartmanAdi, ' - ', a.ApartmanAdres) AS ApartmanBilgi, g.GiderTarih, g.GiderTuruID, g.PersonelID FROM Gider g INNER JOIN Apartman a ON g.ApartmanID = a.ApartmanID;", conn);
            MySqlDataAdapter da = new MySqlDataAdapter(cmd2);
            DataTable dt = new DataTable();
            da.Fill(dt);

            dgv.DataSource = dt;
            dataGridView2.DataSource = null;
            dataGridView3.DataSource = null;
        }

        private void GiderTuruButton_Click(object sender, EventArgs e)
        {
            conn.Open();
            ApartmanListele(dataGridView1);
            ApartmanComboBoxYukle(GiderTuruApartmanComboBox);
            deger = "GiderTürü";

            conn.Close();

            ApartmanTextBox.Visible = true;
            label43.Visible = true;
            dataGridView1.Visible = true;
            dataGridView2.Visible = true;
            ApartmanGrup.Visible = false;
            DaireGrup.Visible = false;
            KisiGrup.Visible = false;
            GelirGrup.Visible = false;
            OdemeGrup.Visible = false;
            PersonelGrup.Visible = false;
            GiderGrup.Visible = false;
            GiderTuruGrup.Visible = true;
            GelirTuruGrup.Visible = false;
            dataGridView3.Visible = false;
        }

        public void GiderTuruListele(DataGridView dgv)
        {
            MySqlCommand cmd2 = new MySqlCommand("select * from giderturu", conn);
            MySqlDataAdapter da = new MySqlDataAdapter(cmd2);
            DataTable dt = new DataTable();
            da.Fill(dt);

            dgv.DataSource = dt;
            dataGridView2.DataSource = null;
            dataGridView3.DataSource = null;
        }

        private void GelirTuruButton_Click(object sender, EventArgs e)
        {
            conn.Open();
            ApartmanListele(dataGridView1);
            ApartmanComboBoxYukle(GelirTuruApartmanComboBox);
            deger = "GelirTürü";

            conn.Close();

            ApartmanTextBox.Visible = true;
            label43.Visible = true;
            dataGridView1.Visible = true;
            dataGridView2.Visible = true;
            ApartmanGrup.Visible = false;
            DaireGrup.Visible = false;
            KisiGrup.Visible = false;
            GelirGrup.Visible = false;
            OdemeGrup.Visible = false;
            PersonelGrup.Visible = false;
            GiderGrup.Visible = false;
            GiderTuruGrup.Visible = false;
            GelirTuruGrup.Visible = true;
            dataGridView3.Visible = false;
        }

        public void GelirTuruListele(DataGridView dgv)
        {
            MySqlCommand cmd2 = new MySqlCommand("select * from gelirturu", conn);
            MySqlDataAdapter da = new MySqlDataAdapter(cmd2);
            DataTable dt = new DataTable();
            da.Fill(dt);

            dgv.DataSource = dt;
            dataGridView2.DataSource = null;
            dataGridView3.DataSource = null;
        }

        private void ApartmanTextBox_TextChanged(object sender, EventArgs e)
        {
            MySqlDataAdapter da = new MySqlDataAdapter("SELECT * FROM apartman WHERE ApartmanAdi LIKE CONCAT('%', @prm1, '%')", conn);
            da.SelectCommand.Parameters.AddWithValue("@prm1", ApartmanTextBox.Text);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
        }

        public void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            dataGridView2.DataSource = null;
            dataGridView3.DataSource = null;

            if (deger == "Daire" || deger == "Kişi" || deger == "Ödeme")
            {
                int DaireSecilen = dataGridView1.SelectedCells[0].RowIndex;

                conn.Open();
                MySqlCommand da = new MySqlCommand("select * from daire where ApartmanID = @prm1", conn);
                da.Parameters.AddWithValue("@prm1", dataGridView1.Rows[DaireSecilen].Cells[0].Value.ToString());
                MySqlDataAdapter sda = new MySqlDataAdapter(da);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                dataGridView2.DataSource = dt;

                conn.Close();
            }

            if (deger == "Gelir")
            {
                int GelirSecilen = dataGridView1.SelectedCells[0].RowIndex;

                conn.Open();
                MySqlCommand cmd = new MySqlCommand("select * from gelir where ApartmanID = @prm1", conn);
                cmd.Parameters.AddWithValue("@prm1", dataGridView1.Rows[GelirSecilen].Cells[0].Value.ToString());
                MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridView2.DataSource = dt;

                conn.Close();
            }

            if (deger == "Personel")
            {
                int PersonelSecilen = dataGridView1.SelectedCells[0].RowIndex;

                conn.Open();
                MySqlCommand cmd = new MySqlCommand("select * from personel where ApartmanID = @prm1", conn);
                cmd.Parameters.AddWithValue("@prm1", dataGridView1.Rows[PersonelSecilen].Cells[0].Value.ToString());
                MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridView2.DataSource = dt;

                conn.Close();
            }

            if (deger == "Gider")
            {
                int GiderSecilen = dataGridView1.SelectedCells[0].RowIndex;

                conn.Open();
                MySqlCommand da = new MySqlCommand("select * from gider where ApartmanID = @prm1", conn);
                da.Parameters.AddWithValue("@prm1", dataGridView1.Rows[GiderSecilen].Cells[0].Value.ToString());
                MySqlDataAdapter sda = new MySqlDataAdapter(da);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                dataGridView2.DataSource = dt;

                conn.Close();
            }

            if (deger == "GiderTürü")
            {
                int GiderTuruSecilen = dataGridView1.SelectedCells[0].RowIndex;

                conn.Open();
                MySqlCommand da = new MySqlCommand("select * from giderturu where ApartmanID = @prm1", conn);
                da.Parameters.AddWithValue("@prm1", dataGridView1.Rows[GiderTuruSecilen].Cells[0].Value.ToString());
                MySqlDataAdapter sda = new MySqlDataAdapter(da);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                dataGridView2.DataSource = dt;

                conn.Close();
            }

            if (deger == "GelirTürü")
            {
                int GelirTuruSecilen = dataGridView1.SelectedCells[0].RowIndex;

                conn.Open();
                MySqlCommand da = new MySqlCommand("select * from gelirturu where ApartmanID = @prm1", conn);
                da.Parameters.AddWithValue("@prm1", dataGridView1.Rows[GelirTuruSecilen].Cells[0].Value.ToString());
                MySqlDataAdapter sda = new MySqlDataAdapter(da);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                dataGridView2.DataSource = dt;

                conn.Close();
            }
        }

        private void dataGridView2_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            dataGridView3.DataSource = null;

            if (deger == "Kişi")
            {
                int DaireSecilen = dataGridView2.SelectedCells[0].RowIndex;

                conn.Open();
                MySqlCommand cmd = new MySqlCommand("select * from kisi where DaireID = @prm1", conn);
                cmd.Parameters.AddWithValue("@prm1", dataGridView2.Rows[DaireSecilen].Cells[0].Value.ToString());
                MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridView3.DataSource = dt;

                conn.Close();
            }

            if (deger == "Ödeme")
            {
                int OdemeSecilen2 = dataGridView2.SelectedCells[0].RowIndex;

                conn.Open();
                MySqlCommand cmd = new MySqlCommand("select * from odeme where DaireID = @prm1", conn);
                cmd.Parameters.AddWithValue("@prm1", dataGridView2.Rows[OdemeSecilen2].Cells[0].Value.ToString());
                MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridView3.DataSource = dt;

                conn.Close();
            }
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

                ApartmanListele(dataGridView1);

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

                DaireListele(dataGridView2);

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
                KisiDaireIDComboBox.SelectedIndex = -1;

                KisiListele(dataGridView3);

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

                GelirListele(dataGridView2);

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
            MySqlDataAdapter da = new MySqlDataAdapter("SELECT OdemeID , CONCAT(OdemeID , ' - ' , OdemeTarih , ' - ' , OdemeTutar , ' - ' , OdemeTür , ' - ' , OdemeAciklama) AS OdemeBilgi FROM odeme", conn);
            DataTable dt = new DataTable();
            da.Fill(dt);

            OdemeKomboBox.DataSource = dt;
            OdemeKomboBox.DisplayMember = "OdemeBilgi";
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

                OdemeListele(dataGridView3);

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

                PersonelListele(dataGridView2);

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

                GiderListele(dataGridView2);

                conn.Close();
            }
        }

        public void GiderTuruComboBoxYukle(ComboBox GiderTuruComboBox)
        {
            MySqlDataAdapter da = new MySqlDataAdapter("SELECT GiderTuruID , CONCAT(GiderTuruID , ' - ' , GiderTuruTarih , ' - ' , GiderTuruAd , ' - ' , GiderTuruTutar) AS GiderTuruBilgi FROM giderturu", conn);
            DataTable dt = new DataTable();
            da.Fill(dt);

            GiderTuruComboBox.DataSource = dt;
            GiderTuruComboBox.DisplayMember = "GiderTuruBilgi";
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
            if (GiderTuruAdTextBox.Text == "" || GiderTuruTutarTextBox.Text == "" || GiderTuruAciklamaTextBox.Text == "" || GiderTuruApartmanComboBox.SelectedIndex == -1)
            {
                MessageBox.Show("Lüften boş bilgi bırakmayınız!", "Uyarı !", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                conn.Open();
                MySqlCommand cmd = new MySqlCommand("insert into giderturu (GiderTuruAd , GiderTuruAciklama , GiderTuruTarih , GiderTuruTutar , ApartmanID) values (@prm1 , @prm2 , @prm3 , @prm4 , @prm5)", conn);
                cmd.Parameters.AddWithValue("@prm1", GiderTuruAdTextBox.Text);
                cmd.Parameters.AddWithValue("@prm2", GiderTuruAciklamaTextBox.Text);
                cmd.Parameters.AddWithValue("@prm3", GiderTuruTarihDateTime.Value);
                cmd.Parameters.AddWithValue("@prm4", Convert.ToDouble(GiderTuruTutarTextBox.Text));
                cmd.Parameters.AddWithValue("@prm5", GiderTuruApartmanComboBox.SelectedValue);
                cmd.ExecuteNonQuery();

                MessageBox.Show("İşlem başarıyla tamamlandı.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                GiderTuruAdTextBox.Text = "";
                GiderTuruTutarTextBox.Text = "";
                GiderTuruAciklamaTextBox.Text = "";
                GiderTuruApartmanComboBox.SelectedIndex = -1;

                GiderTuruListele(dataGridView2);

                conn.Close();
            }
        }

        private void GelirTuruEkleButton_Click(object sender, EventArgs e)
        {
            if (GelirTuruAciklamaTextBox.Text == "" || GelirTuruAdTextBox.Text == "" || GelirTuruTutarTextBox.Text == "" || GelirTuruApartmanComboBox.SelectedIndex == -1)
            {
                MessageBox.Show("Lüften boş bilgi bırakmayınız!", "Uyarı !", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                conn.Open();
                MySqlCommand cmd = new MySqlCommand("insert into gelirturu (GelirTuruAd, GelirTuruAciklama, GelirTuruTarih, GelirTutar, ApartmanID) values (@prm1 , @prm2 , @prm3 , @prm4 , @prm5)", conn);
                cmd.Parameters.AddWithValue("@prm1", GelirTuruAdTextBox.Text);
                cmd.Parameters.AddWithValue("@prm2", GelirTuruAciklamaTextBox.Text);
                cmd.Parameters.AddWithValue("@prm3", GelirTuruDateTime.Value);
                cmd.Parameters.AddWithValue("@prm4", Convert.ToDouble(GelirTuruTutarTextBox.Text));
                cmd.Parameters.AddWithValue("@prm5", GelirTuruApartmanComboBox.SelectedValue);
                cmd.ExecuteNonQuery();

                MessageBox.Show("İşlem başarıyla tamamlandı.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                GelirTuruAciklamaTextBox.Text = "";
                GelirTuruAdTextBox.Text = "";
                GelirTuruTutarTextBox.Text = "";
                GelirTuruApartmanComboBox.SelectedIndex = -1;

                GelirTuruListele(dataGridView2);

                conn.Close();
            }
        }
    }
}
