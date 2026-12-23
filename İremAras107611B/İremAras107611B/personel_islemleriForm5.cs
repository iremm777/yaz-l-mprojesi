using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace İremAras107611B
{
    public partial class personel_islemleriForm5 : Form
    {
        public personel_islemleriForm5()
        {
            InitializeComponent();
        }

        private void button4_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                // Gerekli kontrol yapılarak oturum açan personelin silinmesi engellenir.
                if (seciliPersonelId != oturumAcanPersonelId)
                {
                    if (seciliPersonelId != 0)
                    {
                        stok_Takip = new stok_takip_dbEntities();
                        personeller silinecekPersonel = stok_Takip.personeller.
                            Where(p => p.id == seciliPersonelId).First();
                        stok_Takip.personeller.Remove(silinecekPersonel);
                        stok_Takip.SaveChanges();
                        BilgileriListele();
                        FormuTemizle();
                    }
                    else
                        MessageBox.Show("Silinecek kaydı seçiniz.");
                }
                else
                    MessageBox.Show("Oturum sahibi olan personel silinemez!");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Silme İşleminde Hata");
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            public int oturumAcanPersonelId;
        stok_takip_dbEntities stok_Takip;
        int seciliPersonelId = 0;

        private void frmPersonelIslemleri_Load(object sender, EventArgs e)
        {
            BilgileriListele();
        }

        private void BilgileriListele()
        {
            stok_Takip = new stok_takip_dbEntities();
            var sonuc = (from p in stok_Takip.personeller
                         join y in stok_Takip.yetkiler on p.yetki_id equals y.yetki_id
                         select new
                         {
                             p.id,
                             p.ad,
                             p.soyad,
                             p.telefon,
                             p.mail,
                             p.adres,
                             p.kullanici_adi,
                             p.sifre,
                             y.yetki_adi
                         }).ToList();
            grdPersoneller.DataSource = sonuc;
            grdPersoneller.Columns["id"].Width = 35;
            grdPersoneller.Columns["ad"].Width = 80;
            grdPersoneller.Columns["soyad"].Width = 80;
            grdPersoneller.Columns["yetki_adi"].Width = 80;
            grdPersoneller.Columns["kullanici_adi"].Width = 80;
            grdPersoneller.ClearSelection();
            // Seçilecek olan yetki bilgileri ComboBox nesnesinde listelenir.
            cmbYetkiler.DataSource = stok_Takip.yetkiler.ToList();
            cmbYetkiler.DisplayMember = "yetki_adi";
            cmbYetkiler.ValueMember = "yetki_id";
        }

        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                // Gerekli kontrol yapılarak oturum açan personelin silinmesi engellenir.
                if (seciliPersonelId != oturumAcanPersonelId)
                {
                    if (seciliPersonelId != 0)
                    {
                        stok_Takip = new stok_takip_dbEntities();
                        personeller silinecekPersonel = stok_Takip.personeller.
                            Where(p => p.id == seciliPersonelId).First();
                        stok_Takip.personeller.Remove(silinecekPersonel);
                        stok_Takip.SaveChanges();
                        BilgileriListele();
                        FormuTemizle();
                    }
                    else
                        MessageBox.Show("Silinecek kaydı seçiniz.");
                }
                else
                    MessageBox.Show("Oturum sahibi olan personel silinemez!");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Silme İşleminde Hata");
            }
        }
    }
}
