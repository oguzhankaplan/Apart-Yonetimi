using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Sistem_Analizi_2___Apart_Yonetimi
{
    public partial class BilgiGuncelle : Form
    {
        BilgiEkle BilgiEkleFrm = new BilgiEkle();

        MySqlConnection conn = new MySqlConnection("SERVER=127.0.0.1;DATABASE=apart2;UID=root;PASSWORD=oguzhan*1903;");

        string deger = "";
        string kolonid = "";
        public BilgiGuncelle()
        {
            InitializeComponent();
        }

        private void BilgiGuncelle_Load(object sender, EventArgs e)
        {
            this.Size = new Size(1070, 620);

            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dataGridView2.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView2.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dataGridView3.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView3.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            this.BackColor = ColorTranslator.FromHtml("#132440");
            ApartmanGrupBox.BackColor = ColorTranslator.FromHtml("#3B9797");
            DaireGrupBox.BackColor = ColorTranslator.FromHtml("#3B9797");
            KisiGrupBox.BackColor = ColorTranslator.FromHtml("#3B9797");
            GelirGrupBox.BackColor = ColorTranslator.FromHtml("#3B9797");
            OdemeGrupBox.BackColor = ColorTranslator.FromHtml("#3B9797");
            PersonelGrupBox.BackColor = ColorTranslator.FromHtml("#3B9797");
            GiderGrupBox.BackColor = ColorTranslator.FromHtml("#3B9797");
            GiderTuruGrupBox.BackColor = ColorTranslator.FromHtml("#3B9797");
            GelirTuruGrupBox.BackColor = ColorTranslator.FromHtml("#3B9797");
            dataGridView1.BackgroundColor = ColorTranslator.FromHtml("#16476A");
            dataGridView2.BackgroundColor = ColorTranslator.FromHtml("#16476A");
            dataGridView3.BackgroundColor = ColorTranslator.FromHtml("#16476A");
            ApartmanButton.BackColor = ColorTranslator.FromHtml("#F1E9E9");
            DaireButton.BackColor = ColorTranslator.FromHtml("#F1E9E9");
            KisiButton.BackColor = ColorTranslator.FromHtml("#F1E9E9");
            GelirButton.BackColor = ColorTranslator.FromHtml("#F1E9E9");
            OdemeButton.BackColor = ColorTranslator.FromHtml("#F1E9E9");
            PersonelButton.BackColor = ColorTranslator.FromHtml("#F1E9E9");
            GiderButton.BackColor = ColorTranslator.FromHtml("#F1E9E9");
            GiderTuruButton.BackColor = ColorTranslator.FromHtml("#F1E9E9");
            GelirTuruButton.BackColor = ColorTranslator.FromHtml("#F1E9E9");

            dataGridView1.DataSource = null;
            ApartmanAraTextBox.Visible = false;
            label38.Visible = false;
            dataGridView1.Visible = false;
            dataGridView2.Visible = false;
            dataGridView3.Visible = false;
            ApartmanGrupBox.Visible = false;
            DaireGrupBox.Visible = false;
            KisiGrupBox.Visible = false;
            GelirGrupBox.Visible = false;
            OdemeGrupBox.Visible = false;
            PersonelGrupBox.Visible = false;
            GiderGrupBox.Visible = false;
            GiderTuruGrupBox.Visible = false;
            GelirTuruGrupBox.Visible = false;
        }

        private void ApartmanButton_Click(object sender, EventArgs e)
        {
            BilgiEkleFrm.ApartmanListele(dataGridView1);
            deger = "Apartman";
            dataGridView2.DataSource = null;
            dataGridView3.DataSource = null;
            ApartmanAraTextBox.Visible = true;
            label38.Visible = true;
            dataGridView1.Visible = true;
            dataGridView2.Visible = false;
            dataGridView3.Visible = false;
            ApartmanGrupBox.Visible = true;
            DaireGrupBox.Visible = false;
            KisiGrupBox.Visible = false;
            GelirGrupBox.Visible = false;
            OdemeGrupBox.Visible = false;
            PersonelGrupBox.Visible = false;
            GiderGrupBox.Visible = false;
            GiderTuruGrupBox.Visible = false;
            GelirTuruGrupBox.Visible = false;
        }

        private void DaireButton_Click(object sender, EventArgs e)
        {
            BilgiEkleFrm.ApartmanListele(dataGridView1);
            BilgiEkleFrm.ApartmanComboBoxYukle(DaireApartmanComboBox);
            deger = "Daire";
            dataGridView2.DataSource = null;
            dataGridView3.DataSource = null;
            ApartmanAraTextBox.Visible = true;
            label38.Visible = true;
            dataGridView1.Visible = true;
            dataGridView2.Visible = true;
            dataGridView3.Visible = false;
            ApartmanGrupBox.Visible = false;
            DaireGrupBox.Visible = true;
            KisiGrupBox.Visible = false;
            GelirGrupBox.Visible = false;
            OdemeGrupBox.Visible = false;
            PersonelGrupBox.Visible = false;
            GiderGrupBox.Visible = false;
            GiderTuruGrupBox.Visible = false;
            GelirTuruGrupBox.Visible = false;
        }

        private void KisiButton_Click(object sender, EventArgs e)
        {
            BilgiEkleFrm.ApartmanListele(dataGridView1);
            BilgiEkleFrm.DaireComboBoxYukle(KisiDaireComboBox);
            deger = "Kisi";
            dataGridView2.DataSource = null;
            dataGridView3.DataSource = null;
            ApartmanAraTextBox.Visible = true;
            label38.Visible = true;
            dataGridView1.Visible = true;
            dataGridView2.Visible = true;
            dataGridView3.Visible = true;
            ApartmanGrupBox.Visible = false;
            DaireGrupBox.Visible = false;
            KisiGrupBox.Visible = true;
            GelirGrupBox.Visible = false;
            OdemeGrupBox.Visible = false;
            PersonelGrupBox.Visible = false;
            GiderGrupBox.Visible = false;
            GiderTuruGrupBox.Visible = false;
            GelirTuruGrupBox.Visible = false;
        }

        private void GelirButton_Click(object sender, EventArgs e)
        {
            BilgiEkleFrm.ApartmanListele(dataGridView1);
            BilgiEkleFrm.ApartmanComboBoxYukle(GelirApartmanComboBox);
            BilgiEkleFrm.GelirTuruComboBoxYukle(GelirGelirTuruComboBox);
            BilgiEkleFrm.OdemeComboBoxYukle(GelirOdmeComboBox);
            deger = "Gelir";
            dataGridView2.DataSource = null;
            dataGridView3.DataSource = null;
            ApartmanAraTextBox.Visible = true;
            label38.Visible = true;
            dataGridView1.Visible = true;
            dataGridView2.Visible = true;
            dataGridView3.Visible = false;
            ApartmanGrupBox.Visible = false;
            DaireGrupBox.Visible = false;
            KisiGrupBox.Visible = false;
            GelirGrupBox.Visible = true;
            OdemeGrupBox.Visible = false;
            PersonelGrupBox.Visible = false;
            GiderGrupBox.Visible = false;
            GiderTuruGrupBox.Visible = false;
            GelirTuruGrupBox.Visible = false;
        }

        private void OdemeButton_Click(object sender, EventArgs e)
        {
            BilgiEkleFrm.ApartmanListele(dataGridView1);
            BilgiEkleFrm.DaireComboBoxYukle(OdemeDaireComboBox);
            deger = "Odeme";
            dataGridView2.DataSource = null;
            dataGridView3.DataSource = null;
            ApartmanAraTextBox.Visible = true;
            label38.Visible = true;
            dataGridView1.Visible = true;
            dataGridView2.Visible = true;
            dataGridView3.Visible = true;
            ApartmanGrupBox.Visible = false;
            DaireGrupBox.Visible = false;
            KisiGrupBox.Visible = false;
            GelirGrupBox.Visible = false;
            OdemeGrupBox.Visible = true;
            PersonelGrupBox.Visible = false;
            GiderGrupBox.Visible = false;
            GiderTuruGrupBox.Visible = false;
            GelirTuruGrupBox.Visible = false;
        }

        private void PersonelButton_Click(object sender, EventArgs e)
        {
            BilgiEkleFrm.ApartmanListele(dataGridView1);
            BilgiEkleFrm.ApartmanComboBoxYukle(PersonelApartmanComboBox);
            deger = "Personel";
            dataGridView2.DataSource = null;
            dataGridView3.DataSource = null;
            ApartmanAraTextBox.Visible = true;
            label38.Visible = true;
            dataGridView1.Visible = true;
            dataGridView2.Visible = true;
            dataGridView3.Visible = false;
            ApartmanGrupBox.Visible = false;
            DaireGrupBox.Visible = false;
            KisiGrupBox.Visible = false;
            GelirGrupBox.Visible = false;
            OdemeGrupBox.Visible = false;
            PersonelGrupBox.Visible = true;
            GiderGrupBox.Visible = false;
            GiderTuruGrupBox.Visible = false;
            GelirTuruGrupBox.Visible = false;
        }

        private void GiderButton_Click(object sender, EventArgs e)
        {
            BilgiEkleFrm.ApartmanListele(dataGridView1);
            BilgiEkleFrm.ApartmanComboBoxYukle(GiderApartmanComboBox);
            BilgiEkleFrm.PersonelComboBoxYukle(GiderPersonelComboBox);
            BilgiEkleFrm.GiderTuruComboBoxYukle(GiderGiderTuruComboBox);
            deger = "Gider";
            dataGridView2.DataSource = null;
            dataGridView3.DataSource = null;
            ApartmanAraTextBox.Visible = true;
            label38.Visible = true;
            dataGridView1.Visible = true;
            dataGridView2.Visible = true;
            dataGridView3.Visible = false;
            ApartmanGrupBox.Visible = false;
            DaireGrupBox.Visible = false;
            KisiGrupBox.Visible = false;
            GelirGrupBox.Visible = false;
            OdemeGrupBox.Visible = false;
            PersonelGrupBox.Visible = false;
            GiderGrupBox.Visible = true;
            GiderTuruGrupBox.Visible = false;
            GelirTuruGrupBox.Visible = false;
        }

        private void GiderTuruButton_Click(object sender, EventArgs e)
        {
            BilgiEkleFrm.ApartmanListele(dataGridView1);
            BilgiEkleFrm.ApartmanComboBoxYukle(GiderTuruApartmanComboBox);
            deger = "GiderTuru";
            dataGridView2.DataSource = null;
            dataGridView3.DataSource = null;
            ApartmanAraTextBox.Visible = true;
            label38.Visible = true;
            dataGridView1.Visible = true;
            dataGridView2.Visible = true;
            dataGridView3.Visible = false;
            ApartmanGrupBox.Visible = false;
            DaireGrupBox.Visible = false;
            KisiGrupBox.Visible = false;
            GelirGrupBox.Visible = false;
            OdemeGrupBox.Visible = false;
            PersonelGrupBox.Visible = false;
            GiderGrupBox.Visible = false;
            GiderTuruGrupBox.Visible = true;
            GelirTuruGrupBox.Visible = false;
        }

        private void GelirTuruButton_Click(object sender, EventArgs e)
        {
            BilgiEkleFrm.ApartmanListele(dataGridView1);
            BilgiEkleFrm.ApartmanComboBoxYukle(GelirTuruApartmanComboBox);
            deger = "GelirTuru";
            dataGridView2.DataSource = null;
            dataGridView3.DataSource = null;
            ApartmanAraTextBox.Visible = true;
            label38.Visible = true;
            dataGridView1.Visible = true;
            dataGridView2.Visible = true;
            dataGridView3.Visible = false;
            ApartmanGrupBox.Visible = false;
            DaireGrupBox.Visible = false;
            KisiGrupBox.Visible = false;
            GelirGrupBox.Visible = false;
            OdemeGrupBox.Visible = false;
            PersonelGrupBox.Visible = false;
            GiderGrupBox.Visible = false;
            GiderTuruGrupBox.Visible = false;
            GelirTuruGrupBox.Visible = true;
        }

        private void ApartmanAraTextBox_TextChanged_1(object sender, EventArgs e)
        {
            MySqlDataAdapter da = new MySqlDataAdapter("SELECT * FROM apartman WHERE ApartmanAdi LIKE CONCAT('%', @prm1, '%')", conn);
            da.SelectCommand.Parameters.AddWithValue("@prm1", ApartmanAraTextBox.Text);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            dataGridView2.DataSource = null;
            dataGridView3.DataSource = null;

            if (deger == "Apartman")
            {
                kolonid = dataGridView1.CurrentRow.Cells[0].Value.ToString();
                ApartmanAdiTextBox.Text = dataGridView1.CurrentRow.Cells[1].Value.ToString();
                ApartmanAdresTextBox.Text = dataGridView1.CurrentRow.Cells[2].Value.ToString();
            }

            if (deger == "Daire" || deger == "Kisi" || deger == "Odeme")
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

            if (deger == "GiderTuru")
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

            if (deger == "GelirTuru")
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

            if (deger == "Daire")
            {
                kolonid = dataGridView2.CurrentRow.Cells[0].Value.ToString();
                DaireNumaraTextBox.Text = dataGridView2.CurrentRow.Cells[1].Value.ToString();
                DaireKatTextBox.Text = dataGridView2.CurrentRow.Cells[2].Value.ToString();
                DaireSahiplikComboBox.Text = dataGridView2.CurrentRow.Cells[3].Value.ToString();
                DaireDurumComboBox.Text = dataGridView2.CurrentRow.Cells[4].Value.ToString();
                DaireApartmanComboBox.Text = dataGridView1.CurrentRow.Cells[1].Value.ToString() + " - " + dataGridView1.CurrentRow.Cells[2].Value.ToString();
            }

            if (deger == "Kisi")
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

            if (deger == "Gelir")
            {
                kolonid = dataGridView2.CurrentRow.Cells[0].Value.ToString();
                GelirDateTime.Text = dataGridView2.CurrentRow.Cells[1].Value.ToString();
                GelirApartmanComboBox.SelectedValue = dataGridView2.CurrentRow.Cells[2].Value.ToString();
                GelirGelirTuruComboBox.SelectedValue = dataGridView2.CurrentRow.Cells[3].Value.ToString();
                GelirOdmeComboBox.SelectedValue = dataGridView2.CurrentRow.Cells[4].Value.ToString();
            }

            if (deger == "Odeme")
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

            if (deger == "Personel")
            {
                kolonid = dataGridView2.CurrentRow.Cells[0].Value.ToString();
                PersonelAdiTextBox.Text = dataGridView2.CurrentRow.Cells[1].Value.ToString();
                PersonelSoyadiTextBox.Text = dataGridView2.CurrentRow.Cells[2].Value.ToString();
                PersonelGorevTextBox.Text = dataGridView2.CurrentRow.Cells[3].Value.ToString();
                PersonelMaasTextBox.Text = dataGridView2.CurrentRow.Cells[4].Value.ToString();
                PersonelApartmanComboBox.SelectedValue = dataGridView2.CurrentRow.Cells[5].Value.ToString();
            }

            if (deger == "Gider")
            {
                kolonid = dataGridView2.CurrentRow.Cells[0].Value.ToString();
                GiderDateTime.Text = dataGridView2.CurrentRow.Cells[1].Value.ToString();
                GiderApartmanComboBox.SelectedValue = dataGridView2.CurrentRow.Cells[2].Value.ToString();
                GiderPersonelComboBox.SelectedValue = dataGridView2.CurrentRow.Cells[3].Value.ToString();
                GiderGiderTuruComboBox.SelectedValue = dataGridView2.CurrentRow.Cells[4].Value.ToString();
            }

            if (deger == "GiderTuru")
            {
                kolonid = dataGridView2.CurrentRow.Cells[0].Value.ToString();
                GiderTuruAdTextBox.Text = dataGridView2.CurrentRow.Cells[1].Value.ToString();
                GiderTuruAciklamaTextBox.Text = dataGridView2.CurrentRow.Cells[2].Value.ToString();
                GiderTuruDateTime.Text = dataGridView2.CurrentRow.Cells[3].Value.ToString();
                GiderTuruTutarTextBox.Text = dataGridView2.CurrentRow.Cells[4].Value.ToString();
                GiderTuruApartmanComboBox.SelectedValue = dataGridView2.CurrentRow.Cells[5].Value.ToString();
            }

            if (deger == "GelirTuru")
            {
                kolonid = dataGridView2.CurrentRow.Cells[0].Value.ToString();
                GelirTuruAdTextBox.Text = dataGridView2.CurrentRow.Cells[1].Value.ToString();
                GelirTuruAciklamaTextBox.Text = dataGridView2.CurrentRow.Cells[2].Value.ToString();
                GelirTuruDateTime.Text = dataGridView2.CurrentRow.Cells[3].Value.ToString();
                GelirTuruTutarTextBox.Text = dataGridView2.CurrentRow.Cells[4].Value.ToString();
                GelirTuruApartmanComboBox.SelectedValue = dataGridView2.CurrentRow.Cells[5].Value.ToString();
            }
        }

        private void dataGridView3_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (deger == "Kisi")
            {
                kolonid = dataGridView3.CurrentRow.Cells[0].Value.ToString();
                KisiAdiTextBox.Text = dataGridView3.CurrentRow.Cells[1].Value.ToString();
                KisiSoyadiTextBox.Text = dataGridView3.CurrentRow.Cells[2].Value.ToString();
                KisiTelefonTextBox.Text = dataGridView3.CurrentRow.Cells[3].Value.ToString();
                KisiEmailTextBox.Text = dataGridView3.CurrentRow.Cells[4].Value.ToString();
                KisiTasinmaDateTime.Text = dataGridView3.CurrentRow.Cells[5].Value.ToString();
                KisiDaireComboBox.Text = dataGridView2.CurrentRow.Cells[0].Value.ToString();
            }

            if (deger == "Odeme")
            {
                kolonid = dataGridView3.CurrentRow.Cells[0].Value.ToString();
                OdemeDateTime.Text = dataGridView3.CurrentRow.Cells[1].Value.ToString();
                OdemeTutarTextBox.Text = dataGridView3.CurrentRow.Cells[2].Value.ToString();
                OdemeTurComboBox.Text = dataGridView3.CurrentRow.Cells[3].Value.ToString();
                OdemeAciklamaTextBox.Text = dataGridView3.CurrentRow.Cells[4].Value.ToString();
                OdemeDaireComboBox.Text = dataGridView2.CurrentRow.Cells[0].Value.ToString();
            }
        }

        private void ApartmanGuncelleButton_Click(object sender, EventArgs e)
        {
            if (kolonid == "" || kolonid == null)
            {
                MessageBox.Show("Lüften güncellenecek veriyi seçin!", "Uyarı !", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else if (ApartmanAdiTextBox.Text == "" || ApartmanAdresTextBox.Text == "")
            {
                MessageBox.Show("Lüften boş bilgi bırakmayınız!", "Uyarı !", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                conn.Open();
                MySqlCommand cmd = new MySqlCommand("update apartman set ApartmanAdi = @prm1 , ApartmanAdres = @prm2 where ApartmanID = @prm3", conn);
                cmd.Parameters.AddWithValue("@prm1", ApartmanAdiTextBox.Text);
                cmd.Parameters.AddWithValue("@prm2", ApartmanAdresTextBox.Text);
                cmd.Parameters.AddWithValue("@prm3", dataGridView1.CurrentRow.Cells[0].Value);
                cmd.ExecuteNonQuery();
                conn.Close();
                MessageBox.Show("İşlem başarıyla tamamlandı.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                BilgiEkleFrm.ApartmanListele(dataGridView1);
                ApartmanAdiTextBox.Text = "";
                ApartmanAdresTextBox.Text = "";
                conn.Close();
            }
        }

        private void DaireGuncelleButton_Click(object sender, EventArgs e)
        {
            if (kolonid == "" || kolonid == null)
            {
                MessageBox.Show("Lüften güncellenecek veriyi seçin!", "Uyarı !", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else if (DaireNumaraTextBox.Text == "" || DaireKatTextBox.Text == "" || DaireSahiplikComboBox.SelectedIndex == -1 || DaireDurumComboBox.SelectedIndex == -1 || DaireApartmanComboBox.SelectedIndex == -1)
            {
                MessageBox.Show("Lüften boş bilgi bırakmayınız!", "Uyarı !", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                conn.Open();
                MySqlCommand cmd = new MySqlCommand("update daire set DaireNumara = @prm1 , DaireKat = @prm2 , DaireSahiplik = @prm3 , DaireDurum = @prm4 , ApartmanID = @prm5 where DaireID = @prm6" , conn);
                cmd.Parameters.AddWithValue("@prm1", Convert.ToInt32(DaireNumaraTextBox.Text));
                cmd.Parameters.AddWithValue("@prm2" , Convert.ToInt32(DaireKatTextBox.Text));
                cmd.Parameters.AddWithValue("@prm3", DaireSahiplikComboBox.Text);
                cmd.Parameters.AddWithValue("@prm4", DaireDurumComboBox.Text);
                cmd.Parameters.AddWithValue("@prm5" , DaireApartmanComboBox.SelectedValue);
                cmd.Parameters.AddWithValue("@prm6", dataGridView2.CurrentRow.Cells[0].Value);
                cmd.ExecuteNonQuery();
                MessageBox.Show("İşlem başarıyla tamamlandı.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DaireNumaraTextBox.Text = "";
                DaireKatTextBox.Text = "";
                DaireSahiplikComboBox.SelectedIndex = -1;
                DaireDurumComboBox.SelectedIndex  = -1;
                DaireApartmanComboBox.SelectedIndex = -1;
                BilgiEkleFrm.DaireListele(dataGridView2);
                conn.Close();
            }
        }

        private void KisiGuncelleButton_Click(object sender, EventArgs e)
        {
            if (kolonid == "" || kolonid == null)
            {
                MessageBox.Show("Lüften güncellenecek veriyi seçin!", "Uyarı !", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else if (KisiAdiTextBox.Text == "" || KisiSoyadiTextBox.Text == "" || KisiTelefonTextBox.Text == "" || KisiEmailTextBox.Text == "" || KisiDaireComboBox.SelectedIndex == -1)
            {
                MessageBox.Show("Lüften boş bilgi bırakmayınız!", "Uyarı !", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                conn.Open();
                MySqlCommand cmd = new MySqlCommand("update kisi set KisiAd = @prm1 , KisiSoyad = @prm2 , KisiTelefon = @prm3 , KisiEmail = @prm4 , KisiTasinmaTarihi = @prm5 , DaireID = @prm6 where KisiID = @prm7", conn);
                cmd.Parameters.AddWithValue("@prm1", KisiAdiTextBox.Text);
                cmd.Parameters.AddWithValue("@prm2", KisiSoyadiTextBox.Text);
                cmd.Parameters.AddWithValue("@prm3", KisiTelefonTextBox.Text);
                cmd.Parameters.AddWithValue("@prm4", KisiEmailTextBox.Text);
                cmd.Parameters.AddWithValue("@prm5", KisiTasinmaDateTime.Value);
                cmd.Parameters.AddWithValue("@prm6", KisiDaireComboBox.SelectedValue);
                cmd.Parameters.AddWithValue("@prm7", dataGridView3.CurrentRow.Cells[0].Value);
                cmd.ExecuteNonQuery();
                MessageBox.Show("İşlem başarıyla tamamlandı.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                KisiAdiTextBox.Text = "";
                KisiSoyadiTextBox.Text = "";
                KisiTelefonTextBox.Text = "";
                KisiEmailTextBox.Text = "";
                KisiDaireComboBox.SelectedIndex = -1;
                BilgiEkleFrm.KisiListele(dataGridView3);
                conn.Close();
            }
        }

        private void GelirGuncelleButton_Click(object sender, EventArgs e)
        {
            if (kolonid == "" || kolonid == null)
            {
                MessageBox.Show("Lüften güncellenecek veriyi seçin!", "Uyarı !", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else if (GelirApartmanComboBox.SelectedIndex == -1 || GelirGelirTuruComboBox.SelectedIndex == -1 || GelirOdmeComboBox.SelectedIndex == -1)
            {
                MessageBox.Show("Lüften boş bilgi bırakmayınız!", "Uyarı !", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                conn.Open();
                MySqlCommand cmd = new MySqlCommand("update gelir set GelirTarih = @prm1 , ApartmanID = @prm2 , GelirTuruID = @prm3 , OdemeID = @prm4 where GelirID = @prm5", conn);
                cmd.Parameters.AddWithValue("@prm1", GelirDateTime.Value);
                cmd.Parameters.AddWithValue("@prm2", GelirApartmanComboBox.SelectedValue);
                cmd.Parameters.AddWithValue("@prm3", GelirGelirTuruComboBox.SelectedValue);
                cmd.Parameters.AddWithValue("@prm4", GelirOdmeComboBox.SelectedValue);
                cmd.Parameters.AddWithValue("@prm5", dataGridView2.CurrentRow.Cells[0].Value);
                cmd.ExecuteNonQuery();
                MessageBox.Show("İşlem başarıyla tamamlandı.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                GelirApartmanComboBox.SelectedIndex = -1;
                GelirGelirTuruComboBox.SelectedIndex = -1;
                GelirOdmeComboBox.SelectedIndex = -1;
                BilgiEkleFrm.GelirListele(dataGridView2);
                conn.Close();
            }
        }

        private void OdemeGuncelleButton_Click(object sender, EventArgs e)
        {
            if (kolonid == "" || kolonid == null)
            {
                MessageBox.Show("Lüften güncellenecek veriyi seçin!", "Uyarı !", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else if (OdemeTutarTextBox.Text == "" || OdemeTurComboBox.SelectedIndex == -1 || OdemeAciklamaTextBox.Text == "" || OdemeDaireComboBox.SelectedIndex == -1)
            {
                MessageBox.Show("Lüften boş bilgi bırakmayınız!", "Uyarı !", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                conn.Open();
                MySqlCommand cmd = new MySqlCommand("update odeme set OdemeTarih = @prm1 , OdemeTutar = @prm2 , OdemeTür = @prm3 , OdemeAciklama = @prm4 , DaireID = @prm5 where OdemeID = @prm6" , conn);
                cmd.Parameters.AddWithValue("@prm1", OdemeDateTime.Value);
                cmd.Parameters.AddWithValue("@prm2", Convert.ToDouble(OdemeTutarTextBox.Text));
                cmd.Parameters.AddWithValue("@prm3", OdemeTurComboBox.Text);
                cmd.Parameters.AddWithValue("@prm4", OdemeAciklamaTextBox.Text);
                cmd.Parameters.AddWithValue("@prm5", OdemeDaireComboBox.SelectedValue);
                cmd.Parameters.AddWithValue("@prm6", dataGridView3.CurrentRow.Cells[0].Value);
                cmd.ExecuteNonQuery();
                MessageBox.Show("İşlem başarıyla tamamlandı.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                OdemeTutarTextBox.Text = "";
                OdemeTurComboBox.SelectedIndex = -1;
                OdemeAciklamaTextBox.Text = "";
                OdemeDaireComboBox.SelectedIndex = -1;
                BilgiEkleFrm.OdemeListele(dataGridView3);
                conn.Close();
            }
        }

        private void PersonelGuncelleButton_Click(object sender, EventArgs e)
        {
            if (kolonid == "" || kolonid == null)
            {
                MessageBox.Show("Lüften güncellenecek veriyi seçin!", "Uyarı !", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else if (PersonelAdiTextBox.Text == "" || PersonelSoyadiTextBox.Text == "" || PersonelGorevTextBox.Text == "" || PersonelMaasTextBox.Text == "" || PersonelApartmanComboBox.SelectedIndex == -1)
            {
                MessageBox.Show("Lüften boş bilgi bırakmayınız!", "Uyarı !", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                conn.Open();
                MySqlCommand cmd = new MySqlCommand("update personel set PersonelAd = @prm1 , PersonelSoyad = @prm2 , PersonelGörev = @prm3 , PersonelMaas = @prm4 , ApartmanID = @prm5 where PersonelID = @prm6", conn);
                cmd.Parameters.AddWithValue("@prm1", PersonelAdiTextBox.Text);
                cmd.Parameters.AddWithValue("@prm2", PersonelSoyadiTextBox.Text);
                cmd.Parameters.AddWithValue("@prm3", PersonelGorevTextBox.Text);
                cmd.Parameters.AddWithValue("@prm4", Convert.ToDouble(PersonelMaasTextBox.Text));
                cmd.Parameters.AddWithValue("@prm5", PersonelApartmanComboBox.SelectedValue);
                cmd.Parameters.AddWithValue("@prm6", dataGridView2.CurrentRow.Cells[0].Value);
                cmd.ExecuteNonQuery();
                MessageBox.Show("İşlem başarıyla tamamlandı.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                PersonelAdiTextBox.Text = "";
                PersonelSoyadiTextBox.Text = "";
                PersonelGorevTextBox.Text = "";
                PersonelMaasTextBox.Text = "";
                PersonelApartmanComboBox.SelectedIndex = -1;
                BilgiEkleFrm.PersonelListele(dataGridView2);
                conn.Close();
            }
        }

        private void GiderGuncelleButton_Click(object sender, EventArgs e)
        {
            if (kolonid == "" || kolonid == null)
            {
                MessageBox.Show("Lüften güncellenecek veriyi seçin!", "Uyarı !", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else if (GiderApartmanComboBox.SelectedIndex == -1 || GiderPersonelComboBox.SelectedIndex == -1 || GiderGiderTuruComboBox.SelectedIndex == -1)
            {
                MessageBox.Show("Lüften boş bilgi bırakmayınız!", "Uyarı !", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                conn.Open();
                MySqlCommand cmd = new MySqlCommand("update gider set GiderTarih = @prm1 , ApartmanID = @prm2 , PersonelID = @prm3 , GiderTuruID = @prm4 where GiderID = @prm5", conn);
                cmd.Parameters.AddWithValue("@prm1", GiderDateTime.Value);
                cmd.Parameters.AddWithValue("@prm2", GiderApartmanComboBox.SelectedValue);
                cmd.Parameters.AddWithValue("@prm3", GiderPersonelComboBox.SelectedValue);
                cmd.Parameters.AddWithValue("@prm4", GiderGiderTuruComboBox.SelectedValue);
                cmd.Parameters.AddWithValue("@prm5", dataGridView2.CurrentRow.Cells[0].Value);
                cmd.ExecuteNonQuery();
                MessageBox.Show("İşlem başarıyla tamamlandı.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                GiderApartmanComboBox.SelectedIndex = -1;
                GiderPersonelComboBox.SelectedIndex = -1;
                GiderGiderTuruComboBox.SelectedIndex = -1;
                BilgiEkleFrm.GiderListele(dataGridView2);
                conn.Close();
            }
        }

        private void GiderTuruGuncelleButton_Click(object sender, EventArgs e)
        {
            if (kolonid == "" || kolonid == null)
            {
                MessageBox.Show("Lüften güncellenecek veriyi seçin!", "Uyarı !", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else if (GiderTuruAdTextBox.Text == "" || GiderTuruAciklamaTextBox.Text == "" || GiderTuruTutarTextBox.Text == "" || GiderTuruApartmanComboBox.SelectedIndex == -1)
            {
                MessageBox.Show("Lüften boş bilgi bırakmayınız!", "Uyarı !", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            conn.Open();
            MySqlCommand cmd = new MySqlCommand("update giderturu set GiderTuruAd = @prm1 , GiderTuruAciklama = @prm2 , GiderTuruTarih = @prm3 , GiderTuruTutar = @prm4 , ApartmanID = @prm5 where GiderTuruID = @prm6", conn);
            cmd.Parameters.AddWithValue("@prm1", GiderTuruAdTextBox.Text);
            cmd.Parameters.AddWithValue("@prm2", GiderTuruAciklamaTextBox.Text);
            cmd.Parameters.AddWithValue("@prm3", GiderTuruDateTime.Value);
            cmd.Parameters.AddWithValue("@prm4", Convert.ToDouble(GiderTuruTutarTextBox.Text));
            cmd.Parameters.AddWithValue("@prm5", GiderTuruApartmanComboBox.SelectedValue);
            cmd.Parameters.AddWithValue("@prm6", dataGridView2.CurrentRow.Cells[0].Value);
            cmd.ExecuteNonQuery();
            MessageBox.Show("İşlem başarıyla tamamlandı.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            GiderTuruAdTextBox.Text = "";
            GiderTuruAciklamaTextBox.Text = "";
            GiderTuruTutarTextBox.Text = "";
            GiderTuruApartmanComboBox.SelectedIndex = -1;
            BilgiEkleFrm.GiderTuruListele(dataGridView2);
            conn.Close();
        }

        private void GelirTuruGuncelleButton_Click(object sender, EventArgs e)
        {
            if (kolonid == "" || kolonid == null)
            {
                MessageBox.Show("Lüften güncellenecek veriyi seçin!", "Uyarı !", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else if (GelirTuruAdTextBox.Text == "" || GelirTuruAciklamaTextBox.Text == "" || GelirTuruTutarTextBox.Text == "" || GelirTuruApartmanComboBox.SelectedIndex == -1)
            {
                MessageBox.Show("Lüften boş bilgi bırakmayınız!", "Uyarı !", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            conn.Open();
            MySqlCommand cmd = new MySqlCommand("update gelirturu set GelirTuruAd = @prm1 , GelirTuruAciklama = @prm2 , GelirTuruTarih = @prm3 , GelirTutar = @prm4 , ApartmanID = @prm5 where GelirTuruID = @prm6", conn);
            cmd.Parameters.AddWithValue("@prm1", GelirTuruAdTextBox.Text);
            cmd.Parameters.AddWithValue("@prm2", GelirTuruAciklamaTextBox.Text);
            cmd.Parameters.AddWithValue("@prm3", GelirTuruDateTime.Value);
            cmd.Parameters.AddWithValue("@prm4", Convert.ToDouble(GelirTuruTutarTextBox.Text));
            cmd.Parameters.AddWithValue("@prm5", GelirTuruApartmanComboBox.SelectedValue);
            cmd.Parameters.AddWithValue("@prm6", dataGridView2.CurrentRow.Cells[0].Value);
            cmd.ExecuteNonQuery();
            MessageBox.Show("İşlem başarıyla tamamlandı.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            GelirTuruAdTextBox.Text = "";
            GelirTuruAciklamaTextBox.Text = "";
            GelirTuruTutarTextBox.Text = "";
            GelirTuruApartmanComboBox.SelectedIndex = -1;
            BilgiEkleFrm.GelirTuruListele(dataGridView2);
            conn.Close();
        }
    }
}
