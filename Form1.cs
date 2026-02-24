using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Görsel_programlama_ödev1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void buttonKaydet_Click(object sender, EventArgs e)
        {
            //Saat kısmının 23 den fazla dakika kısmının ise 59 dan fazla yazılması engellendi. Fazla yazılırsa hata veriyor.//
            if (!DateTime.TryParseExact(maskedTextBoxSaat.Text, "HH:mm", null, System.Globalization.DateTimeStyles.None, out _))
            {
                MessageBox.Show("Geçersiz saat girdiniz! \nLütfen 00:00 - 23:59 arasında bir değer girin.", "Dikkat", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            //Yolcu ad soyad kısmının boş bırakılması halinde uyarı verilir ve bilgiler kaydedilmez.//
                string adsoyad=textBoxYolcuAdSoyad.Text.Trim();
            if (string.IsNullOrEmpty(adsoyad))
            {
                MessageBox.Show("Yolcu ad soyad kısmı boş bırakılamaz.");
                return;
            }
            //TC kısmının 11 haneden az olması halinde uyarı verir ve bilgileri kaydetmez.//
            if(!maskedTextBoxTC.MaskCompleted)
            {
                MessageBox.Show("TC kimlik numarası 11 haneden az olamaz.");
                return;
            }
            //Telefon numarası kısmının 10 haneden az olması engellenmiş. 10 haneden az ise uyarı verilip bilgiler kaydedilmez.//
            if (!maskedTextBoxTelefon.MaskCompleted)
            {
                MessageBox.Show("Telefon numarası 10 haneden az olamaz.");
                return;
            }

            //Listbox'a bilgilerin hangi yerde yazılacağı ve nasıl yazılacağı belirlenmiştir.//
            listBox1.Items.Add("Uçuş güzergahı:" + comboBoxNereden.Text + "-" + comboBoxNereye.Text);
            listBox1.Items.Add("Gidiş tarihi:" + dateTimePickerTarih.Text + "           " + "Gidiş Saati:" + maskedTextBoxSaat.Text);
            listBox1.Items.Add("Yolcunun adı soyadı:" + textBoxYolcuAdSoyad.Text);
            listBox1.Items.Add("Yolcu TC:" + maskedTextBoxTC.Text);
            listBox1.Items.Add("Yolcunun telefon numarası:" + maskedTextBoxTelefon.Text);
            MessageBox.Show("Yolcu bilgileri kaydedildi.");

        }
        private void buttonTemizle_Click(object sender, EventArgs e)
        {
            //temizle butonuna basıldığında temizlenmesi istenen bilgiler yazılmıştır.//
            maskedTextBoxTC.Clear();
            maskedTextBoxTelefon.Clear();
            maskedTextBoxSaat.Clear();
            textBoxYolcuAdSoyad.Clear();
        }

        private void textBoxYolcuAdSoyad_KeyPress(object sender, KeyPressEventArgs e)
        {
            //Yolcu ad soyad kısmına harf dışında karakter girilmesi engellenmiştir.//
            if (!char.IsLetter(e.KeyChar) && !char.IsControl(e.KeyChar) && !char.IsWhiteSpace(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            //comboBox'dan seçilen şehirler tanımlandı.//
            string[] sehirler =
            {
                "Adana", "Adıyaman", "Afyonkarahisar", "Ağrı", "Aksaray", "Amasya", "Ankara", "Antalya",
                "Ardahan", "Artvin", "Aydın", "Balıkesir", "Bartın", "Batman", "Bayburt", "Bilecik", "Bingöl",
                "Bitlis", "Bolu", "Burdur", "Bursa", "Çanakkale", "Çankırı", "Çorum", "Denizli", "Diyarbakır", "Düzce",
                "Edirne", "Elazığ", "Erzincan", "Erzurum", "Eskişehir", "Gaziantep", "Giresun", "Gümüşhane", "Hakkâri",
                "Hatay", "Iğdır", "Isparta", "İstanbul", "İzmir", "Kahramanmaraş", "Karabük", "Karaman", "Kars", "Kastamonu",
                "Kayseri", "Kırıkkale", "Kırklareli", "Kırşehir", "Kilis", "Kocaeli", "Konya", "Kütahya", "Malatya", "Manisa",
                "Mardin", "Mersin", "Muğla", "Muş", "Nevşehir", "Niğde", "Ordu", "Osmaniye", "Rize", "Sakarya", "Samsun",
                "Şanlıurfa", "Siirt", "Sinop", "Şırnak", "Sivas", "Tekirdağ", "Tokat", "Trabzon", "Tunceli", "Uşak", "Van",
                "Yalova", "Yozgat", "Zonguldak"
            };
            //sehirler dizisini nereden ve nereye adlı comboBoxlara tanımladık.//
            comboBoxNereden.Items.AddRange(sehirler);
            comboBoxNereye.Items.AddRange(sehirler);
        }
    }
}
