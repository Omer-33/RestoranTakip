namespace RestoranTakip.UI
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
            tabAna = new TabControl();
            tabSiparis = new TabPage();
            grpOdeme = new GroupBox();
            btnSiparisIptal = new Button();
            btnOdemeTamamla = new Button();
            lblOdemeKurali = new Label();
            cmbOdemeYontemi = new ComboBox();
            lblOdemeYontemi = new Label();
            grpUrunEkle = new GroupBox();
            btnKuponUygula = new Button();
            txtKupon = new TextBox();
            lblKupon = new Label();
            lblUrunDetay = new Label();
            btnSatirCikar = new Button();
            btnSepeteEkle = new Button();
            lblAdet = new Label();
            nudAdet = new NumericUpDown();
            cmbUrunler = new ComboBox();
            lblUrun = new Label();
            grpSepet = new GroupBox();
            txtFis = new TextBox();
            lblServis = new Label();
            lblIndirim = new Label();
            lblGenelToplam = new Label();
            lblAraToplam = new Label();
            dgvSepet = new DataGridView();
            grpSiparisBaslat = new GroupBox();
            btnSiparisBaslat = new Button();
            lblAktifSiparis = new Label();
            nudMesafe = new NumericUpDown();
            lblMesafe = new Label();
            txtAdres = new TextBox();
            lblAdres = new Label();
            nudMasaNo = new NumericUpDown();
            lblMasaNo = new Label();
            rbPaket = new RadioButton();
            rbMasa = new RadioButton();
            tabRapor = new TabPage();
            grpTamamlananlar = new GroupBox();
            dgvTamamlananlar = new DataGridView();
            grpMenu = new GroupBox();
            dgvMenu = new DataGridView();
            grpGunSonu = new GroupBox();
            btnRaporYenile = new Button();
            txtGunSonuRapor = new TextBox();
            tabAna.SuspendLayout();
            tabSiparis.SuspendLayout();
            grpOdeme.SuspendLayout();
            grpUrunEkle.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudAdet).BeginInit();
            grpSepet.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSepet).BeginInit();
            grpSiparisBaslat.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudMesafe).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudMasaNo).BeginInit();
            tabRapor.SuspendLayout();
            grpTamamlananlar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTamamlananlar).BeginInit();
            grpMenu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMenu).BeginInit();
            grpGunSonu.SuspendLayout();
            SuspendLayout();
            // 
            // tabAna
            // 
            tabAna.Controls.Add(tabSiparis);
            tabAna.Controls.Add(tabRapor);
            tabAna.Dock = DockStyle.Fill;
            tabAna.Location = new Point(0, 0);
            tabAna.Name = "tabAna";
            tabAna.SelectedIndex = 0;
            tabAna.Size = new Size(1132, 673);
            tabAna.TabIndex = 0;
            // 
            // tabSiparis
            // 
            tabSiparis.Controls.Add(grpOdeme);
            tabSiparis.Controls.Add(grpUrunEkle);
            tabSiparis.Controls.Add(grpSepet);
            tabSiparis.Controls.Add(grpSiparisBaslat);
            tabSiparis.Location = new Point(4, 29);
            tabSiparis.Name = "tabSiparis";
            tabSiparis.Padding = new Padding(3);
            tabSiparis.Size = new Size(1124, 640);
            tabSiparis.TabIndex = 0;
            tabSiparis.Text = "Sipariş & Kasa İşlemleri";
            tabSiparis.UseVisualStyleBackColor = true;
            // 
            // grpOdeme
            // 
            grpOdeme.Controls.Add(btnSiparisIptal);
            grpOdeme.Controls.Add(btnOdemeTamamla);
            grpOdeme.Controls.Add(lblOdemeKurali);
            grpOdeme.Controls.Add(cmbOdemeYontemi);
            grpOdeme.Controls.Add(lblOdemeYontemi);
            grpOdeme.Location = new Point(0, 433);
            grpOdeme.Name = "grpOdeme";
            grpOdeme.Size = new Size(460, 199);
            grpOdeme.TabIndex = 3;
            grpOdeme.TabStop = false;
            grpOdeme.Text = "Ödeme ve Sipariş Fişi";
            // 
            // btnSiparisIptal
            // 
            btnSiparisIptal.BackColor = Color.Gray;
            btnSiparisIptal.FlatStyle = FlatStyle.Flat;
            btnSiparisIptal.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnSiparisIptal.ForeColor = Color.White;
            btnSiparisIptal.Location = new Point(262, 122);
            btnSiparisIptal.Name = "btnSiparisIptal";
            btnSiparisIptal.Size = new Size(148, 39);
            btnSiparisIptal.TabIndex = 4;
            btnSiparisIptal.Text = "Siparişi İptal Et";
            btnSiparisIptal.UseVisualStyleBackColor = false;
            btnSiparisIptal.Click += btnSiparisIptal_Click;
            // 
            // btnOdemeTamamla
            // 
            btnOdemeTamamla.BackColor = Color.FromArgb(0, 64, 0);
            btnOdemeTamamla.FlatStyle = FlatStyle.Flat;
            btnOdemeTamamla.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnOdemeTamamla.ForeColor = Color.White;
            btnOdemeTamamla.Location = new Point(9, 115);
            btnOdemeTamamla.Name = "btnOdemeTamamla";
            btnOdemeTamamla.Size = new Size(239, 52);
            btnOdemeTamamla.TabIndex = 3;
            btnOdemeTamamla.Text = "Ödemeyi Al ve Tamamla";
            btnOdemeTamamla.UseVisualStyleBackColor = false;
            btnOdemeTamamla.Click += btnOdemeTamamla_Click;
            // 
            // lblOdemeKurali
            // 
            lblOdemeKurali.Location = new Point(9, 78);
            lblOdemeKurali.Name = "lblOdemeKurali";
            lblOdemeKurali.Size = new Size(350, 34);
            lblOdemeKurali.TabIndex = 2;
            lblOdemeKurali.Text = "Ödeme kuralı burada görünecek.";
            // 
            // cmbOdemeYontemi
            // 
            cmbOdemeYontemi.FormattingEnabled = true;
            cmbOdemeYontemi.Location = new Point(138, 32);
            cmbOdemeYontemi.Name = "cmbOdemeYontemi";
            cmbOdemeYontemi.Size = new Size(312, 28);
            cmbOdemeYontemi.TabIndex = 1;
            cmbOdemeYontemi.SelectedIndexChanged += cmbOdemeYontemi_SelectedIndexChanged;
            // 
            // lblOdemeYontemi
            // 
            lblOdemeYontemi.AutoSize = true;
            lblOdemeYontemi.Location = new Point(9, 35);
            lblOdemeYontemi.Name = "lblOdemeYontemi";
            lblOdemeYontemi.Size = new Size(123, 20);
            lblOdemeYontemi.TabIndex = 0;
            lblOdemeYontemi.Text = "Ödeme Yöntemi :";
            // 
            // grpUrunEkle
            // 
            grpUrunEkle.Controls.Add(btnKuponUygula);
            grpUrunEkle.Controls.Add(txtKupon);
            grpUrunEkle.Controls.Add(lblKupon);
            grpUrunEkle.Controls.Add(lblUrunDetay);
            grpUrunEkle.Controls.Add(btnSatirCikar);
            grpUrunEkle.Controls.Add(btnSepeteEkle);
            grpUrunEkle.Controls.Add(lblAdet);
            grpUrunEkle.Controls.Add(nudAdet);
            grpUrunEkle.Controls.Add(cmbUrunler);
            grpUrunEkle.Controls.Add(lblUrun);
            grpUrunEkle.Location = new Point(3, 223);
            grpUrunEkle.Name = "grpUrunEkle";
            grpUrunEkle.Size = new Size(457, 211);
            grpUrunEkle.TabIndex = 2;
            grpUrunEkle.TabStop = false;
            grpUrunEkle.Text = "Ürün Ekleme ve Kupon";
            grpUrunEkle.Enter += grpUrunEkle_Enter;
            // 
            // btnKuponUygula
            // 
            btnKuponUygula.BackColor = Color.FromArgb(192, 192, 0);
            btnKuponUygula.FlatStyle = FlatStyle.Flat;
            btnKuponUygula.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnKuponUygula.ForeColor = Color.White;
            btnKuponUygula.Location = new Point(298, 145);
            btnKuponUygula.Name = "btnKuponUygula";
            btnKuponUygula.Size = new Size(133, 29);
            btnKuponUygula.TabIndex = 0;
            btnKuponUygula.Text = "Kupon Uygula";
            btnKuponUygula.UseVisualStyleBackColor = false;
            btnKuponUygula.Click += btnKuponUygula_Click;
            // 
            // txtKupon
            // 
            txtKupon.Location = new Point(110, 146);
            txtKupon.Name = "txtKupon";
            txtKupon.Size = new Size(182, 27);
            txtKupon.TabIndex = 7;
            // 
            // lblKupon
            // 
            lblKupon.AutoSize = true;
            lblKupon.Location = new Point(6, 149);
            lblKupon.Name = "lblKupon";
            lblKupon.Size = new Size(98, 20);
            lblKupon.TabIndex = 6;
            lblKupon.Text = "Kupon Kodu :";
            // 
            // lblUrunDetay
            // 
            lblUrunDetay.Location = new Point(6, 55);
            lblUrunDetay.Name = "lblUrunDetay";
            lblUrunDetay.Size = new Size(371, 36);
            lblUrunDetay.TabIndex = 5;
            lblUrunDetay.Text = "Seçilen ürünün fiyatı ve KDV bilgisi burada görünecek";
            // 
            // btnSatirCikar
            // 
            btnSatirCikar.BackColor = Color.Red;
            btnSatirCikar.FlatStyle = FlatStyle.Flat;
            btnSatirCikar.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnSatirCikar.ForeColor = Color.White;
            btnSatirCikar.Location = new Point(314, 92);
            btnSatirCikar.Name = "btnSatirCikar";
            btnSatirCikar.Size = new Size(133, 29);
            btnSatirCikar.TabIndex = 4;
            btnSatirCikar.Text = "Seçili Satırı Çıkar";
            btnSatirCikar.UseVisualStyleBackColor = false;
            btnSatirCikar.Click += btnSatirCikar_Click;
            // 
            // btnSepeteEkle
            // 
            btnSepeteEkle.BackColor = Color.FromArgb(0, 192, 0);
            btnSepeteEkle.FlatStyle = FlatStyle.Flat;
            btnSepeteEkle.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnSepeteEkle.ForeColor = Color.White;
            btnSepeteEkle.Location = new Point(171, 92);
            btnSepeteEkle.Name = "btnSepeteEkle";
            btnSepeteEkle.Size = new Size(137, 29);
            btnSepeteEkle.TabIndex = 3;
            btnSepeteEkle.Text = "Sepete Ekle";
            btnSepeteEkle.UseVisualStyleBackColor = false;
            btnSepeteEkle.Click += btnSepeteEkle_Click;
            // 
            // lblAdet
            // 
            lblAdet.Location = new Point(6, 98);
            lblAdet.Name = "lblAdet";
            lblAdet.Size = new Size(62, 37);
            lblAdet.TabIndex = 2;
            lblAdet.Text = "Adet :";
            // 
            // nudAdet
            // 
            nudAdet.Location = new Point(74, 94);
            nudAdet.Maximum = new decimal(new int[] { 50, 0, 0, 0 });
            nudAdet.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudAdet.Name = "nudAdet";
            nudAdet.Size = new Size(73, 27);
            nudAdet.TabIndex = 1;
            nudAdet.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // cmbUrunler
            // 
            cmbUrunler.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbUrunler.FormattingEnabled = true;
            cmbUrunler.Location = new Point(63, 22);
            cmbUrunler.Name = "cmbUrunler";
            cmbUrunler.Size = new Size(344, 28);
            cmbUrunler.TabIndex = 0;
            cmbUrunler.SelectedIndexChanged += cmbUrunler_SelectedIndexChanged;
            // 
            // lblUrun
            // 
            lblUrun.AutoSize = true;
            lblUrun.Location = new Point(6, 30);
            lblUrun.Name = "lblUrun";
            lblUrun.Size = new Size(47, 20);
            lblUrun.TabIndex = 0;
            lblUrun.Text = "Ürün :";
            // 
            // grpSepet
            // 
            grpSepet.Controls.Add(txtFis);
            grpSepet.Controls.Add(lblServis);
            grpSepet.Controls.Add(lblIndirim);
            grpSepet.Controls.Add(lblGenelToplam);
            grpSepet.Controls.Add(lblAraToplam);
            grpSepet.Controls.Add(dgvSepet);
            grpSepet.Location = new Point(466, 6);
            grpSepet.Name = "grpSepet";
            grpSepet.Size = new Size(650, 626);
            grpSepet.TabIndex = 1;
            grpSepet.TabStop = false;
            grpSepet.Text = "Aktif Sepet ve Tutarlar";
            // 
            // txtFis
            // 
            txtFis.BackColor = Color.White;
            txtFis.Font = new Font("Consolas", 9F, FontStyle.Regular, GraphicsUnit.Point, 162);
            txtFis.ForeColor = SystemColors.WindowText;
            txtFis.Location = new Point(6, 325);
            txtFis.Multiline = true;
            txtFis.Name = "txtFis";
            txtFis.ReadOnly = true;
            txtFis.ScrollBars = ScrollBars.Vertical;
            txtFis.Size = new Size(638, 295);
            txtFis.TabIndex = 5;
            // 
            // lblServis
            // 
            lblServis.Location = new Point(353, 242);
            lblServis.Name = "lblServis";
            lblServis.Size = new Size(176, 25);
            lblServis.TabIndex = 4;
            lblServis.Text = "Servis/Kurye : 0,00 TL";
            // 
            // lblIndirim
            // 
            lblIndirim.ForeColor = Color.Lime;
            lblIndirim.Location = new Point(6, 272);
            lblIndirim.Name = "lblIndirim";
            lblIndirim.Size = new Size(170, 25);
            lblIndirim.TabIndex = 3;
            lblIndirim.Text = "İndirim : -0,00 TL";
            lblIndirim.Click += lblIndirim_Click;
            // 
            // lblGenelToplam
            // 
            lblGenelToplam.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblGenelToplam.ForeColor = Color.FromArgb(0, 0, 192);
            lblGenelToplam.Location = new Point(353, 265);
            lblGenelToplam.Name = "lblGenelToplam";
            lblGenelToplam.Size = new Size(261, 38);
            lblGenelToplam.TabIndex = 2;
            lblGenelToplam.Text = "GENEL TOPLAM : 0,00 TL";
            // 
            // lblAraToplam
            // 
            lblAraToplam.Location = new Point(6, 247);
            lblAraToplam.Name = "lblAraToplam";
            lblAraToplam.Size = new Size(193, 25);
            lblAraToplam.TabIndex = 1;
            lblAraToplam.Text = "Ara Toplam : 0,00 TL";
            // 
            // dgvSepet
            // 
            dgvSepet.AllowUserToAddRows = false;
            dgvSepet.AllowUserToDeleteRows = false;
            dgvSepet.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSepet.BackgroundColor = SystemColors.ButtonHighlight;
            dgvSepet.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSepet.Location = new Point(0, 26);
            dgvSepet.Name = "dgvSepet";
            dgvSepet.ReadOnly = true;
            dgvSepet.RowHeadersWidth = 51;
            dgvSepet.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSepet.Size = new Size(629, 205);
            dgvSepet.TabIndex = 0;
            // 
            // grpSiparisBaslat
            // 
            grpSiparisBaslat.Controls.Add(btnSiparisBaslat);
            grpSiparisBaslat.Controls.Add(lblAktifSiparis);
            grpSiparisBaslat.Controls.Add(nudMesafe);
            grpSiparisBaslat.Controls.Add(lblMesafe);
            grpSiparisBaslat.Controls.Add(txtAdres);
            grpSiparisBaslat.Controls.Add(lblAdres);
            grpSiparisBaslat.Controls.Add(nudMasaNo);
            grpSiparisBaslat.Controls.Add(lblMasaNo);
            grpSiparisBaslat.Controls.Add(rbPaket);
            grpSiparisBaslat.Controls.Add(rbMasa);
            grpSiparisBaslat.Location = new Point(3, 6);
            grpSiparisBaslat.Name = "grpSiparisBaslat";
            grpSiparisBaslat.Size = new Size(457, 211);
            grpSiparisBaslat.TabIndex = 0;
            grpSiparisBaslat.TabStop = false;
            grpSiparisBaslat.Text = "1- Sipariş Oluştur (Masa/Paket)";
            grpSiparisBaslat.Enter += grpSiparisBaslat_Enter;
            // 
            // btnSiparisBaslat
            // 
            btnSiparisBaslat.BackColor = Color.Teal;
            btnSiparisBaslat.FlatStyle = FlatStyle.Flat;
            btnSiparisBaslat.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnSiparisBaslat.ForeColor = Color.White;
            btnSiparisBaslat.Location = new Point(39, 165);
            btnSiparisBaslat.Name = "btnSiparisBaslat";
            btnSiparisBaslat.Size = new Size(175, 36);
            btnSiparisBaslat.TabIndex = 5;
            btnSiparisBaslat.Text = "Siparişi Başlat";
            btnSiparisBaslat.UseVisualStyleBackColor = false;
            btnSiparisBaslat.Click += btnSiparisBaslat_Click;
            // 
            // lblAktifSiparis
            // 
            lblAktifSiparis.AutoSize = true;
            lblAktifSiparis.Location = new Point(234, 173);
            lblAktifSiparis.Name = "lblAktifSiparis";
            lblAktifSiparis.Size = new Size(113, 20);
            lblAktifSiparis.TabIndex = 4;
            lblAktifSiparis.Text = "Aktif sipariş yok";
            lblAktifSiparis.Click += label1_Click;
            // 
            // nudMesafe
            // 
            nudMesafe.Location = new Point(114, 108);
            nudMesafe.Maximum = new decimal(new int[] { 30, 0, 0, 0 });
            nudMesafe.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudMesafe.Name = "nudMesafe";
            nudMesafe.Size = new Size(72, 27);
            nudMesafe.TabIndex = 3;
            nudMesafe.Value = new decimal(new int[] { 1, 0, 0, 0 });
            nudMesafe.ValueChanged += nudMesafe_ValueChanged;
            // 
            // lblMesafe
            // 
            lblMesafe.Location = new Point(3, 110);
            lblMesafe.Name = "lblMesafe";
            lblMesafe.Size = new Size(105, 48);
            lblMesafe.TabIndex = 2;
            lblMesafe.Text = "Mesafe (km) :";
            // 
            // txtAdres
            // 
            txtAdres.Location = new Point(110, 62);
            txtAdres.Name = "txtAdres";
            txtAdres.Size = new Size(237, 27);
            txtAdres.TabIndex = 1;
            txtAdres.TextChanged += textBox1_TextChanged;
            // 
            // lblAdres
            // 
            lblAdres.Location = new Point(6, 63);
            lblAdres.Name = "lblAdres";
            lblAdres.Size = new Size(62, 25);
            lblAdres.TabIndex = 0;
            lblAdres.Text = "Adres :";
            lblAdres.Click += label2_Click;
            // 
            // nudMasaNo
            // 
            nudMasaNo.Location = new Point(97, 63);
            nudMasaNo.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudMasaNo.Name = "nudMasaNo";
            nudMasaNo.Size = new Size(89, 27);
            nudMasaNo.TabIndex = 0;
            nudMasaNo.Value = new decimal(new int[] { 1, 0, 0, 0 });
            nudMasaNo.ValueChanged += nudMasaNo_ValueChanged;
            // 
            // lblMasaNo
            // 
            lblMasaNo.Location = new Point(6, 63);
            lblMasaNo.Name = "lblMasaNo";
            lblMasaNo.Size = new Size(85, 32);
            lblMasaNo.TabIndex = 0;
            lblMasaNo.Text = "Masa No :";
            // 
            // rbPaket
            // 
            rbPaket.Location = new Point(199, 26);
            rbPaket.Name = "rbPaket";
            rbPaket.Size = new Size(219, 24);
            rbPaket.TabIndex = 0;
            rbPaket.Text = "Paket Servis";
            rbPaket.UseVisualStyleBackColor = true;
            rbPaket.CheckedChanged += rbPaket_CheckedChanged;
            // 
            // rbMasa
            // 
            rbMasa.Checked = true;
            rbMasa.Location = new Point(6, 26);
            rbMasa.Name = "rbMasa";
            rbMasa.Size = new Size(180, 24);
            rbMasa.TabIndex = 0;
            rbMasa.TabStop = true;
            rbMasa.Text = "Masa Siparişi";
            rbMasa.UseVisualStyleBackColor = true;
            rbMasa.CheckedChanged += rbMasa_CheckedChanged;
            // 
            // tabRapor
            // 
            tabRapor.Controls.Add(grpTamamlananlar);
            tabRapor.Controls.Add(grpMenu);
            tabRapor.Controls.Add(grpGunSonu);
            tabRapor.Location = new Point(4, 29);
            tabRapor.Name = "tabRapor";
            tabRapor.Padding = new Padding(3);
            tabRapor.Size = new Size(1124, 640);
            tabRapor.TabIndex = 1;
            tabRapor.Text = "Menü & Raporlar";
            tabRapor.UseVisualStyleBackColor = true;
            // 
            // grpTamamlananlar
            // 
            grpTamamlananlar.Controls.Add(dgvTamamlananlar);
            grpTamamlananlar.Location = new Point(8, 274);
            grpTamamlananlar.Name = "grpTamamlananlar";
            grpTamamlananlar.Size = new Size(541, 347);
            grpTamamlananlar.TabIndex = 2;
            grpTamamlananlar.TabStop = false;
            grpTamamlananlar.Text = "Tamamlanan Siparişler";
            // 
            // dgvTamamlananlar
            // 
            dgvTamamlananlar.AllowUserToAddRows = false;
            dgvTamamlananlar.AllowUserToDeleteRows = false;
            dgvTamamlananlar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTamamlananlar.BackgroundColor = Color.White;
            dgvTamamlananlar.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTamamlananlar.Dock = DockStyle.Fill;
            dgvTamamlananlar.Location = new Point(3, 23);
            dgvTamamlananlar.Name = "dgvTamamlananlar";
            dgvTamamlananlar.ReadOnly = true;
            dgvTamamlananlar.RowHeadersWidth = 51;
            dgvTamamlananlar.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTamamlananlar.Size = new Size(535, 321);
            dgvTamamlananlar.TabIndex = 0;
            // 
            // grpMenu
            // 
            grpMenu.Controls.Add(dgvMenu);
            grpMenu.Location = new Point(8, 6);
            grpMenu.Name = "grpMenu";
            grpMenu.Size = new Size(1108, 262);
            grpMenu.TabIndex = 1;
            grpMenu.TabStop = false;
            grpMenu.Text = "Menü Listesi ve Vergi / Fiyat Kuralları";
            // 
            // dgvMenu
            // 
            dgvMenu.AllowUserToAddRows = false;
            dgvMenu.AllowUserToDeleteRows = false;
            dgvMenu.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMenu.BackgroundColor = Color.White;
            dgvMenu.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMenu.Dock = DockStyle.Fill;
            dgvMenu.Location = new Point(3, 23);
            dgvMenu.Name = "dgvMenu";
            dgvMenu.ReadOnly = true;
            dgvMenu.RowHeadersWidth = 51;
            dgvMenu.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMenu.Size = new Size(1102, 236);
            dgvMenu.TabIndex = 0;
            // 
            // grpGunSonu
            // 
            grpGunSonu.Controls.Add(btnRaporYenile);
            grpGunSonu.Controls.Add(txtGunSonuRapor);
            grpGunSonu.Location = new Point(555, 274);
            grpGunSonu.Name = "grpGunSonu";
            grpGunSonu.Size = new Size(561, 347);
            grpGunSonu.TabIndex = 0;
            grpGunSonu.TabStop = false;
            grpGunSonu.Text = "Gün Sonu Özet Raporu";
            // 
            // btnRaporYenile
            // 
            btnRaporYenile.BackColor = Color.Blue;
            btnRaporYenile.FlatStyle = FlatStyle.Flat;
            btnRaporYenile.Font = new Font("Consolas", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnRaporYenile.ForeColor = Color.White;
            btnRaporYenile.Location = new Point(6, 40);
            btnRaporYenile.Name = "btnRaporYenile";
            btnRaporYenile.Size = new Size(159, 29);
            btnRaporYenile.TabIndex = 1;
            btnRaporYenile.Text = "Raporu Yenile";
            btnRaporYenile.UseVisualStyleBackColor = false;
            btnRaporYenile.Click += btnRaporYenile_Click;
            // 
            // txtGunSonuRapor
            // 
            txtGunSonuRapor.BackColor = Color.White;
            txtGunSonuRapor.Dock = DockStyle.Bottom;
            txtGunSonuRapor.Font = new Font("Consolas", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            txtGunSonuRapor.Location = new Point(3, 86);
            txtGunSonuRapor.Multiline = true;
            txtGunSonuRapor.Name = "txtGunSonuRapor";
            txtGunSonuRapor.ReadOnly = true;
            txtGunSonuRapor.ScrollBars = ScrollBars.Vertical;
            txtGunSonuRapor.Size = new Size(555, 258);
            txtGunSonuRapor.TabIndex = 0;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1132, 673);
            Controls.Add(tabAna);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Restoran & Kafe Sipariş Takip Sistemi";
            tabAna.ResumeLayout(false);
            tabSiparis.ResumeLayout(false);
            grpOdeme.ResumeLayout(false);
            grpOdeme.PerformLayout();
            grpUrunEkle.ResumeLayout(false);
            grpUrunEkle.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudAdet).EndInit();
            grpSepet.ResumeLayout(false);
            grpSepet.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSepet).EndInit();
            grpSiparisBaslat.ResumeLayout(false);
            grpSiparisBaslat.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudMesafe).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudMasaNo).EndInit();
            tabRapor.ResumeLayout(false);
            grpTamamlananlar.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvTamamlananlar).EndInit();
            grpMenu.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvMenu).EndInit();
            grpGunSonu.ResumeLayout(false);
            grpGunSonu.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabAna;
        private TabPage tabSiparis;
        private GroupBox grpOdeme;
        private GroupBox grpUrunEkle;
        private GroupBox grpSepet;
        private GroupBox grpSiparisBaslat;
        private TabPage tabRapor;
        private RadioButton rbMasa;
        private RadioButton rbPaket;
        private Label lblAdres;
        private NumericUpDown nudMasaNo;
        private Label lblMasaNo;
        private TextBox txtAdres;
        private NumericUpDown nudMesafe;
        private Label lblMesafe;
        private Button btnSiparisBaslat;
        private Label lblAktifSiparis;
        private ComboBox cmbUrunler;
        private Label lblUrun;
        private Label lblAdet;
        private NumericUpDown nudAdet;
        private Label lblUrunDetay;
        private Button btnSatirCikar;
        private Button btnSepeteEkle;
        private Button btnKuponUygula;
        private TextBox txtKupon;
        private Label lblKupon;
        private Label lblServis;
        private Label lblIndirim;
        private Label lblGenelToplam;
        private Label lblAraToplam;
        private DataGridView dgvSepet;
        private Button btnSiparisIptal;
        private Button btnOdemeTamamla;
        private Label lblOdemeKurali;
        private ComboBox cmbOdemeYontemi;
        private Label lblOdemeYontemi;
        private TextBox txtFis;
        private GroupBox grpTamamlananlar;
        private GroupBox grpMenu;
        private GroupBox grpGunSonu;
        private DataGridView dgvMenu;
        private DataGridView dgvTamamlananlar;
        private TextBox txtGunSonuRapor;
        private Button btnRaporYenile;
    }
}
