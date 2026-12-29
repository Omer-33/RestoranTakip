

// Core katmanındaki interface, model ve servis sınıflarını
// arayüzde görebilmek için bu namespace'leri dahil ettik.
using RestoranTakip.Core.Interfaces;
using RestoranTakip.Core.Models;
using RestoranTakip.Core.Services;


namespace RestoranTakip.UI
{
   

    public partial class Form1 : Form
    {
        // Katman ayrımı kuralı gereği Form hiçbir hesaplama veya liste yönetimi yapmaz.
        // Tüm iş mantığını yürütecek olan servis nesnesini burada bir kez oluşturduk.
        private readonly RestoranServisi _servis = new();
        public Form1()
        {

            InitializeComponent();
            SiparisTipiAlanlariniGuncelle();

            // Form ilk açıldığında menü, ödeme yöntemleri ve rapor ekranı boş kalmasın diye
            // verileri Core katmanından çekip arayüz kontrollerine bağladık.
            VerileriYukle();
        }

        private void VerileriYukle()
        {
            // ComboBox'a düz metin (string) değil, doğrudan OOP nesne listesi bağladık.
            cmbUrunler.DataSource = _servis.Menu.ToList();
            cmbOdemeYontemi.DataSource = _servis.OdemeYontemleri.ToList();

            // 2. sekmedeki Menü tablosunu doldurduk.
            dgvMenu.DataSource = _servis.Menu.Select(u => new
            {
                u.Kod,
                u.Ad,
                u.Kategori,
                BazFiyat = $"{u.BazFiyat:N2} TL",
                KDV = $"%{u.VergiOrani * 100:0}",
                NetFiyat = $"{u.NetFiyatHesapla():N2} TL",
                Detay = u.RaporOlustur()
            }).ToList();

            // Program açılırken gün sonu rapor kutusunu güncel özetiyle doldurduk.
            txtGunSonuRapor.Text = _servis.GunSonuRaporuOlustur();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void nudMesafe_ValueChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnSiparisBaslat_Click(object sender, EventArgs e)
        {
            // Core katmanından fırlatılabilecek doğrulama hatalarını (örn: boş paket adresi)
            // yakalayıp programı çökertmeden kullanıcıya göstermek için try-catch kullandık.
            try
            {
                // RadioButton seçimine göre Masa veya Paket siparişi başlatıyoruz.
                Siparis yeniSiparis = rbMasa.Checked
                    ? _servis.MasaSiparisiBaslat((int)nudMasaNo.Value)
                    : _servis.PaketSiparisiBaslat(txtAdres.Text, nudMesafe.Value);

                txtFis.Clear();

                // Üstteki bilgi etiketinde yeni siparişin numarasını, tipini ve özetini gösterdik.
                lblAktifSiparis.Text = $"#{yeniSiparis.SiparisNo} - {yeniSiparis.SiparisTipi} ({yeniSiparis.DetayOzeti})";

                // Sağdaki sepet tablosunu ve tutarları sıfırlayıp güncelledik.
                SepetArayuzunuYenile();
            }
            catch (Exception ex)
            {
                HataGoster(ex.Message);
            }
        }
        private void SepetArayuzunuYenile()
        {
            // Servisteki aktif siparişi alıyoruz.
            var aktif = _servis.AktifSiparis;

            // Henüz aktif bir sipariş yoksa tabloyu ve tutar etiketlerini sıfırlayıp çıkıyoruz.
            if (aktif == null)
            {
                dgvSepet.DataSource = null;
                lblAraToplam.Text = "Ara Toplam : 0,00 TL";
                lblIndirim.Text = "İndirim : 0,00 TL";
                lblServis.Text = "Servis/Kurye : 0,00 TL";
                lblGenelToplam.Text = "GENEL TOPLAM : 0,00 TL";
                return;
            }

            // Aktif siparişin kalemlerini sepet tablosuna bağlıyoruz.
            dgvSepet.DataSource = aktif.Kalemler.ToList();

            //SiparisKalemi içindeki Urun nesnesi tabloda karmaşık görünmesin diye o sütunu gizledik.
            if (dgvSepet.Columns["Urun"] != null)
                dgvSepet.Columns["Urun"]!.Visible = false;


            lblAraToplam.Text = $"Ara Toplam : {aktif.AraToplamHesapla():N2} TL";
            lblIndirim.Text = $"İndirim : -{aktif.IndirimTutariHesapla():N2} TL";
            lblServis.Text = $"Servis/Kurye : {aktif.ServisUcretiHesapla():N2} TL";
            lblGenelToplam.Text = $"GENEL TOPLAM : {aktif.GenelToplamHesapla():N2} TL";
        }

        // Tüm catch bloklarında aynı MessageBox kodunu tekrar yazmamak için ortak hata metodu
        private static void HataGoster(string mesaj)
        {
            MessageBox.Show(mesaj, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void grpSiparisBaslat_Enter(object sender, EventArgs e)
        {

        }

        private void rbMasa_CheckedChanged(object sender, EventArgs e)
        {
            SiparisTipiAlanlariniGuncelle();
        }

        private void rbPaket_CheckedChanged(object sender, EventArgs e)
        {
            SiparisTipiAlanlariniGuncelle();
        }

        private void SiparisTipiAlanlariniGuncelle()
        {
            bool masaSecili = rbMasa.Checked;

            // Masa seçiliyse Masa No görünür, Adres ve Mesafe gizlenir
            lblMasaNo.Visible = masaSecili;
            nudMasaNo.Visible = masaSecili;

            lblAdres.Visible = !masaSecili;
            txtAdres.Visible = !masaSecili;
            lblMesafe.Visible = !masaSecili;
            nudMesafe.Visible = !masaSecili;
        }

        private void lblIndirim_Click(object sender, EventArgs e)
        {

        }

        private void btnSepeteEkle_Click(object sender, EventArgs e)
        {
            // Aktif sipariş başlatılmadan ekleme yapılırsa Core hata fırlatır;
            // bunu yakalayıp kullanıcıya uyarı göstermek için try-catch kullanıyoruz.
            try
            {

                if (cmbUrunler.SelectedItem is not Urun seciliUrun)
                {
                    HataGoster("Lütfen menüden bir ürün seçin.");
                    return;
                }

                // Seçilen Urun nesnesini ve adedi doğrudan Core servisine iletiyoruz.
                _servis.AktifSipariseUrunEkle(seciliUrun, (int)nudAdet.Value);

                // Sepet tablosunu ve sağdaki tutarları (Ara Toplam, Servis, Genel Toplam) güncelliyoruz.
                SepetArayuzunuYenile();
            }
            catch (Exception ex)
            {
                HataGoster(ex.Message);
            }
        }

        private void grpUrunEkle_Enter(object sender, EventArgs e)
        {

        }

        private void nudMasaNo_ValueChanged(object sender, EventArgs e)
        {

        }

        private void cmbOdemeYontemi_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Seçilen ödeme yönteminin Nakit, Kredi Kartı veya Yemek Kartı olduğunu bilmemize gerek yok.
            // IOdenebilir arayüzü üzerinden ortak KuralOzeti özelliğini alıp etikete yazdırıyoruz.
            if (cmbOdemeYontemi.SelectedItem is IOdenebilir yontem)
                lblOdemeKurali.Text = yontem.KuralOzeti;
        }


        private void cmbUrunler_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Seçilen öğenin Yiyecek, Icecek veya Tatli olup olmadığını if-else ile kontrol etmiyoruz.
            if (cmbUrunler.SelectedItem is IRaporlanabilir urun)
                lblUrunDetay.Text = urun.RaporOlustur();
        }

        private void btnSatirCikar_Click(object sender, EventArgs e)
        {
            try
            {
                // DataGridView'da o an seçili olan satırın arkasındaki bağlı OOP nesnesini (SiparisKalemi) alıyoruz.
                // Eğer kullanıcı tablodan bir satır seçmediyse uyarı verip çıkıyoruz.
                if (dgvSepet.CurrentRow?.DataBoundItem is not SiparisKalemi seciliKalem)
                {
                    HataGoster("Lütfen sepetten çıkarılacak satırı seçin.");
                    return;
                }

                // Çıkarma işlemini Form'da değil, Core servisinde ürün kodunu vererek yaptırıyoruz.
                _servis.AktifSiparistenUrunCikar(seciliKalem.UrunKodu);

                // Tablo ve tutarları yeniden hesaplatıp ekranda güncelliyoruz.
                SepetArayuzunuYenile();
            }
            catch (Exception ex)
            {
                HataGoster(ex.Message);
            }
        }

        private void btnKuponUygula_Click(object sender, EventArgs e)
        {
            try
            {
                // Kupon kodu doğrulamasını (OGRENCI10, HOSGELDIN15, VIP20 vb.) Form yapmaz;
                // metni Core servisine göndeririz, geçersizse Core KeyNotFoundException fırlatır.
                decimal indirim = _servis.AktifSipariseKuponUygula(txtKupon.Text);

                // İndirim tutarı ve yeni genel toplam ekranda güncellenir.
                SepetArayuzunuYenile();
                MessageBox.Show($"Kupon başarıyla uygulandı! İndirim tutarı: {indirim:N2} TL",
                    "Kupon Uygulandı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                HataGoster(ex.Message);
            }
            RaporSekmesiniYenile();
        }

        private void btnOdemeTamamla_Click(object sender, EventArgs e)
        {
            try
            {
                //ComboBox'tan bir IOdenebilir seçilmiş mi kontrol ediyoruz.
                if (cmbOdemeYontemi.SelectedItem is not IOdenebilir odemeYontemi)
                {
                    HataGoster("Lütfen bir ödeme yöntemi seçin.");
                    return;
                }

       
                string fis = _servis.AktifSiparisiTamamla(odemeYontemi);

                // Oluşan fişi sağ alttaki kutuya yazdırıp aktif sipariş ekranını sıfırlıyoruz.
                txtFis.Text = fis;
                lblAktifSiparis.Text = "Aktif sipariş yok";
                txtKupon.Clear();

                SepetArayuzunuYenile();
                RaporSekmesiniYenile();

                MessageBox.Show("Ödeme tamamlandı ve sipariş fişi oluşturuldu.",
                    "İşlem Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                // Örn: Sepet boşsa veya Yemek Kartı 2.500 TL limitini aşıyorsa hata burada yakalanır.
                HataGoster(ex.Message);
            }
        }

        private void btnSiparisIptal_Click(object sender, EventArgs e)
        {
            // Aktif siparişi Core üzerinden iptal edip arayüzü başlangıç haline döndürüyoruz.
            _servis.AktifSiparisiIptalEt();
            lblAktifSiparis.Text = "Aktif sipariş yok";
            txtKupon.Clear();
            SepetArayuzunuYenile();
            RaporSekmesiniYenile();
        }

        private void btnRaporYenile_Click(object sender, EventArgs e)
        {
            RaporSekmesiniYenile();
        }
        private void RaporSekmesiniYenile()
        {
            // 2. sekmedeki Tamamlanan Siparişler tablosunu Core'daki listeden özetleyerek dolduruyoruz.
            dgvTamamlananlar.DataSource = _servis.TamamlananSiparisler.Select(s => new
            {
                s.SiparisNo,
                Tip = s.SiparisTipi,
                Detay = s.DetayOzeti,
                Odeme = s.OdemeSonucu?.YontemAdi ?? "-",
                Tahsilat = $"{s.OdemeSonucu?.NetOdenenTutar ?? 0m:N2} TL",
                Saat = s.OlusturmaTarihi.ToString("HH:mm")
            }).ToList();

            // Gün sonu ciro ve ödeme/sipariş dağılımı raporunu Core'dan alıp yazdırıyoruz.
            txtGunSonuRapor.Text = _servis.GunSonuRaporuOlustur();
        }

    }
}

