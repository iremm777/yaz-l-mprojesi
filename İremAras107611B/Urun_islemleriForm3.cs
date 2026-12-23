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
    public partial class Urun_islemleriForm3 : Form
    {
        public Urun_islemleriForm3()
        {
            InitializeComponent();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            {
                BilgileriListele();
            }

        stok_takip_dbEntities stok_takip;
        int seciliUrunId = 0;
        private void BilgileriListele()
        {
            // Bilgilerin anlamlı olması için ürünler kategori adı ve tedarikçi adı ile listelenir.
            stok_takip = new stok_takip_dbEntities();
            var sonuc = (from u in stok_takip.urunler
                         join k in stok_takip.kategoriler on u.kategori_id equals k.kategori_id
                         join t in stok_takip.tedarikciler on u.tedarikci_id equals t.id
                         select new
                         {
                             u.urun_kodu,
                             u.urun_adi,
                             u.stok_adedi,
                             u.fiyat,
                             k.kategori_adi,
                             t.firma_adi,
                             u.aciklama
                         }).ToList();

            grdUrunler.DataSource = sonuc;
            grdUrunler.Columns["urun_kodu"].Width = 60;
            grdUrunler.ClearSelection();

            // Seçilecek olan kategori ve tedarikçi bilgileri ComboBox nesnelerinde listelenir.
            cmbKategori.DataSource = stok_takip.kategoriler.OrderBy(k => k.kategori_adi).ToList();
            cmbKategori.DisplayMember = "kategori_adi";
            cmbKategori.ValueMember = "kategori_id";

            cmbTedarikci.DataSource = stok_takip.tedarikciler.OrderBy(t => t.firma_adi).ToList();
            cmbTedarikci.DisplayMember = "firma_adi";
            cmbTedarikci.ValueMember = "id";
        }

        private void button5_Click(object sender, EventArgs e)
        {
            try
            {
                if (seciliUrunID == 0)
                {
                    if (BilgiGirisKontrol())
                    {
                        stok_takip = new stok_takip_dbEntities();
                        urunler urun = new urunler();
                        urun.urun_adi = txtUrunAdi.Text;
                        urun.kategori_id = Convert.ToInt32(cmbKategori.SelectedValue);
                        urun.tedarikci_id = Convert.ToInt32(cmbTedarikci.SelectedValue);
                        urun.stok_adedi = Convert.ToInt32(nmrStok.Text);
                        urun.fiyat = Convert.ToDecimal(txtFiyat.Text);
                        urun.aciklama = txtAciklama.Text;
                        stok_takip.urunler.Add(urun);
                        stok_takip.SaveChanges();
                        BilgileriListele();
                        FormuTemizle();
                    }
                }
                else
                {
                    MessageBox.Show("Yeni ürün eklemek için 'Yeni Kayıt' butonuna tıklayınız!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Kayıt Hatası");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                if (seciliUrunID != 0)
                {
                    stok_takip = new stok_takip_dbEntities();
                    urunler silinecekUrun = stok_takip.urunler
                        .Where(u => u.urun_kodu == seciliUrunID).First();
                    stok_takip.urunler.Remove(silinecekUrun);
                    stok_takip.SaveChanges();
                    BilgileriListele();
                    FormuTemizle();
                }
                else
                {
                    MessageBox.Show("Silinecek ürünü seçiniz.");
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
                if (seciliUrunID != 0)
                {
                    if (BilgiGirisKontrol())
                    {
                        stok_takip = new stok_takip_dbEntities();
                        urunler guncellenecekUrun = stok_takip.urunler
                            .Where(u => u.urun_kodu == seciliUrunID).First();
                        guncellenecekUrun.urun_adi = txtUrunAdi.Text;
                        guncellenecekUrun.kategori_id = Convert.ToInt32(cmbKategori.SelectedValue);
                        guncellenecekUrun.tedarikci_id = Convert.ToInt32(cmbTedarikci.SelectedValue);
                        guncellenecekUrun.stok_adedi = (int)nmrStok.Value;
                        guncellenecekUrun.fiyat = Convert.ToDecimal(txtFiyat.Text);
                        guncellenecekUrun.aciklama = txtAciklama.Text;
                        stok_takip.SaveChanges();
                        BilgileriListele();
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
    }
    
    
    
}
