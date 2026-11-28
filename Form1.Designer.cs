namespace YMH219_NotepadApp
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            lstNotlar = new ListBox();
            lblBaslik = new Label();
            txtBaslik = new TextBox();
            lblIcerik = new Label();
            txtIcerik = new TextBox();
            lblTarih = new Label();
            btnYeni = new Button();
            btnKaydet = new Button();
            btnSil = new Button();
            btnDisaAktar = new Button();
            lblDurum = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(32, 9);
            label1.Name = "label1";
            label1.Size = new Size(51, 20);
            label1.TabIndex = 0;
            label1.Text = "Notlar";
            // 
            // lstNotlar
            // 
            lstNotlar.FormattingEnabled = true;
            lstNotlar.Location = new Point(32, 42);
            lstNotlar.Name = "lstNotlar";
            lstNotlar.Size = new Size(262, 324);
            lstNotlar.TabIndex = 1;
            lstNotlar.SelectedIndexChanged += lstNotlar_SelectedIndexChanged;
            // 
            // lblBaslik
            // 
            lblBaslik.AutoSize = true;
            lblBaslik.Location = new Point(559, 9);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(47, 20);
            lblBaslik.TabIndex = 2;
            lblBaslik.Text = "Başlık";
            // 
            // txtBaslik
            // 
            txtBaslik.Location = new Point(412, 42);
            txtBaslik.Name = "txtBaslik";
            txtBaslik.Size = new Size(317, 27);
            txtBaslik.TabIndex = 3;
            // 
            // lblIcerik
            // 
            lblIcerik.AutoSize = true;
            lblIcerik.Location = new Point(562, 87);
            lblIcerik.Name = "lblIcerik";
            lblIcerik.Size = new Size(44, 20);
            lblIcerik.TabIndex = 4;
            lblIcerik.Text = "İçerik";
            // 
            // txtIcerik
            // 
            txtIcerik.Location = new Point(412, 121);
            txtIcerik.Multiline = true;
            txtIcerik.Name = "txtIcerik";
            txtIcerik.ScrollBars = ScrollBars.Vertical;
            txtIcerik.Size = new Size(317, 158);
            txtIcerik.TabIndex = 5;
            // 
            // lblTarih
            // 
            lblTarih.AutoSize = true;
            lblTarih.Location = new Point(350, 317);
            lblTarih.Name = "lblTarih";
            lblTarih.Size = new Size(190, 20);
            lblTarih.TabIndex = 6;
            lblTarih.Text = "Oluşturma: -   Düzenleme: -";
            // 
            // btnYeni
            // 
            btnYeni.Location = new Point(316, 358);
            btnYeni.Name = "btnYeni";
            btnYeni.Size = new Size(128, 29);
            btnYeni.TabIndex = 7;
            btnYeni.Text = "Yeni Not";
            btnYeni.UseVisualStyleBackColor = true;
            btnYeni.Click += btnYeni_Click;
            // 
            // btnKaydet
            // 
            btnKaydet.Location = new Point(450, 358);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(120, 29);
            btnKaydet.TabIndex = 8;
            btnKaydet.Text = "Kaydet";
            btnKaydet.UseVisualStyleBackColor = true;
            btnKaydet.Click += btnKaydet_Click;
            // 
            // btnSil
            // 
            btnSil.Location = new Point(576, 358);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(103, 29);
            btnSil.TabIndex = 9;
            btnSil.Text = "Sil";
            btnSil.UseVisualStyleBackColor = true;
            btnSil.Click += btnSil_Click;
            // 
            // btnDisaAktar
            // 
            btnDisaAktar.Location = new Point(685, 358);
            btnDisaAktar.Name = "btnDisaAktar";
            btnDisaAktar.Size = new Size(111, 29);
            btnDisaAktar.TabIndex = 10;
            btnDisaAktar.Text = ".txt Dışa Aktar";
            btnDisaAktar.UseVisualStyleBackColor = true;
            btnDisaAktar.Click += btnDisaAktar_Click;
            // 
            // lblDurum
            // 
            lblDurum.AutoSize = true;
            lblDurum.Location = new Point(32, 409);
            lblDurum.Name = "lblDurum";
            lblDurum.Size = new Size(44, 20);
            lblDurum.TabIndex = 11;
            lblDurum.Text = "Hazır";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(849, 437);
            Controls.Add(lblDurum);
            Controls.Add(btnDisaAktar);
            Controls.Add(btnSil);
            Controls.Add(btnKaydet);
            Controls.Add(btnYeni);
            Controls.Add(lblTarih);
            Controls.Add(txtIcerik);
            Controls.Add(lblIcerik);
            Controls.Add(txtBaslik);
            Controls.Add(lblBaslik);
            Controls.Add(lstNotlar);
            Controls.Add(label1);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Not Defteri";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private ListBox lstNotlar;
        private Label lblBaslik;
        private TextBox txtBaslik;
        private Label lblIcerik;
        private TextBox txtIcerik;
        private Label lblTarih;
        private Button btnYeni;
        private Button btnKaydet;
        private Button btnSil;
        private Button btnDisaAktar;
        private Label lblDurum;
    }
}
