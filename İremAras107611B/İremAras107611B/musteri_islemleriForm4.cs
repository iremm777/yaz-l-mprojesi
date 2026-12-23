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
    public partial class musteri_islemleriForm4 : Form
    {
        public musteri_islemleriForm4()
        {
            InitializeComponent();
        }

        private void button4_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            private void btnEkle_Click(object sender, EventArgs e)
        {
            try
            {
                if (seciliMusteriID == 0)
                {
                    if (BilgiGirisKontrol())
                    {
                        stok_Takip = new stok_takip_dbEntities();
                        musteriler musteri = new musteriler();
                        musteri.firma_adi = txtFirmaAdi.Text;
                        musteri.ad_soyad = txtAdSoyad.Text;
                        musteri.telefon = mskTelefon.Text;
                        musteri.mail = txtMail.Text;
                        musteri.adres = txtAdres.Text;
                        stok_Takip.musteriler.Add(musteri);
                        stok_Takip.SaveChanges();
                        MusterileriListele();
                        FormuTemizle();
                    }
                }
                else
                    MessageBox.Show("Yeni müşteri eklemek için 'Yeni Kayıt' butonuna tıklayınız");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Kayıt Hatası");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                if (seciliMusteriID != 0)
                {
                    stok_Takip = new stok_takip_dbEntities();
                    musteriler silinecekMusteri = stok_Takip.musteriler.
                        Where(t => t.id == seciliMusteriID).First();
                    stok_Takip.musteriler.Remove(silinecekMusteri);
                    stok_Takip.SaveChanges();
                    MusterileriListele();
                    FormuTemizle();
                }
                else
                {
                    MessageBox.Show("Silinecek kaydı seçiniz.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Silme İşleminde Hata");
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                if (seciliMusteriID != 0)
                {
                    if (BilgiGirisKontrol())
                    {
                        stok_Takip = new stok_takip_dbEntities();
                        musteriler guncellenecekMusteri = stok_Takip.musteriler.
                            Where(t => t.id == seciliMusteriID).First();
                        guncellenecekMusteri.firma_adi = txtFirmaAdi.Text;
                        guncellenecekMusteri.ad_soyad = txtAdSoyad.Text;
                        guncellenecekMusteri.telefon = mskTelefon.Text;
                        guncellenecekMusteri.mail = txtMail.Text;
                        guncellenecekMusteri.adres = txtAdres.Text;
                        stok_Takip.SaveChanges();
                        MusterileriListele();
                        FormuTemizle();
                    }
                }
                else
                    MessageBox.Show("Güncellenecek kaydı seçiniz.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Güncelleme Hatası");
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            stok_takip_dbEntities stok_Takip;
            int seciliMusteriID = 0;

        private void frmMusteriIslemleri_Load(object sender, EventArgs e)
        {
            MusterileriListele();
        }

        private void MusterileriListele()
        {
            stok_Takip = new stok_takip_dbEntities();
            grdMusteriler.DataSource = stok_Takip.musteriler.OrderBy(m => m.ad_soyad).ToList();
            grdMusteriler.Columns.Remove("satislar");
            grdMusteriler.Columns["id"].Width = 35;
            grdMusteriler.ClearSelection();
        }

        private void grdMusteriler_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (grdMusteriler.CurrentRow != null)
                {
                    seciliMusteriID = Convert.ToInt32(grdMusteriler.CurrentRow.Cells["id"].Value.ToString());
                    txtFirmaAdi.Text = grdMusteriler.CurrentRow.Cells["firma_adi"].Value.ToString();
                    txtAdSoyad.Text = grdMusteriler.CurrentRow.Cells["ad_soyad"].Value.ToString();
                    txtMail.Text = grdMusteriler.CurrentRow.Cells["mail"].Value.ToString();
                    txtAdres.Text = grdMusteriler.CurrentRow.Cells["adres"].Value.ToString();
                    mskTelefon.Text = grdMusteriler.CurrentRow.Cells["telefon"].Value.ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hata Oluştu", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
