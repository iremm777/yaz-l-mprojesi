using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace İremAras107611B
{
    public partial class girisislemleri1076 : Form
    {
        public girisislemleri1076()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            public static int personelId;
        public static string personelAdSoyad;
        public static string personelYetki;
        stok_takip_dbEntities stok_takip;

        private void btnGiris_Click(object sender, EventArgs e)
        {
            try
            {
                stok_takip = new stok_takip_dbEntities();
                string kAdi = KullaniciAdi.Text;
                string sifre = Sifre(txtSifre.Text);
                var sonuc = (from p in stok_takip.personeller
                             join y in stok_takip.yetkiler
                             on p.yetki_id equals y.yetki_id
                             where p.kullanici_adi == kAdi && p.sifre == sifre
                             select new
                             {
                                 p.id,
                                 p.ad,
                                 p.soyad,
                                 p.kullanici_adi,
                                 p.sifre,
                                 y.yetki_adi
                             }).FirstOrDefault();

                if (sonuc != null)
                {
                    this.Hide();
                    frmAnaSayfa frmAnaSayfa = new frmAnaSayfa();
                    frmAnaSayfa.personelId = sonuc.id;
                    frmAnaSayfa.personelAdSoyad = sonuc.ad + " " + sonuc.soyad;
                    frmAnaSayfa.personelYetki = sonuc.yetki_adi;
                    frmAnaSayfa.ShowDialog();
                }
                else
                {
                    MessageBox.Show("Kullanıcı adı veya şifre hatalı!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Giriş Hatası");
            }
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            byte[] byteDegeri = Encoding.UTF8.GetBytes(metin);
            MD5CryptoServiceProvider csp = new MD5CryptoServiceProvider();
            byte[] sifreliByteDegeri = csp.ComputeHash(byteDegeri);
            return Convert.ToBase64String(sifreliByteDegeri);
        }
    
      
    }
}
