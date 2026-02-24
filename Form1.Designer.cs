namespace Görsel_programlama_ödev1
{
    partial class Form1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.label1 = new System.Windows.Forms.Label();
            this.groupBoxUcusbilgileri = new System.Windows.Forms.GroupBox();
            this.dateTimePickerTarih = new System.Windows.Forms.DateTimePicker();
            this.comboBoxNereye = new System.Windows.Forms.ComboBox();
            this.comboBoxNereden = new System.Windows.Forms.ComboBox();
            this.maskedTextBoxSaat = new System.Windows.Forms.MaskedTextBox();
            this.labelSaat = new System.Windows.Forms.Label();
            this.labelTarih = new System.Windows.Forms.Label();
            this.labelNereye = new System.Windows.Forms.Label();
            this.labelNereden = new System.Windows.Forms.Label();
            this.listBox1 = new System.Windows.Forms.ListBox();
            this.buttonTemizle = new System.Windows.Forms.Button();
            this.labelYolcuAdSoyad = new System.Windows.Forms.Label();
            this.labelTC = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.maskedTextBoxTC = new System.Windows.Forms.MaskedTextBox();
            this.buttonKaydet = new System.Windows.Forms.Button();
            this.maskedTextBoxTelefon = new System.Windows.Forms.MaskedTextBox();
            this.textBoxYolcuAdSoyad = new System.Windows.Forms.TextBox();
            this.groupBoxYolcubilgileri = new System.Windows.Forms.GroupBox();
            this.groupBoxUcusbilgileri.SuspendLayout();
            this.groupBoxYolcubilgileri.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label1.Location = new System.Drawing.Point(311, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(252, 36);
            this.label1.TabIndex = 0;
            this.label1.Text = "E.E.A AIRLINES";
            // 
            // groupBoxUcusbilgileri
            // 
            this.groupBoxUcusbilgileri.BackColor = System.Drawing.Color.Transparent;
            this.groupBoxUcusbilgileri.Controls.Add(this.dateTimePickerTarih);
            this.groupBoxUcusbilgileri.Controls.Add(this.comboBoxNereye);
            this.groupBoxUcusbilgileri.Controls.Add(this.comboBoxNereden);
            this.groupBoxUcusbilgileri.Controls.Add(this.maskedTextBoxSaat);
            this.groupBoxUcusbilgileri.Controls.Add(this.labelSaat);
            this.groupBoxUcusbilgileri.Controls.Add(this.labelTarih);
            this.groupBoxUcusbilgileri.Controls.Add(this.labelNereye);
            this.groupBoxUcusbilgileri.Controls.Add(this.labelNereden);
            this.groupBoxUcusbilgileri.Location = new System.Drawing.Point(12, 67);
            this.groupBoxUcusbilgileri.Name = "groupBoxUcusbilgileri";
            this.groupBoxUcusbilgileri.Size = new System.Drawing.Size(415, 338);
            this.groupBoxUcusbilgileri.TabIndex = 1;
            this.groupBoxUcusbilgileri.TabStop = false;
            this.groupBoxUcusbilgileri.Text = "Uçuş Bilgileri";
            // 
            // dateTimePickerTarih
            // 
            this.dateTimePickerTarih.Location = new System.Drawing.Point(98, 203);
            this.dateTimePickerTarih.Name = "dateTimePickerTarih";
            this.dateTimePickerTarih.Size = new System.Drawing.Size(218, 22);
            this.dateTimePickerTarih.TabIndex = 3;
            // 
            // comboBoxNereye
            // 
            this.comboBoxNereye.FormattingEnabled = true;
            this.comboBoxNereye.Location = new System.Drawing.Point(98, 127);
            this.comboBoxNereye.Name = "comboBoxNereye";
            this.comboBoxNereye.Size = new System.Drawing.Size(148, 24);
            this.comboBoxNereye.TabIndex = 2;
            // 
            // comboBoxNereden
            // 
            this.comboBoxNereden.FormattingEnabled = true;
            this.comboBoxNereden.Items.AddRange(new object[] {
            ""});
            this.comboBoxNereden.Location = new System.Drawing.Point(98, 52);
            this.comboBoxNereden.Name = "comboBoxNereden";
            this.comboBoxNereden.Size = new System.Drawing.Size(148, 24);
            this.comboBoxNereden.TabIndex = 1;
            // 
            // maskedTextBoxSaat
            // 
            this.maskedTextBoxSaat.Location = new System.Drawing.Point(98, 268);
            this.maskedTextBoxSaat.Mask = "00:00";
            this.maskedTextBoxSaat.Name = "maskedTextBoxSaat";
            this.maskedTextBoxSaat.Size = new System.Drawing.Size(100, 22);
            this.maskedTextBoxSaat.TabIndex = 4;
            this.maskedTextBoxSaat.ValidatingType = typeof(System.DateTime);
            // 
            // labelSaat
            // 
            this.labelSaat.AutoSize = true;
            this.labelSaat.Location = new System.Drawing.Point(21, 271);
            this.labelSaat.Name = "labelSaat";
            this.labelSaat.Size = new System.Drawing.Size(43, 16);
            this.labelSaat.TabIndex = 3;
            this.labelSaat.Text = "Saat:";
            // 
            // labelTarih
            // 
            this.labelTarih.AutoSize = true;
            this.labelTarih.Location = new System.Drawing.Point(21, 203);
            this.labelTarih.Name = "labelTarih";
            this.labelTarih.Size = new System.Drawing.Size(47, 16);
            this.labelTarih.TabIndex = 2;
            this.labelTarih.Text = "Tarih:";
            // 
            // labelNereye
            // 
            this.labelNereye.AutoSize = true;
            this.labelNereye.Location = new System.Drawing.Point(21, 130);
            this.labelNereye.Name = "labelNereye";
            this.labelNereye.Size = new System.Drawing.Size(62, 16);
            this.labelNereye.TabIndex = 1;
            this.labelNereye.Text = "Nereye:";
            // 
            // labelNereden
            // 
            this.labelNereden.AutoSize = true;
            this.labelNereden.Location = new System.Drawing.Point(21, 55);
            this.labelNereden.Name = "labelNereden";
            this.labelNereden.Size = new System.Drawing.Size(71, 16);
            this.labelNereden.TabIndex = 0;
            this.labelNereden.Text = "Nereden:";
            // 
            // listBox1
            // 
            this.listBox1.FormattingEnabled = true;
            this.listBox1.ItemHeight = 16;
            this.listBox1.Location = new System.Drawing.Point(12, 512);
            this.listBox1.Name = "listBox1";
            this.listBox1.Size = new System.Drawing.Size(565, 148);
            this.listBox1.TabIndex = 9;
            // 
            // buttonTemizle
            // 
            this.buttonTemizle.Location = new System.Drawing.Point(632, 563);
            this.buttonTemizle.Name = "buttonTemizle";
            this.buttonTemizle.Size = new System.Drawing.Size(168, 46);
            this.buttonTemizle.TabIndex = 10;
            this.buttonTemizle.Text = "Temizle";
            this.buttonTemizle.UseVisualStyleBackColor = true;
            this.buttonTemizle.Click += new System.EventHandler(this.buttonTemizle_Click);
            // 
            // labelYolcuAdSoyad
            // 
            this.labelYolcuAdSoyad.AutoSize = true;
            this.labelYolcuAdSoyad.Location = new System.Drawing.Point(41, 52);
            this.labelYolcuAdSoyad.Name = "labelYolcuAdSoyad";
            this.labelYolcuAdSoyad.Size = new System.Drawing.Size(118, 16);
            this.labelYolcuAdSoyad.TabIndex = 1;
            this.labelYolcuAdSoyad.Text = "Yolcu Ad Soyad";
            // 
            // labelTC
            // 
            this.labelTC.AutoSize = true;
            this.labelTC.Location = new System.Drawing.Point(132, 127);
            this.labelTC.Name = "labelTC";
            this.labelTC.Size = new System.Drawing.Size(27, 16);
            this.labelTC.TabIndex = 2;
            this.labelTC.Text = "TC";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(99, 206);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(60, 16);
            this.label8.TabIndex = 3;
            this.label8.Text = "Telefon";
            // 
            // maskedTextBoxTC
            // 
            this.maskedTextBoxTC.Location = new System.Drawing.Point(165, 124);
            this.maskedTextBoxTC.Mask = "00000000000";
            this.maskedTextBoxTC.Name = "maskedTextBoxTC";
            this.maskedTextBoxTC.Size = new System.Drawing.Size(107, 22);
            this.maskedTextBoxTC.TabIndex = 6;
            this.maskedTextBoxTC.ValidatingType = typeof(int);
            // 
            // buttonKaydet
            // 
            this.buttonKaydet.Location = new System.Drawing.Point(165, 271);
            this.buttonKaydet.Name = "buttonKaydet";
            this.buttonKaydet.Size = new System.Drawing.Size(107, 35);
            this.buttonKaydet.TabIndex = 8;
            this.buttonKaydet.Text = "Kaydet";
            this.buttonKaydet.UseVisualStyleBackColor = true;
            this.buttonKaydet.Click += new System.EventHandler(this.buttonKaydet_Click);
            // 
            // maskedTextBoxTelefon
            // 
            this.maskedTextBoxTelefon.Location = new System.Drawing.Point(165, 206);
            this.maskedTextBoxTelefon.Mask = "(999) 000-0000";
            this.maskedTextBoxTelefon.Name = "maskedTextBoxTelefon";
            this.maskedTextBoxTelefon.Size = new System.Drawing.Size(107, 22);
            this.maskedTextBoxTelefon.TabIndex = 7;
            // 
            // textBoxYolcuAdSoyad
            // 
            this.textBoxYolcuAdSoyad.Location = new System.Drawing.Point(165, 49);
            this.textBoxYolcuAdSoyad.Name = "textBoxYolcuAdSoyad";
            this.textBoxYolcuAdSoyad.Size = new System.Drawing.Size(107, 22);
            this.textBoxYolcuAdSoyad.TabIndex = 5;
            this.textBoxYolcuAdSoyad.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textBoxYolcuAdSoyad_KeyPress);
            // 
            // groupBoxYolcubilgileri
            // 
            this.groupBoxYolcubilgileri.BackColor = System.Drawing.Color.Transparent;
            this.groupBoxYolcubilgileri.Controls.Add(this.textBoxYolcuAdSoyad);
            this.groupBoxYolcubilgileri.Controls.Add(this.maskedTextBoxTelefon);
            this.groupBoxYolcubilgileri.Controls.Add(this.buttonKaydet);
            this.groupBoxYolcubilgileri.Controls.Add(this.maskedTextBoxTC);
            this.groupBoxYolcubilgileri.Controls.Add(this.label8);
            this.groupBoxYolcubilgileri.Controls.Add(this.labelTC);
            this.groupBoxYolcubilgileri.Controls.Add(this.labelYolcuAdSoyad);
            this.groupBoxYolcubilgileri.Location = new System.Drawing.Point(489, 67);
            this.groupBoxYolcubilgileri.Name = "groupBoxYolcubilgileri";
            this.groupBoxYolcubilgileri.Size = new System.Drawing.Size(346, 338);
            this.groupBoxYolcubilgileri.TabIndex = 2;
            this.groupBoxYolcubilgileri.TabStop = false;
            this.groupBoxYolcubilgileri.Text = "Yolcu Bilgileri";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.ClientSize = new System.Drawing.Size(847, 684);
            this.Controls.Add(this.buttonTemizle);
            this.Controls.Add(this.listBox1);
            this.Controls.Add(this.groupBoxYolcubilgileri);
            this.Controls.Add(this.groupBoxUcusbilgileri);
            this.Controls.Add(this.label1);
            this.DoubleBuffered = true;
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.Name = "Form1";
            this.Text = "Uçuş Rezervasyon Sistemi";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.groupBoxUcusbilgileri.ResumeLayout(false);
            this.groupBoxUcusbilgileri.PerformLayout();
            this.groupBoxYolcubilgileri.ResumeLayout(false);
            this.groupBoxYolcubilgileri.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox groupBoxUcusbilgileri;
        private System.Windows.Forms.Label labelSaat;
        private System.Windows.Forms.Label labelTarih;
        private System.Windows.Forms.Label labelNereye;
        private System.Windows.Forms.Label labelNereden;
        private System.Windows.Forms.ListBox listBox1;
        private System.Windows.Forms.ComboBox comboBoxNereden;
        private System.Windows.Forms.MaskedTextBox maskedTextBoxSaat;
        private System.Windows.Forms.Button buttonTemizle;
        private System.Windows.Forms.ComboBox comboBoxNereye;
        private System.Windows.Forms.DateTimePicker dateTimePickerTarih;
        private System.Windows.Forms.Label labelYolcuAdSoyad;
        private System.Windows.Forms.Label labelTC;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.MaskedTextBox maskedTextBoxTC;
        private System.Windows.Forms.Button buttonKaydet;
        private System.Windows.Forms.MaskedTextBox maskedTextBoxTelefon;
        private System.Windows.Forms.TextBox textBoxYolcuAdSoyad;
        private System.Windows.Forms.GroupBox groupBoxYolcubilgileri;
    }
}

