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

namespace İremAras107611B
{
    public partial class tedarikci_islemleriForm2 : Form
    {
        public tedarikci_islemleriForm2()
        {
            InitializeComponent();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            stok_takip_dbEntities stok_Takip;
            int seciliTedarikciID = 0;

        private void frmTedarikciIslemleri_Load(object sender, EventArgs e)
        {
            TedarikcileriListele();
        }

        private void TedarikcileriListele()
        {
            stok_Takip = new stok_takip_dbEntities();
            grdTedarikciler.DataSource = stok_Takip.tedarikciler.OrderBy(t => t.firma_adi).ToList();
            grdTedarikciler.Columns.Remove("urunler");
            grdTedarikciler.Columns["id"].Width = 35;
            grdTedarikciler.ClearSelection();
        }

        private void grdTedarikciler_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (grdTedarikciler.CurrentRow != null)
                {
                    seciliTedarikciID = Convert.ToInt32(grdTedarikciler.CurrentRow.Cells["id"].Value.ToString());
                    txtFirmaAdi.Text = grdTedarikciler.CurrentRow.Cells["firma_adi"].Value.ToString();
                    txtYetkiliAdi.Text = grdTedarikciler.CurrentRow.Cells["yetkili_adsoyad"].Value.ToString();
                    txtMail.Text = grdTedarikciler.CurrentRow.Cells["mail"].Value.ToString();
                    txtAdres.Text = grdTedarikciler.CurrentRow.Cells["adres"].Value.ToString();
                    mskTelefon.Text = grdTedarikciler.CurrentRow.Cells["telefon"].Value.ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hata Oluştu", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        private void frmTedarikciIslemleri_Load(object sender, EventArgs e)
        {
            TedarikcileriListele();
        }

        private void TedarikcileriListele()
        {
            stok_takip = new stok_takip_dbEntities();
            grdTedarikciler.DataSource = stok_takip.tedarikciler.OrderBy(t => t.firma_adi).ToList();
            grdTedarikciler.Columns.Remove("urunler");
            grdTedarikciler.Columns["id"].Width = 60;
            grdTedarikciler.ClearSelection();
        }

        private void grdTedarikciler_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (grdTedarikciler.CurrentRow != null)
                {
                    seciliTedarikciID = Convert.ToInt32(grdTedarikciler.CurrentRow.Cells["id"].Value.ToString());
                    txtFirmaAdi.Text = grdTedarikciler.CurrentRow.Cells["firma_adi"].Value.ToString();
                    txtYetkiliAdi.Text = grdTedarikciler.CurrentRow.Cells["yetkili_adsoyad"].Value.ToString();
                    txtMail.Text = grdTedarikciler.CurrentRow.Cells["mail"].Value.ToString();
                    txtAdres.Text = grdTedarikciler.CurrentRow.Cells["adres"].Value.ToString();
                    mskTelefon.Text = grdTedarikciler.CurrentRow.Cells["telefon"].Value.ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hata Oluştu", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (seciliTedarikciID == 0)
                {
                    if (BilgiGirisKontrol())
                    {
                        stok_takip = new stok_takip_dbEntities();
                        tedarikciler tedarikci = new tedarikciler();
                        tedarikci.firma_adi = txtFirmaAdi.Text;
                        tedarikci.yetkili_adsoyad = txtYetkiliAdi.Text;
                        tedarikci.telefon = mskTelefon.Text;
                        tedarikci.mail = txtMail.Text;
                        tedarikci.adres = txtAdres.Text;
                        stok_takip.tedarikciler.Add(tedarikci);
                        stok_takip.SaveChanges();
                        TedarikcileriListele();
                        FormuTemizle();
                    }
                }
                else
                {
                    MessageBox.Show("Yeni tedarikçi eklemek için 'Yeni Kayıt' butonuna tıklayınız!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Kayıt Hatası");
            }
        }
        

        private void button2_Click(object sender, EventArgs e)
        {
            private void btnEkle_Click(object sender, EventArgs e)
        {
            try
            {
                if (seciliTedarikciID == 0)
                {
                    if (BilgiGirisKontrol())
                    {
                        stok_Takip = new stok_takip_dbEntities();
                        tedarikciler tedarikci = new tedarikciler();
                        tedarikci.firma_adi = txtFirmaAdi.Text;
                        tedarikci.yetkili_adsoyad = txtYetkiliAdi.Text;
                        tedarikci.telefon = mskTelefon.Text;
                        tedarikci.mail = txtMail.Text;
                        tedarikci.adres = txtAdres.Text;
                        stok_Takip.tedarikciler.Add(tedarikci);
                        stok_Takip.SaveChanges();
                        TedarikcileriListele();
                        FormuTemizle();
                    }
                }
            }


        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                if (seciliTedarikciID != 0)
                {
                    var tedarikciKontrol = stok_takip.urunler
                        .Where(u => u.tedarikci_id.ToString().Contains(seciliTedarikciID.ToString())).ToList();
                    if (tedarikciKontrol.Count > 0)
                    {
                        MessageBox.Show("Bu kayıt silinemez. Silmek istediğiniz tedarikçiye ait ürünler mevcut.");
                    }
                    else
                    {
                        stok_takip = new stok_takip_dbEntities();
                        tedarikciler silinecekTedarikci = stok_takip.tedarikciler
                            .Where(t => t.id == seciliTedarikciID).First();
                        stok_takip.tedarikciler.Remove(silinecekTedarikci);
                        stok_takip.SaveChanges();
                        TedarikcileriListele();
                        FormuTemizle();
                    }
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

        private void button4_Click(object sender, EventArgs e)
        {
            try
            {
                if (seciliTedarikciID != 0)
                {
                    if (BilgiGirisKontrol())
                    {
                        stok_takip = new stok_takip_dbEntities();
                        tedarikciler guncellenecekTedarikci = stok_takip.tedarikciler
                            .Where(t => t.id == seciliTedarikciID).First();
                        guncellenecekTedarikci.firma_adi = txtFirmaAdi.Text;
                        guncellenecekTedarikci.yetkili_adsoyad = txtYetkiliAdi.Text;
                        guncellenecekTedarikci.telefon = mskTelefon.Text;
                        guncellenecekTedarikci.mail = txtMail.Text;
                        guncellenecekTedarikci.adres = txtAdres.Text;
                        stok_takip.SaveChanges();
                        TedarikcileriListele();
                        FormuTemizle();
                    }
                }
                else
                {
                    MessageBox.Show("Güncellenecek kaydı seçiniz.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Güncelleme Hatası");
            }
        }

        private void btnYeniKayit_Click(object sender, EventArgs e)
        {
            FormuTemizle();
        }
    }
    
    
    
}
