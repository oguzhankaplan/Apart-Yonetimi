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
    public partial class BilgiSil : Form
    {
        BilgiEkle BilgiEkleFrm = new BilgiEkle();
        public BilgiSil()
        {
            InitializeComponent();
        }

        MySqlConnection conn = new MySqlConnection("SERVER=127.0.0.1;DATABASE=apart2;UID=root;PASSWORD=oguzhan*1903;");

        string deger = "";
        private void BilgiSil_Load(object sender, EventArgs e)
        {
            this.Size = new Size(950, 600);

            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dataGridView2.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView2.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dataGridView3.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView3.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            this.BackColor = ColorTranslator.FromHtml("#9A3F3F");
            dataGridView1.BackgroundColor = ColorTranslator.FromHtml("#E6CFA9");
            dataGridView2.BackgroundColor = ColorTranslator.FromHtml("#E6CFA9");
            dataGridView3.BackgroundColor = ColorTranslator.FromHtml("#E6CFA9");
            ApartmanButton.BackColor = ColorTranslator.FromHtml("#F1E9E9");
            DaireButton.BackColor = ColorTranslator.FromHtml("#F1E9E9");
            KisiButton.BackColor = ColorTranslator.FromHtml("#F1E9E9");
            GelirButton.BackColor = ColorTranslator.FromHtml("#F1E9E9");
            OdemeButton.BackColor = ColorTranslator.FromHtml("#F1E9E9");
            PersonelButton.BackColor = ColorTranslator.FromHtml("#F1E9E9");
            GiderButton.BackColor = ColorTranslator.FromHtml("#F1E9E9");
            GiderTuruButton.BackColor = ColorTranslator.FromHtml("#F1E9E9");
            GelirTuruButton.BackColor = ColorTranslator.FromHtml("#F1E9E9");

            dataGridView1.Visible = false;
            dataGridView2.Visible = false;
            dataGridView3.Visible = false;
            label1.Visible = false;
            ApartmanTextBox.Visible = false;
        }

        private void ApartmanButton_Click(object sender, EventArgs e)
        {
            BilgiEkleFrm.ApartmanListele(dataGridView1);
            deger = "Apartman";
            dataGridView1.ContextMenuStrip = contextMenuStrip1;
            dataGridView1 .Visible = true;
            dataGridView2.Visible = false;
            dataGridView3.Visible = false;
            label1.Visible = true;
            ApartmanTextBox.Visible = true;
        }

        private void DaireButton_Click(object sender, EventArgs e)
        {
            BilgiEkleFrm.ApartmanListele(dataGridView1);
            deger = "Daire";
            dataGridView1.ContextMenuStrip = null;
            dataGridView2.ContextMenuStrip = contextMenuStrip1;
            dataGridView1.Visible = true;
            dataGridView2.Visible = true;
            dataGridView3.Visible = false;
            dataGridView2.DataSource = null;
            label1.Visible = true;
            ApartmanTextBox.Visible = true;
        }

        private void KisiButton_Click(object sender, EventArgs e)
        {
            BilgiEkleFrm.ApartmanListele(dataGridView1);
            deger = "Kişi";
            dataGridView1.ContextMenuStrip = null;
            dataGridView2.ContextMenuStrip = null;
            dataGridView3.ContextMenuStrip = contextMenuStrip1;
            dataGridView1.Visible = true;
            dataGridView2.Visible = true;
            dataGridView3.Visible = true;
            dataGridView2.DataSource = null;
            dataGridView3.DataSource = null;
            label1.Visible = true;
            ApartmanTextBox.Visible = true;
        }

        private void GelirButton_Click(object sender, EventArgs e)
        {
            BilgiEkleFrm.ApartmanListele(dataGridView1);
            deger = "Gelir";
            dataGridView1.ContextMenuStrip = null;
            dataGridView2.ContextMenuStrip = contextMenuStrip1;
            dataGridView1.Visible = true;
            dataGridView2.Visible = true;
            dataGridView3.Visible = false;
            dataGridView2.DataSource = null;
            label1.Visible = true;
            ApartmanTextBox.Visible = true;
        }

        private void OdemeButton_Click(object sender, EventArgs e)
        {
            BilgiEkleFrm.ApartmanListele(dataGridView1);
            deger = "Odeme";
            dataGridView1.ContextMenuStrip = null;
            dataGridView2.ContextMenuStrip = null;
            dataGridView3.ContextMenuStrip = contextMenuStrip1;
            dataGridView1.Visible = true;
            dataGridView2.Visible = true;
            dataGridView3.Visible = true;
            dataGridView2.DataSource = null;
            dataGridView3.DataSource = null;
            label1.Visible = true;
            ApartmanTextBox.Visible = true;
        }

        private void PersonelButton_Click(object sender, EventArgs e)
        {
            BilgiEkleFrm.ApartmanListele(dataGridView1);
            deger = "Personel";
            dataGridView1.ContextMenuStrip = null;
            dataGridView2.ContextMenuStrip = contextMenuStrip1;
            dataGridView1.Visible = true;
            dataGridView2.Visible = true;
            dataGridView3.Visible = false;
            dataGridView2.DataSource = null;
            label1.Visible = true;
            ApartmanTextBox.Visible = true;
        }

        private void GiderButton_Click(object sender, EventArgs e)
        {
            BilgiEkleFrm.ApartmanListele(dataGridView1);
            deger = "Gider";
            dataGridView1.ContextMenuStrip = null;
            dataGridView2.ContextMenuStrip = contextMenuStrip1;
            dataGridView1.Visible = true;
            dataGridView2.Visible = true;
            dataGridView3.Visible = false;
            dataGridView2.DataSource = null;
            label1.Visible = true;
            ApartmanTextBox.Visible = true;
        }

        private void GiderTuruButton_Click(object sender, EventArgs e)
        {
            BilgiEkleFrm.ApartmanListele(dataGridView1);
            deger = "GiderTuru";
            dataGridView1.ContextMenuStrip = null;
            dataGridView2.ContextMenuStrip = contextMenuStrip1;
            dataGridView1.Visible = true;
            dataGridView2.Visible = true;
            dataGridView3.Visible = false;
            dataGridView2.DataSource = null;
            label1.Visible = true;
            ApartmanTextBox.Visible = true;
        }

        private void GelirTuruButton_Click(object sender, EventArgs e)
        {
            BilgiEkleFrm.ApartmanListele(dataGridView1);
            deger = "GelirTuru";
            dataGridView1.ContextMenuStrip = null;
            dataGridView2.ContextMenuStrip = contextMenuStrip1;
            dataGridView1.Visible = true;
            dataGridView2.Visible = true;
            dataGridView3.Visible = false;
            dataGridView2.DataSource = null;
            label1.Visible = true;
            ApartmanTextBox.Visible = true;
        }

        private void ApartmanTextBox_TextChanged(object sender, EventArgs e)
        {
            MySqlDataAdapter da = new MySqlDataAdapter("SELECT * FROM apartman WHERE ApartmanAdi LIKE CONCAT('%', @prm1, '%')", conn);
            da.SelectCommand.Parameters.AddWithValue("@prm1", ApartmanTextBox.Text);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            dataGridView2.DataSource = null;
            dataGridView3.DataSource = null;

            if (deger == "Daire" || deger == "Kişi")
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
                MySqlCommand da = new MySqlCommand("select * from gelir where ApartmanID = @prm1", conn);
                da.Parameters.AddWithValue("@prm1", dataGridView1.Rows[GelirSecilen].Cells[0].Value.ToString());
                MySqlDataAdapter sda = new MySqlDataAdapter(da);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                dataGridView2.DataSource = dt;

                conn.Close();
            }

            if (deger == "Odeme")
            {
                int OdemeSecilen = dataGridView1.SelectedCells[0].RowIndex;

                conn.Open();
                MySqlCommand cmd = new MySqlCommand("select * from daire where ApartmanID = @prm1", conn);
                cmd.Parameters.AddWithValue("@prm1", dataGridView1.Rows[OdemeSecilen].Cells[0].Value.ToString());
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
        }

        private void sİLToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DialogResult sonuc = MessageBox.Show("Bu kaydı silmek istiyor musunuz?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (deger == "Apartman")
            {
                if (sonuc == DialogResult.Yes)
                {
                    int id = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["ApartmanID"].Value);

                    conn.Open();

                    MySqlCommand cmd9 = new MySqlCommand(@"DELETE k FROM kisi k INNER JOIN daire d ON k.DaireID = d.DaireID WHERE d.ApartmanID = @id", conn);
                    cmd9.Parameters.AddWithValue("@id", id);
                    cmd9.ExecuteNonQuery();

                    // 2. odeme
                    MySqlCommand cmd2 = new MySqlCommand(
                    @"DELETE o FROM odeme o INNER JOIN daire d ON o.DaireID = d.DaireID WHERE d.ApartmanID = @id", conn);
                    cmd2.Parameters.AddWithValue("@id", id);
                    cmd2.ExecuteNonQuery();

                    // 3. gider
                    MySqlCommand cmd4 = new MySqlCommand(
                    "DELETE FROM gider WHERE ApartmanID=@id", conn);
                    cmd4.Parameters.AddWithValue("@id", id);
                    cmd4.ExecuteNonQuery();

                    // 4. gelir
                    MySqlCommand cmd3 = new MySqlCommand(
                    "DELETE FROM gelir WHERE ApartmanID=@id", conn);
                    cmd3.Parameters.AddWithValue("@id", id);
                    cmd3.ExecuteNonQuery();

                    // 5. personel
                    MySqlCommand cmd5 = new MySqlCommand(
                    "DELETE FROM personel WHERE ApartmanID=@id", conn);
                    cmd5.Parameters.AddWithValue("@id", id);
                    cmd5.ExecuteNonQuery();

                    // 6. 🔥 DAİRE (eksik olan buydu!)
                    MySqlCommand cmdDaire = new MySqlCommand(
                    "DELETE FROM daire WHERE ApartmanID=@id", conn);
                    cmdDaire.Parameters.AddWithValue("@id", id);
                    cmdDaire.ExecuteNonQuery();

                    MySqlCommand cmd8 = new MySqlCommand(
                    "DELETE FROM gelirturu WHERE ApartmanID=@id", conn);
                    cmd8.Parameters.AddWithValue("@id", id);
                    cmd8.ExecuteNonQuery();

                    MySqlCommand cmd7 = new MySqlCommand(
                    "DELETE FROM giderturu WHERE ApartmanID=@id", conn);
                    cmd7.Parameters.AddWithValue("@id", id);
                    cmd7.ExecuteNonQuery();

                    // 7. apartman
                    MySqlCommand cmd = new MySqlCommand(
                    "DELETE FROM apartman WHERE ApartmanID=@id", conn);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();

                    dataGridView1.Rows.RemoveAt(dataGridView1.SelectedRows[0].Index);

                    MessageBox.Show("Kayıt silindi", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    
                    conn.Close();
                }
            }

            if (deger == "Daire")
            {
                if (sonuc == DialogResult.Yes)
                {
                    int id = Convert.ToInt32(dataGridView2.SelectedRows[0].Cells["DaireID"].Value);

                    conn.Open();

                    MySqlCommand cmd2 = new MySqlCommand("DELETE FROM kisi WHERE DaireID=@id", conn);
                    cmd2.Parameters.AddWithValue("@id", id);
                    cmd2.ExecuteNonQuery();

                    MySqlCommand cmd3 = new MySqlCommand("DELETE FROM odeme WHERE DaireID=@id", conn);
                    cmd3.Parameters.AddWithValue("@id", id);
                    cmd3.ExecuteNonQuery();

                    MySqlCommand cmd = new MySqlCommand("DELETE FROM daire WHERE DaireID=@id", conn);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();

                    dataGridView2.Rows.RemoveAt(dataGridView2.SelectedRows[0].Index);

                    MessageBox.Show("Kayıt silindi", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    conn.Close();
                }
            }

            if (deger == "Kişi")
            {
                if (sonuc == DialogResult.Yes)
                {
                    int id = Convert.ToInt32(dataGridView3.SelectedRows[0].Cells["KisiID"].Value);

                    conn.Open();

                    MySqlCommand cmd = new MySqlCommand("DELETE FROM kisi WHERE KisiID=@id", conn);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();

                    dataGridView3.Rows.RemoveAt(dataGridView3.SelectedRows[0].Index);

                    MessageBox.Show("Kayıt silindi", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    conn.Close();
                }
            }

            if (deger == "Gelir")
            {
                if (sonuc == DialogResult.Yes)
                {
                    int id = Convert.ToInt32(dataGridView2.SelectedRows[0].Cells["GelirID"].Value);

                    conn.Open();

                    MySqlCommand cmd = new MySqlCommand("DELETE FROM gelir WHERE GelirID=@id", conn);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();

                    dataGridView2.Rows.RemoveAt(dataGridView2.SelectedRows[0].Index);

                    MessageBox.Show("Kayıt silindi", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    conn.Close();
                }
            }

            if (deger == "Odeme")
            {
                if (sonuc == DialogResult.Yes)
                {
                    int id = Convert.ToInt32(dataGridView3.SelectedRows[0].Cells["OdemeID"].Value);

                    conn.Open();

                    MySqlCommand cmd = new MySqlCommand("DELETE FROM gelir WHERE OdemeID=@id", conn);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();

                    MySqlCommand cmd2 = new MySqlCommand("DELETE FROM Odeme WHERE OdemeID=@id", conn);
                    cmd2.Parameters.AddWithValue("@id", id);
                    cmd2.ExecuteNonQuery();

                    dataGridView3.Rows.RemoveAt(dataGridView3.SelectedRows[0].Index);

                    MessageBox.Show("Kayıt silindi", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    conn.Close();
                }
            }

            if (deger == "Personel")
            {
                if (sonuc == DialogResult.Yes)
                {
                    int id = Convert.ToInt32(dataGridView2.SelectedRows[0].Cells["PersonelID"].Value);

                    conn.Open();

                    MySqlCommand cmd = new MySqlCommand("DELETE FROM gider WHERE PersonelID=@id", conn);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();

                    MySqlCommand cmd2 = new MySqlCommand("DELETE FROM personel WHERE PersonelID=@id", conn);
                    cmd2.Parameters.AddWithValue("@id", id);
                    cmd2.ExecuteNonQuery();

                    dataGridView2.Rows.RemoveAt(dataGridView2.SelectedRows[0].Index);

                    MessageBox.Show("Kayıt silindi", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    conn.Close();
                }
            }

            if (deger == "Gider")
            {
                if (sonuc == DialogResult.Yes)
                {
                    int id = Convert.ToInt32(dataGridView2.SelectedRows[0].Cells["GiderID"].Value);

                    conn.Open();

                    MySqlCommand cmd = new MySqlCommand("DELETE FROM gider WHERE GiderID=@id", conn);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();

                    dataGridView2.Rows.RemoveAt(dataGridView2.SelectedRows[0].Index);

                    MessageBox.Show("Kayıt silindi", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    conn.Close();
                }
            }

            if (deger == "GiderTuru")
            {
                if (sonuc == DialogResult.Yes)
                {
                    int id = Convert.ToInt32(dataGridView2.SelectedRows[0].Cells["GiderTuruID"].Value);

                    conn.Open();

                    MySqlCommand cmd = new MySqlCommand("DELETE FROM gider WHERE GiderTuruID=@id", conn);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();

                    MySqlCommand cmd2 = new MySqlCommand("DELETE FROM giderturu WHERE GiderTuruID=@id", conn);
                    cmd2.Parameters.AddWithValue("@id", id);
                    cmd2.ExecuteNonQuery();

                    dataGridView2.Rows.RemoveAt(dataGridView2.SelectedRows[0].Index);

                    MessageBox.Show("Kayıt silindi", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    conn.Close();
                }
            }

            if (deger == "GelirTuru")
            {
                if (sonuc == DialogResult.Yes)
                {
                    int id = Convert.ToInt32(dataGridView2.SelectedRows[0].Cells["GelirTuruID"].Value);

                    conn.Open();

                    MySqlCommand cmd = new MySqlCommand("DELETE FROM gelir WHERE GelirTuruID=@id", conn);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();

                    MySqlCommand cmd2 = new MySqlCommand("DELETE FROM gelirturu WHERE GelirTuruID=@id", conn);
                    cmd2.Parameters.AddWithValue("@id", id);
                    cmd2.ExecuteNonQuery();

                    dataGridView2.Rows.RemoveAt(dataGridView2.SelectedRows[0].Index);

                    MessageBox.Show("Kayıt silindi", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    conn.Close();
                }
            }
        }
    }
}
