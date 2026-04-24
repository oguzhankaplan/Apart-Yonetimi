namespace Sistem_Analizi_2___Apart_Yonetimi
{
    partial class AnaMenu
    {
        /// <summary>
        ///Gerekli tasarımcı değişkeni.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///Kullanılan tüm kaynakları temizleyin.
        /// </summary>
        ///<param name="disposing">yönetilen kaynaklar dispose edilmeliyse doğru; aksi halde yanlış.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer üretilen kod

        /// <summary>
        /// Tasarımcı desteği için gerekli metot - bu metodun 
        ///içeriğini kod düzenleyici ile değiştirmeyin.
        /// </summary>
        private void InitializeComponent()
        {
            this.BilgiEkleButton = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.BilgiSilButton = new System.Windows.Forms.Button();
            this.BilgiGuncelleButton = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // BilgiEkleButton
            // 
            this.BilgiEkleButton.Font = new System.Drawing.Font("Microsoft YaHei", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.BilgiEkleButton.Location = new System.Drawing.Point(127, 197);
            this.BilgiEkleButton.Name = "BilgiEkleButton";
            this.BilgiEkleButton.Size = new System.Drawing.Size(261, 61);
            this.BilgiEkleButton.TabIndex = 4;
            this.BilgiEkleButton.Text = "Bilgi Ekle";
            this.BilgiEkleButton.UseVisualStyleBackColor = true;
            this.BilgiEkleButton.Click += new System.EventHandler(this.GirisButton_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft YaHei", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(100, 58);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(329, 52);
            this.label1.TabIndex = 5;
            this.label1.Text = "Apart Yönetimi";
            // 
            // BilgiSilButton
            // 
            this.BilgiSilButton.Font = new System.Drawing.Font("Microsoft YaHei", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.BilgiSilButton.Location = new System.Drawing.Point(127, 299);
            this.BilgiSilButton.Name = "BilgiSilButton";
            this.BilgiSilButton.Size = new System.Drawing.Size(261, 61);
            this.BilgiSilButton.TabIndex = 6;
            this.BilgiSilButton.Text = "Bilgi Sil";
            this.BilgiSilButton.UseVisualStyleBackColor = true;
            this.BilgiSilButton.Click += new System.EventHandler(this.ApartmanSilButton_Click);
            // 
            // BilgiGuncelleButton
            // 
            this.BilgiGuncelleButton.Font = new System.Drawing.Font("Microsoft YaHei", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.BilgiGuncelleButton.Location = new System.Drawing.Point(127, 400);
            this.BilgiGuncelleButton.Name = "BilgiGuncelleButton";
            this.BilgiGuncelleButton.Size = new System.Drawing.Size(261, 61);
            this.BilgiGuncelleButton.TabIndex = 7;
            this.BilgiGuncelleButton.Text = "Bilgi Güncelle";
            this.BilgiGuncelleButton.UseVisualStyleBackColor = true;
            this.BilgiGuncelleButton.Click += new System.EventHandler(this.BilgiGuncelleButton_Click);
            // 
            // AnaMenu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LimeGreen;
            this.ClientSize = new System.Drawing.Size(527, 539);
            this.Controls.Add(this.BilgiGuncelleButton);
            this.Controls.Add(this.BilgiSilButton);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.BilgiEkleButton);
            this.Name = "AnaMenu";
            this.Text = "Login";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button BilgiEkleButton;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button BilgiSilButton;
        private System.Windows.Forms.Button BilgiGuncelleButton;
    }
}

