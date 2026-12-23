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
    public partial class kategori_Form1 : Form
    {
        public kategori_Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (seciliKategoriId == 0)
                {
                    if (!string.IsNullOrEmpty(txtKategoriAdi.Text))
                    {
                        stok_takip = new stok_takip_dbEntities();
                        kategoriler kategori = new kategoriler();
                        kategori.kategori_adi = txtKategoriAdi.Text;
                        stok_takip.kategoriler.Add(kategori);
                        stok_takip.SaveChanges();
                        txtKategoriAdi.Clear();
                        BilgileriListele();
                    }
                }
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message, "Hata Oluştu", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                if (seciliKategoriId != 0)
                {
                    var kategoriKontrol = stok_takip.urunler
                        .Where(u => u.kategori_id.ToString().Contains(seciliKategoriId.ToString())).ToList();
                    if (kategoriKontrol.Count > 0)
                    {
                        MessageBox.Show("Bu kayıt silinemez, silmek istediğiniz kategoriye ait ürünler mevcut.");
                    }
                    else
                    {
                        stok_takip = new stok_takip_dbEntities();
                        kategoriler silinecekKategori = stok_takip.kategoriler
                            .Where(k => k.kategori_id == seciliKategoriId).First();
                        stok_takip.kategoriler.Remove(silinecekKategori);
                        stok_takip.SaveChanges();
                        BilgileriListele();
                        txtKategoriAdi.Clear();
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

        private void button3_Click(object sender, EventArgs e)
        {

            try
            {
                if (seciliKategoriId != 0)
                {
                    if (!string.IsNullOrEmpty(txtKategoriAdi.Text))
                    {
                        stok_takip = new stok_takip_dbEntities();
                        kategoriler guncellenecekKategori = stok_takip.kategoriler
                            .Where(k => k.kategori_id == seciliKategoriId).First();
                        guncellenecekKategori.kategori_adi = txtKategoriAdi.Text;
                        stok_takip.SaveChanges();
                        BilgileriListele();
                        txtKategoriAdi.Clear();
                    }
                    else
                    {
                        MessageBox.Show("Kategori adını giriniz.");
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

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            stok_takip_dbEntities stok_takip;
            int seciliKategoriId = 0;

        private void frmKategoriIslemleri_Load(object sender, EventArgs e)
        {
            BilgileriListele();
        }

        private void BilgileriListele()
        {
            stok_takip = new stok_takip_dbEntities();
            grdKategoriler.DataSource = stok_takip.kategoriler.ToList();
            grdKategoriler.Columns.Remove("urunler");
            grdKategoriler.Columns["kategori_id"].Width = 60;
            grdKategoriler.ClearSelection();
        }

        private void btnYeniKayit_Click(object sender, EventArgs e)
        {
            seciliKategoriId = 0;
            txtKategoriAdi.Clear();
        }

        private void grdKategoriler_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (grdKategoriler.CurrentRow != null)
                {
                    seciliKategoriId = Convert.ToInt32(grdKategoriler.CurrentRow.Cells["kategori_id"].Value.ToString());
                    txtKategoriAdi.Text = grdKategoriler.CurrentRow.Cells["kategori_adi"].Value.ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hata Oluştu", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {

        }
    }