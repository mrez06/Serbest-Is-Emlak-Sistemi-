namespace EmlakSistemi
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        // ============================================================
        //  BÜTÜN DİZAYN BURADA YAZILIR (əl ilə, Designer olmadan)
        //  Sayt üslubunda 4 səhifə (tab) var:
        //    1) Evlər   2) Satıcılar   3) Alıcılar   4) Satılanlar
        //  Səhifələr arasında sol paneldəki düymələrlə keçilir.
        // ============================================================
        private void InitializeComponent()
        {
            Color navy = Color.FromArgb(27, 38, 59);       // tünd göy (header, düymələr)
            Color teal = Color.FromArgb(0, 150, 136);      // yaşıl-göy (əsas rəng)
            Color fon = Color.FromArgb(238, 242, 246);     // açıq boz fon
            Color boz = Color.FromArgb(110, 120, 135);     // yazı üçün boz
            Color aq = Color.FromArgb(246, 248, 251);      // filtr zolağının fonu

            // ---------- Kontrolları yaradırıq ----------
            panelTop = new Panel();
            lblLogo = new Label();
            lblSlogan = new Label();
            lblIstifadeci = new Label();
            btnCixis = new Button();

            panelSol = new Panel();
            lblMenu = new Label();
            btnNavEvler = new Button();
            btnNavSaticilar = new Button();
            btnNavAlicilar = new Button();
            btnNavSatilanlar = new Button();
            sepSol = new Panel();
            lblSolBasliq = new Label();
            lblSatisFaiz = new Label();
            pbSatis = new ProgressBar();
            lblSaylar = new Label();

            panelContent = new Panel();
            pageEvler = new Panel();
            panelEvFiltr = new Panel();
            panelEvAlt = new Panel();
            flowEvler = new FlowLayoutPanel();
            panelEvForm = new Panel();
            lblFormBasliq = new Label();
            pictureEv = new PictureBox();
            lblSekilYox = new Label();
            btnSekil = new Button();
            lblB = new Label(); txtBasliq = new TextBox();
            lblN = new Label(); cmbNovu = new ComboBox();
            lblS = new Label(); txtSeher = new TextBox();
            lblU = new Label(); txtUnvan = new TextBox();
            lblO = new Label(); numOtaq = new NumericUpDown();
            lblSa = new Label(); txtSahe = new TextBox();
            lblQ = new Label(); txtQiymet = new TextBox();
            lblT = new Label(); txtTelefon = new TextBox();
            lblSatici = new Label(); cmbSatici = new ComboBox();
            lblSt = new Label(); cmbStatus = new ComboBox();
            lblAlici = new Label(); cmbAlici = new ComboBox();
            lblTe = new Label(); txtTesvir = new TextBox();
            btnElave = new Button();
            btnYenile = new Button();
            btnSil = new Button();
            btnSatildi = new Button();
            btnFormTemiz = new Button();

            lblAxtar = new Label(); txtAxtar = new TextBox();
            lblFiltrNovu = new Label(); cmbFiltrNovu = new ComboBox();
            lblFiltrStatus = new Label(); cmbFiltrStatus = new ComboBox();
            lblSirala = new Label(); cmbSirala = new ComboBox();
            btnFiltrTemiz = new Button();

            pageSaticilar = new Panel();
            flowSaticilar = new FlowLayoutPanel();
            panelSaticiForm = new Panel();
            lblSaticiBasliq = new Label();
            lblSAd = new Label(); txtSAd = new TextBox();
            lblSSoyad = new Label(); txtSSoyad = new TextBox();
            lblSTel = new Label(); txtSTel = new TextBox();
            lblSSeher = new Label(); txtSSeher = new TextBox();
            lblSQeyd = new Label(); txtSQeyd = new TextBox();
            btnSaticiElave = new Button(); btnSaticiYenile = new Button();
            btnSaticiSil = new Button(); btnSaticiTemiz = new Button();
            lblSaticiInfo = new Label();

            pageAlicilar = new Panel();
            flowAlicilar = new FlowLayoutPanel();
            panelAliciForm = new Panel();
            lblAliciBasliq = new Label();
            lblAAd = new Label(); txtAAd = new TextBox();
            lblASoyad = new Label(); txtASoyad = new TextBox();
            lblATel = new Label(); txtATel = new TextBox();
            lblASeher = new Label(); txtASeher = new TextBox();
            lblAButce = new Label(); txtAButce = new TextBox();
            lblAAxtarish = new Label(); cmbAAxtarish = new ComboBox();
            lblAQeyd = new Label(); txtAQeyd = new TextBox();
            btnAliciElave = new Button(); btnAliciYenile = new Button();
            btnAliciSil = new Button(); btnAliciTemiz = new Button();
            lblAliciInfo = new Label();

            pageSatilanlar = new Panel();
            panelSatisUst = new Panel();
            lblSatisBasliq = new Label();
            flowSatilan = new FlowLayoutPanel();

            panelStatus = new Panel();
            lblStatistika = new Label();

            panelTop.SuspendLayout();
            panelSol.SuspendLayout();
            panelContent.SuspendLayout();
            pageEvler.SuspendLayout();
            panelEvFiltr.SuspendLayout();
            panelEvAlt.SuspendLayout();
            panelEvForm.SuspendLayout();
            pageSaticilar.SuspendLayout();
            panelSaticiForm.SuspendLayout();
            pageAlicilar.SuspendLayout();
            panelAliciForm.SuspendLayout();
            pageSatilanlar.SuspendLayout();
            panelSatisUst.SuspendLayout();
            panelStatus.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureEv).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numOtaq).BeginInit();
            SuspendLayout();

            Font lf = new Font("Segoe UI", 8.5F, FontStyle.Bold);   // etiket şrifti
            Font tf = new Font("Segoe UI", 9.5F);                   // giriş sahəsi şrifti

            // ================= HEADER (yuxarı zolaq) =================
            panelTop.BackColor = navy;
            panelTop.Controls.Add(btnCixis);
            panelTop.Controls.Add(lblIstifadeci);
            panelTop.Controls.Add(lblSlogan);
            panelTop.Controls.Add(lblLogo);
            panelTop.Dock = DockStyle.Top;
            panelTop.Size = new Size(1360, 64);

            lblLogo.AutoSize = true;
            lblLogo.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblLogo.ForeColor = Color.White;
            lblLogo.Location = new Point(20, 12);
            lblLogo.Text = "EMLAK";

            lblSlogan.AutoSize = true;
            lblSlogan.Font = new Font("Segoe UI", 10.5F);
            lblSlogan.ForeColor = Color.FromArgb(0, 200, 180);
            lblSlogan.Location = new Point(135, 24);
            lblSlogan.Text = "|   Ev alqı-satqısı sistemi";

            lblIstifadeci.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblIstifadeci.Font = new Font("Segoe UI", 10F);
            lblIstifadeci.ForeColor = Color.FromArgb(0, 200, 180);
            lblIstifadeci.Location = new Point(1010, 20);
            lblIstifadeci.Size = new Size(220, 24);
            lblIstifadeci.TextAlign = ContentAlignment.MiddleRight;
            lblIstifadeci.Text = "İstifadəçi:";

            btnCixis.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnCixis.BackColor = Color.Firebrick;
            btnCixis.Cursor = Cursors.Hand;
            btnCixis.FlatAppearance.BorderSize = 0;
            btnCixis.FlatStyle = FlatStyle.Flat;
            btnCixis.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnCixis.ForeColor = Color.White;
            btnCixis.Location = new Point(1246, 14);
            btnCixis.Size = new Size(94, 36);
            btnCixis.Text = "Çıxış";
            btnCixis.UseVisualStyleBackColor = false;
            btnCixis.Click += btnCixis_Click;

            // ================= SOL PANEL (menyu + göstəricilər) =================
            panelSol.AutoScroll = true;
            panelSol.BackColor = Color.White;
            panelSol.Dock = DockStyle.Left;
            panelSol.Size = new Size(246, 766);

            lblMenu.AutoSize = true;
            lblMenu.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblMenu.ForeColor = boz;
            lblMenu.Location = new Point(16, 12);
            lblMenu.Text = "MENYU";
            panelSol.Controls.Add(lblMenu);

            NavButton(btnNavEvler, "🏠   Evlər", 32);
            NavButton(btnNavSaticilar, "👤   Satıcılar", 76);
            NavButton(btnNavAlicilar, "🛒   Alıcılar", 120);
            NavButton(btnNavSatilanlar, "✅   Satılanlar", 164);
            btnNavEvler.Click += btnNavEvler_Click;
            btnNavSaticilar.Click += btnNavSaticilar_Click;
            btnNavAlicilar.Click += btnNavAlicilar_Click;
            btnNavSatilanlar.Click += btnNavSatilanlar_Click;

            sepSol.BackColor = Color.FromArgb(230, 234, 240);
            sepSol.Location = new Point(12, 214);
            sepSol.Size = new Size(212, 1);
            panelSol.Controls.Add(sepSol);

            lblSolBasliq.AutoSize = true;
            lblSolBasliq.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblSolBasliq.ForeColor = boz;
            lblSolBasliq.Location = new Point(16, 222);
            lblSolBasliq.Text = "ÜMUMİ GÖSTƏRİCİLƏR";
            panelSol.Controls.Add(lblSolBasliq);

            // Göstərici kartları (StatKart köməkçi metodu ilə yaradılır)
            lblCem = StatKart("Cəmi evlər", teal, 240, false);
            lblSatilir = StatKart("Satılır", Color.FromArgb(230, 126, 34), 300, false);
            lblSatilib = StatKart("Satılıb", Color.FromArgb(120, 130, 145), 360, false);
            lblDeyer = StatKart("Satışdakı evlərin dəyəri", Color.FromArgb(52, 101, 164), 420, false);
            lblOrta = StatKart("Orta qiymət", Color.FromArgb(142, 68, 173), 480, false);
            lblGelir = StatKart("GƏLİRİMİZ (3% komissiya)", Color.FromArgb(39, 174, 96), 540, true);

            lblSatisFaiz.AutoSize = true;
            lblSatisFaiz.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblSatisFaiz.ForeColor = navy;
            lblSatisFaiz.Location = new Point(16, 614);
            lblSatisFaiz.Text = "Satış faizi: %0";
            panelSol.Controls.Add(lblSatisFaiz);

            pbSatis.Location = new Point(16, 634);
            pbSatis.Size = new Size(208, 12);
            pbSatis.Minimum = 0;
            pbSatis.Maximum = 100;
            panelSol.Controls.Add(pbSatis);

            lblSaylar.AutoSize = true;
            lblSaylar.Font = new Font("Segoe UI", 8.5F);
            lblSaylar.ForeColor = boz;
            lblSaylar.Location = new Point(16, 654);
            lblSaylar.Text = "Satıcılar: 0   |   Alıcılar: 0";
            panelSol.Controls.Add(lblSaylar);

            // ================= MƏZMUN SAHƏSİ (4 səhifə) =================
            panelContent.BackColor = fon;
            panelContent.Controls.Add(pageEvler);
            panelContent.Controls.Add(pageSaticilar);
            panelContent.Controls.Add(pageAlicilar);
            panelContent.Controls.Add(pageSatilanlar);
            panelContent.Dock = DockStyle.Fill;

            // ---------- SƏHİFƏ 1: EVLƏR ----------
            pageEvler.BackColor = fon;
            pageEvler.Controls.Add(panelEvAlt);
            pageEvler.Controls.Add(panelEvFiltr);
            pageEvler.Dock = DockStyle.Fill;

            // Filtr zolağı (səhifənin yuxarısı)
            panelEvFiltr.BackColor = aq;
            panelEvFiltr.Controls.Add(btnFiltrTemiz);
            panelEvFiltr.Controls.Add(cmbSirala);
            panelEvFiltr.Controls.Add(lblSirala);
            panelEvFiltr.Controls.Add(cmbFiltrStatus);
            panelEvFiltr.Controls.Add(lblFiltrStatus);
            panelEvFiltr.Controls.Add(cmbFiltrNovu);
            panelEvFiltr.Controls.Add(lblFiltrNovu);
            panelEvFiltr.Controls.Add(txtAxtar);
            panelEvFiltr.Controls.Add(lblAxtar);
            panelEvFiltr.Dock = DockStyle.Top;
            panelEvFiltr.Size = new Size(1114, 54);

            lblAxtar.AutoSize = true;
            lblAxtar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblAxtar.ForeColor = navy;
            lblAxtar.Location = new Point(18, 19);
            lblAxtar.Text = "Axtar:";
            panelEvFiltr.Controls.Add(lblAxtar);

            txtAxtar.BorderStyle = BorderStyle.FixedSingle;
            txtAxtar.Font = new Font("Segoe UI", 10F);
            txtAxtar.Location = new Point(68, 14);
            txtAxtar.Size = new Size(190, 25);
            txtAxtar.TextChanged += txtAxtar_TextChanged;
            panelEvFiltr.Controls.Add(txtAxtar);

            // Xana yoxlaması: hərf/rəqəm yazılarkən qadağan və ErrorProvider xəbərdarlığı
            txtTelefon.KeyPress += Telefon_KeyPress;
            txtTelefon.TextChanged += Telefon_TextChanged;
            txtSTel.KeyPress += Telefon_KeyPress;
            txtSTel.TextChanged += Telefon_TextChanged;
            txtATel.KeyPress += Telefon_KeyPress;
            txtATel.TextChanged += Telefon_TextChanged;

            txtSahe.KeyPress += Rakam_KeyPress;
            txtSahe.TextChanged += Rakam_TextChanged;
            txtQiymet.KeyPress += Rakam_KeyPress;
            txtQiymet.TextChanged += Rakam_TextChanged;
            txtAButce.KeyPress += Rakam_KeyPress;
            txtAButce.TextChanged += Rakam_TextChanged;

            txtSAd.KeyPress += Ad_KeyPress;
            txtSSoyad.KeyPress += Ad_KeyPress;
            txtAAd.KeyPress += Ad_KeyPress;
            txtASoyad.KeyPress += Ad_KeyPress;

            lblFiltrNovu.AutoSize = true;
            lblFiltrNovu.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblFiltrNovu.ForeColor = navy;
            lblFiltrNovu.Location = new Point(274, 19);
            lblFiltrNovu.Text = "Növü:";
            panelEvFiltr.Controls.Add(lblFiltrNovu);

            cmbFiltrNovu.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFiltrNovu.Font = new Font("Segoe UI", 10F);
            cmbFiltrNovu.Items.AddRange(new object[] { "Hamısı", "Mənzil", "Həyət evi", "Villa" });
            cmbFiltrNovu.Location = new Point(322, 14);
            cmbFiltrNovu.Size = new Size(115, 25);
            cmbFiltrNovu.SelectedIndexChanged += cmbFiltr_SelectedIndexChanged;
            panelEvFiltr.Controls.Add(cmbFiltrNovu);

            lblFiltrStatus.AutoSize = true;
            lblFiltrStatus.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblFiltrStatus.ForeColor = navy;
            lblFiltrStatus.Location = new Point(454, 19);
            lblFiltrStatus.Text = "Status:";
            panelEvFiltr.Controls.Add(lblFiltrStatus);

            cmbFiltrStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFiltrStatus.Font = new Font("Segoe UI", 10F);
            cmbFiltrStatus.Items.AddRange(new object[] { "Hamısı", "Satılır", "Satılıb" });
            cmbFiltrStatus.Location = new Point(512, 14);
            cmbFiltrStatus.Size = new Size(108, 25);
            cmbFiltrStatus.SelectedIndexChanged += cmbFiltr_SelectedIndexChanged;
            panelEvFiltr.Controls.Add(cmbFiltrStatus);

            lblSirala.AutoSize = true;
            lblSirala.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblSirala.ForeColor = navy;
            lblSirala.Location = new Point(638, 19);
            lblSirala.Text = "Sırala:";
            panelEvFiltr.Controls.Add(lblSirala);

            cmbSirala.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSirala.Font = new Font("Segoe UI", 10F);
            cmbSirala.Items.AddRange(new object[] { "Ən yeni", "Qiymət: artan", "Qiymət: azalan", "Sahə: böyük əvvəl" });
            cmbSirala.Location = new Point(686, 14);
            cmbSirala.Size = new Size(150, 25);
            cmbSirala.SelectedIndexChanged += cmbFiltr_SelectedIndexChanged;
            panelEvFiltr.Controls.Add(cmbSirala);

            btnFiltrTemiz.BackColor = navy;
            btnFiltrTemiz.Cursor = Cursors.Hand;
            btnFiltrTemiz.FlatAppearance.BorderSize = 0;
            btnFiltrTemiz.FlatStyle = FlatStyle.Flat;
            btnFiltrTemiz.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnFiltrTemiz.ForeColor = Color.White;
            btnFiltrTemiz.Location = new Point(852, 13);
            btnFiltrTemiz.Size = new Size(100, 28);
            btnFiltrTemiz.Text = "Təmizlə";
            btnFiltrTemiz.UseVisualStyleBackColor = false;
            btnFiltrTemiz.Click += btnFiltrTemiz_Click;
            panelEvFiltr.Controls.Add(btnFiltrTemiz);

            // Filtrdən aşağı hissə: solda kartlar, sağda forma
            panelEvAlt.BackColor = fon;
            panelEvAlt.Controls.Add(flowEvler);
            panelEvAlt.Controls.Add(panelEvForm);
            panelEvAlt.Dock = DockStyle.Fill;

            flowEvler.AutoScroll = true;
            flowEvler.BackColor = fon;
            flowEvler.Dock = DockStyle.Fill;
            flowEvler.Padding = new Padding(18, 16, 4, 16);

            panelEvForm.AutoScroll = true;
            panelEvForm.BackColor = Color.White;
            panelEvForm.Dock = DockStyle.Right;
            panelEvForm.Size = new Size(350, 712);

            lblFormBasliq.AutoSize = true;
            lblFormBasliq.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblFormBasliq.ForeColor = navy;
            lblFormBasliq.Location = new Point(20, 12);
            lblFormBasliq.Text = "Ev məlumatları";
            panelEvForm.Controls.Add(lblFormBasliq);

            pictureEv.BackColor = Color.FromArgb(233, 238, 243);
            pictureEv.Location = new Point(20, 44);
            pictureEv.Size = new Size(300, 100);
            pictureEv.SizeMode = PictureBoxSizeMode.Zoom;
            pictureEv.TabStop = false;
            panelEvForm.Controls.Add(pictureEv);

            lblSekilYox.AutoSize = false;
            lblSekilYox.BackColor = Color.FromArgb(233, 238, 243);
            lblSekilYox.Font = new Font("Segoe UI", 9.5F);
            lblSekilYox.ForeColor = Color.Gray;
            lblSekilYox.Location = new Point(20, 82);
            lblSekilYox.Size = new Size(300, 24);
            lblSekilYox.TextAlign = ContentAlignment.MiddleCenter;
            lblSekilYox.Text = "Şəkil yoxdur";
            panelEvForm.Controls.Add(lblSekilYox);
            lblSekilYox.BringToFront();

            btnSekil.BackColor = teal;
            btnSekil.Cursor = Cursors.Hand;
            btnSekil.FlatAppearance.BorderSize = 0;
            btnSekil.FlatStyle = FlatStyle.Flat;
            btnSekil.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnSekil.ForeColor = Color.White;
            btnSekil.Location = new Point(20, 150);
            btnSekil.Size = new Size(300, 28);
            btnSekil.Text = "Şəkil seç...";
            btnSekil.UseVisualStyleBackColor = false;
            btnSekil.Click += btnSekil_Click;
            panelEvForm.Controls.Add(btnSekil);

            lblB.AutoSize = true; lblB.Font = lf; lblB.ForeColor = boz; lblB.Location = new Point(20, 184); lblB.Text = "Başlıq";
            txtBasliq.BorderStyle = BorderStyle.FixedSingle; txtBasliq.Font = tf;
            txtBasliq.Location = new Point(20, 200); txtBasliq.Size = new Size(300, 24);
            panelEvForm.Controls.Add(lblB); panelEvForm.Controls.Add(txtBasliq);

            lblN.AutoSize = true; lblN.Font = lf; lblN.ForeColor = boz; lblN.Location = new Point(20, 226); lblN.Text = "Növü";
            cmbNovu.DropDownStyle = ComboBoxStyle.DropDownList; cmbNovu.Font = tf;
            cmbNovu.Items.AddRange(new object[] { "Mənzil", "Həyət evi", "Villa" });
            cmbNovu.Location = new Point(20, 242); cmbNovu.Size = new Size(300, 24);
            panelEvForm.Controls.Add(lblN); panelEvForm.Controls.Add(cmbNovu);

            lblS.AutoSize = true; lblS.Font = lf; lblS.ForeColor = boz; lblS.Location = new Point(20, 268); lblS.Text = "Şəhər";
            txtSeher.BorderStyle = BorderStyle.FixedSingle; txtSeher.Font = tf;
            txtSeher.Location = new Point(20, 284); txtSeher.Size = new Size(300, 24);
            panelEvForm.Controls.Add(lblS); panelEvForm.Controls.Add(txtSeher);

            lblU.AutoSize = true; lblU.Font = lf; lblU.ForeColor = boz; lblU.Location = new Point(20, 310); lblU.Text = "Ünvan";
            txtUnvan.BorderStyle = BorderStyle.FixedSingle; txtUnvan.Font = tf;
            txtUnvan.Location = new Point(20, 326); txtUnvan.Size = new Size(300, 24);
            panelEvForm.Controls.Add(lblU); panelEvForm.Controls.Add(txtUnvan);

            lblO.AutoSize = true; lblO.Font = lf; lblO.ForeColor = boz; lblO.Location = new Point(20, 352); lblO.Text = "Otaq sayı";
            numOtaq.Font = tf; numOtaq.Location = new Point(20, 368); numOtaq.Size = new Size(145, 24);
            numOtaq.Minimum = 1; numOtaq.Maximum = 30; numOtaq.Value = 1;
            panelEvForm.Controls.Add(lblO); panelEvForm.Controls.Add(numOtaq);

            lblSa.AutoSize = true; lblSa.Font = lf; lblSa.ForeColor = boz; lblSa.Location = new Point(175, 352); lblSa.Text = "Sahə (m²)";
            txtSahe.BorderStyle = BorderStyle.FixedSingle; txtSahe.Font = tf;
            txtSahe.Location = new Point(175, 368); txtSahe.Size = new Size(145, 24);
            panelEvForm.Controls.Add(lblSa); panelEvForm.Controls.Add(txtSahe);

            lblQ.AutoSize = true; lblQ.Font = lf; lblQ.ForeColor = boz; lblQ.Location = new Point(20, 394); lblQ.Text = "Qiymət (₼)";
            txtQiymet.BorderStyle = BorderStyle.FixedSingle; txtQiymet.Font = tf;
            txtQiymet.Location = new Point(20, 410); txtQiymet.Size = new Size(145, 24);
            panelEvForm.Controls.Add(lblQ); panelEvForm.Controls.Add(txtQiymet);

            lblT.AutoSize = true; lblT.Font = lf; lblT.ForeColor = boz; lblT.Location = new Point(175, 394); lblT.Text = "Telefon";
            txtTelefon.BorderStyle = BorderStyle.FixedSingle; txtTelefon.Font = tf;
            txtTelefon.Location = new Point(175, 410); txtTelefon.Size = new Size(145, 24);
            panelEvForm.Controls.Add(lblT); panelEvForm.Controls.Add(txtTelefon);

            lblSatici.AutoSize = true; lblSatici.Font = lf; lblSatici.ForeColor = boz; lblSatici.Location = new Point(20, 436); lblSatici.Text = "Satıcı";
            cmbSatici.DropDownStyle = ComboBoxStyle.DropDownList; cmbSatici.Font = tf;
            cmbSatici.Location = new Point(20, 452); cmbSatici.Size = new Size(300, 24);
            panelEvForm.Controls.Add(lblSatici); panelEvForm.Controls.Add(cmbSatici);

            lblSt.AutoSize = true; lblSt.Font = lf; lblSt.ForeColor = boz; lblSt.Location = new Point(20, 478); lblSt.Text = "Status";
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList; cmbStatus.Font = tf;
            cmbStatus.Items.AddRange(new object[] { "Satılır", "Satılıb" });
            cmbStatus.Location = new Point(20, 494); cmbStatus.Size = new Size(145, 24);
            panelEvForm.Controls.Add(lblSt); panelEvForm.Controls.Add(cmbStatus);

            lblAlici.AutoSize = true; lblAlici.Font = lf; lblAlici.ForeColor = boz; lblAlici.Location = new Point(175, 478); lblAlici.Text = "Alıcı (satılanda)";
            cmbAlici.DropDownStyle = ComboBoxStyle.DropDownList; cmbAlici.Font = tf;
            cmbAlici.Location = new Point(175, 494); cmbAlici.Size = new Size(145, 24);
            panelEvForm.Controls.Add(lblAlici); panelEvForm.Controls.Add(cmbAlici);

            lblTe.AutoSize = true; lblTe.Font = lf; lblTe.ForeColor = boz; lblTe.Location = new Point(20, 520); lblTe.Text = "Təsvir";
            txtTesvir.BorderStyle = BorderStyle.FixedSingle; txtTesvir.Font = tf;
            txtTesvir.Multiline = true; txtTesvir.ScrollBars = ScrollBars.Vertical;
            txtTesvir.Location = new Point(20, 536); txtTesvir.Size = new Size(300, 42);
            panelEvForm.Controls.Add(lblTe); panelEvForm.Controls.Add(txtTesvir);

            ConfigButton(btnElave, "Yeni əlavə et", teal, new Point(20, 588), new Size(145, 34));
            ConfigButton(btnYenile, "Yenilə", Color.FromArgb(52, 101, 164), new Point(175, 588), new Size(145, 34));
            ConfigButton(btnSil, "Sil", Color.Firebrick, new Point(20, 630), new Size(95, 32));
            ConfigButton(btnSatildi, "Satıldı", Color.FromArgb(230, 126, 34), new Point(122, 630), new Size(95, 32));
            ConfigButton(btnFormTemiz, "Təmizlə", Color.Gray, new Point(224, 630), new Size(96, 32));
            btnElave.Click += btnElave_Click;
            btnYenile.Click += btnYenile_Click;
            btnSil.Click += btnSil_Click;
            btnSatildi.Click += btnSatildi_Click;
            btnFormTemiz.Click += btnFormTemiz_Click;
            panelEvForm.Controls.Add(btnElave);
            panelEvForm.Controls.Add(btnYenile);
            panelEvForm.Controls.Add(btnSil);
            panelEvForm.Controls.Add(btnSatildi);
            panelEvForm.Controls.Add(btnFormTemiz);

            // ---------- SƏHİFƏ 2: SATICILAR ----------
            pageSaticilar.BackColor = fon;
            pageSaticilar.Controls.Add(flowSaticilar);
            pageSaticilar.Controls.Add(panelSaticiForm);
            pageSaticilar.Dock = DockStyle.Fill;
            pageSaticilar.Visible = false;

            flowSaticilar.AutoScroll = true;
            flowSaticilar.BackColor = fon;
            flowSaticilar.Dock = DockStyle.Fill;
            flowSaticilar.Padding = new Padding(18, 16, 4, 16);

            panelSaticiForm.AutoScroll = true;
            panelSaticiForm.BackColor = Color.White;
            panelSaticiForm.Dock = DockStyle.Right;
            panelSaticiForm.Size = new Size(350, 766);

            lblSaticiBasliq.AutoSize = true;
            lblSaticiBasliq.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblSaticiBasliq.ForeColor = navy;
            lblSaticiBasliq.Location = new Point(20, 12);
            lblSaticiBasliq.Text = "Satıcı məlumatları";
            panelSaticiForm.Controls.Add(lblSaticiBasliq);

            lblSAd.AutoSize = true; lblSAd.Font = lf; lblSAd.ForeColor = boz; lblSAd.Location = new Point(20, 48); lblSAd.Text = "Ad";
            txtSAd.BorderStyle = BorderStyle.FixedSingle; txtSAd.Font = tf;
            txtSAd.Location = new Point(20, 64); txtSAd.Size = new Size(145, 24);
            panelSaticiForm.Controls.Add(lblSAd); panelSaticiForm.Controls.Add(txtSAd);

            lblSSoyad.AutoSize = true; lblSSoyad.Font = lf; lblSSoyad.ForeColor = boz; lblSSoyad.Location = new Point(175, 48); lblSSoyad.Text = "Soyad";
            txtSSoyad.BorderStyle = BorderStyle.FixedSingle; txtSSoyad.Font = tf;
            txtSSoyad.Location = new Point(175, 64); txtSSoyad.Size = new Size(145, 24);
            panelSaticiForm.Controls.Add(lblSSoyad); panelSaticiForm.Controls.Add(txtSSoyad);

            lblSTel.AutoSize = true; lblSTel.Font = lf; lblSTel.ForeColor = boz; lblSTel.Location = new Point(20, 96); lblSTel.Text = "Telefon";
            txtSTel.BorderStyle = BorderStyle.FixedSingle; txtSTel.Font = tf;
            txtSTel.Location = new Point(20, 112); txtSTel.Size = new Size(300, 24);
            panelSaticiForm.Controls.Add(lblSTel); panelSaticiForm.Controls.Add(txtSTel);

            lblSSeher.AutoSize = true; lblSSeher.Font = lf; lblSSeher.ForeColor = boz; lblSSeher.Location = new Point(20, 144); lblSSeher.Text = "Şəhər";
            txtSSeher.BorderStyle = BorderStyle.FixedSingle; txtSSeher.Font = tf;
            txtSSeher.Location = new Point(20, 160); txtSSeher.Size = new Size(300, 24);
            panelSaticiForm.Controls.Add(lblSSeher); panelSaticiForm.Controls.Add(txtSSeher);

            lblSQeyd.AutoSize = true; lblSQeyd.Font = lf; lblSQeyd.ForeColor = boz; lblSQeyd.Location = new Point(20, 192); lblSQeyd.Text = "Qeyd";
            txtSQeyd.BorderStyle = BorderStyle.FixedSingle; txtSQeyd.Font = tf;
            txtSQeyd.Multiline = true; txtSQeyd.ScrollBars = ScrollBars.Vertical;
            txtSQeyd.Location = new Point(20, 208); txtSQeyd.Size = new Size(300, 90);
            panelSaticiForm.Controls.Add(lblSQeyd); panelSaticiForm.Controls.Add(txtSQeyd);

            ConfigButton(btnSaticiElave, "Yeni satıcı əlavə et", teal, new Point(20, 312), new Size(145, 36));
            ConfigButton(btnSaticiYenile, "Yenilə", Color.FromArgb(52, 101, 164), new Point(175, 312), new Size(145, 36));
            ConfigButton(btnSaticiSil, "Sil", Color.Firebrick, new Point(20, 356), new Size(145, 34));
            ConfigButton(btnSaticiTemiz, "Formu təmizlə", Color.Gray, new Point(175, 356), new Size(145, 34));
            btnSaticiElave.Click += btnSaticiElave_Click;
            btnSaticiYenile.Click += btnSaticiYenile_Click;
            btnSaticiSil.Click += btnSaticiSil_Click;
            btnSaticiTemiz.Click += btnSaticiTemiz_Click;
            panelSaticiForm.Controls.Add(btnSaticiElave);
            panelSaticiForm.Controls.Add(btnSaticiYenile);
            panelSaticiForm.Controls.Add(btnSaticiSil);
            panelSaticiForm.Controls.Add(btnSaticiTemiz);

            lblSaticiInfo.Font = new Font("Segoe UI", 8.5F);
            lblSaticiInfo.ForeColor = boz;
            lblSaticiInfo.Location = new Point(20, 404);
            lblSaticiInfo.Size = new Size(300, 56);
            lblSaticiInfo.Text = "Satıcını redaktə etmək üçün soldakı kartına klikləyin.\nEvi olan satıcı silinə bilməz.";
            panelSaticiForm.Controls.Add(lblSaticiInfo);

            // ---------- SƏHİFƏ 3: ALICILAR ----------
            pageAlicilar.BackColor = fon;
            pageAlicilar.Controls.Add(flowAlicilar);
            pageAlicilar.Controls.Add(panelAliciForm);
            pageAlicilar.Dock = DockStyle.Fill;
            pageAlicilar.Visible = false;

            flowAlicilar.AutoScroll = true;
            flowAlicilar.BackColor = fon;
            flowAlicilar.Dock = DockStyle.Fill;
            flowAlicilar.Padding = new Padding(18, 16, 4, 16);

            panelAliciForm.AutoScroll = true;
            panelAliciForm.BackColor = Color.White;
            panelAliciForm.Dock = DockStyle.Right;
            panelAliciForm.Size = new Size(350, 766);

            lblAliciBasliq.AutoSize = true;
            lblAliciBasliq.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblAliciBasliq.ForeColor = navy;
            lblAliciBasliq.Location = new Point(20, 12);
            lblAliciBasliq.Text = "Alıcı məlumatları";
            panelAliciForm.Controls.Add(lblAliciBasliq);

            lblAAd.AutoSize = true; lblAAd.Font = lf; lblAAd.ForeColor = boz; lblAAd.Location = new Point(20, 48); lblAAd.Text = "Ad";
            txtAAd.BorderStyle = BorderStyle.FixedSingle; txtAAd.Font = tf;
            txtAAd.Location = new Point(20, 64); txtAAd.Size = new Size(145, 24);
            panelAliciForm.Controls.Add(lblAAd); panelAliciForm.Controls.Add(txtAAd);

            lblASoyad.AutoSize = true; lblASoyad.Font = lf; lblASoyad.ForeColor = boz; lblASoyad.Location = new Point(175, 48); lblASoyad.Text = "Soyad";
            txtASoyad.BorderStyle = BorderStyle.FixedSingle; txtASoyad.Font = tf;
            txtASoyad.Location = new Point(175, 64); txtASoyad.Size = new Size(145, 24);
            panelAliciForm.Controls.Add(lblASoyad); panelAliciForm.Controls.Add(txtASoyad);

            lblATel.AutoSize = true; lblATel.Font = lf; lblATel.ForeColor = boz; lblATel.Location = new Point(20, 96); lblATel.Text = "Telefon";
            txtATel.BorderStyle = BorderStyle.FixedSingle; txtATel.Font = tf;
            txtATel.Location = new Point(20, 112); txtATel.Size = new Size(300, 24);
            panelAliciForm.Controls.Add(lblATel); panelAliciForm.Controls.Add(txtATel);

            lblASeher.AutoSize = true; lblASeher.Font = lf; lblASeher.ForeColor = boz; lblASeher.Location = new Point(20, 144); lblASeher.Text = "Şəhər";
            txtASeher.BorderStyle = BorderStyle.FixedSingle; txtASeher.Font = tf;
            txtASeher.Location = new Point(20, 160); txtASeher.Size = new Size(145, 24);
            panelAliciForm.Controls.Add(lblASeher); panelAliciForm.Controls.Add(txtASeher);

            lblAButce.AutoSize = true; lblAButce.Font = lf; lblAButce.ForeColor = boz; lblAButce.Location = new Point(175, 144); lblAButce.Text = "Büdcə (₼)";
            txtAButce.BorderStyle = BorderStyle.FixedSingle; txtAButce.Font = tf;
            txtAButce.Location = new Point(175, 160); txtAButce.Size = new Size(145, 24);
            panelAliciForm.Controls.Add(lblAButce); panelAliciForm.Controls.Add(txtAButce);

            lblAAxtarish.AutoSize = true; lblAAxtarish.Font = lf; lblAAxtarish.ForeColor = boz; lblAAxtarish.Location = new Point(20, 192); lblAAxtarish.Text = "Axtardığı ev növü";
            cmbAAxtarish.DropDownStyle = ComboBoxStyle.DropDownList; cmbAAxtarish.Font = tf;
            cmbAAxtarish.Items.AddRange(new object[] { "Fərqi yoxdur", "Mənzil", "Həyət evi", "Villa" });
            cmbAAxtarish.Location = new Point(20, 208); cmbAAxtarish.Size = new Size(300, 24);
            panelAliciForm.Controls.Add(lblAAxtarish); panelAliciForm.Controls.Add(cmbAAxtarish);

            lblAQeyd.AutoSize = true; lblAQeyd.Font = lf; lblAQeyd.ForeColor = boz; lblAQeyd.Location = new Point(20, 240); lblAQeyd.Text = "Qeyd";
            txtAQeyd.BorderStyle = BorderStyle.FixedSingle; txtAQeyd.Font = tf;
            txtAQeyd.Multiline = true; txtAQeyd.ScrollBars = ScrollBars.Vertical;
            txtAQeyd.Location = new Point(20, 256); txtAQeyd.Size = new Size(300, 80);
            panelAliciForm.Controls.Add(lblAQeyd); panelAliciForm.Controls.Add(txtAQeyd);

            ConfigButton(btnAliciElave, "Yeni alıcı əlavə et", teal, new Point(20, 348), new Size(145, 36));
            ConfigButton(btnAliciYenile, "Yenilə", Color.FromArgb(52, 101, 164), new Point(175, 348), new Size(145, 36));
            ConfigButton(btnAliciSil, "Sil", Color.Firebrick, new Point(20, 392), new Size(145, 34));
            ConfigButton(btnAliciTemiz, "Formu təmizlə", Color.Gray, new Point(175, 392), new Size(145, 34));
            btnAliciElave.Click += btnAliciElave_Click;
            btnAliciYenile.Click += btnAliciYenile_Click;
            btnAliciSil.Click += btnAliciSil_Click;
            btnAliciTemiz.Click += btnAliciTemiz_Click;
            panelAliciForm.Controls.Add(btnAliciElave);
            panelAliciForm.Controls.Add(btnAliciYenile);
            panelAliciForm.Controls.Add(btnAliciSil);
            panelAliciForm.Controls.Add(btnAliciTemiz);

            lblAliciInfo.Font = new Font("Segoe UI", 8.5F);
            lblAliciInfo.ForeColor = boz;
            lblAliciInfo.Location = new Point(20, 440);
            lblAliciInfo.Size = new Size(300, 60);
            lblAliciInfo.Text = "Alıcını redaktə etmək üçün soldakı kartına klikləyin.\nEv satarkən «Evlər» bölməsində bu alıcını seçin.\nEv almış alıcı silinə bilməz.";
            panelAliciForm.Controls.Add(lblAliciInfo);

            // ---------- SƏHİFƏ 4: SATILANLAR ----------
            pageSatilanlar.BackColor = fon;
            pageSatilanlar.Controls.Add(flowSatilan);
            pageSatilanlar.Controls.Add(panelSatisUst);
            pageSatilanlar.Dock = DockStyle.Fill;
            pageSatilanlar.Visible = false;

            panelSatisUst.BackColor = Color.White;
            panelSatisUst.Dock = DockStyle.Top;
            panelSatisUst.Size = new Size(1114, 122);

            lblSatisBasliq.AutoSize = true;
            lblSatisBasliq.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblSatisBasliq.ForeColor = boz;
            lblSatisBasliq.Location = new Point(20, 12);
            lblSatisBasliq.Text = "SATIŞ HESABATI";
            panelSatisUst.Controls.Add(lblSatisBasliq);

            lblYekunSay = YekunKart(panelSatisUst, "Satılan evlər", teal, 20, 220);
            lblYekunDeyer = YekunKart(panelSatisUst, "Ümumi satış dəyəri", Color.FromArgb(52, 101, 164), 256, 220);
            lblYekunGelir = YekunKart(panelSatisUst, "GƏLİRİMİZ (3% komissiya)", Color.FromArgb(39, 174, 96), 492, 220);
            lblYekunMaks = YekunKart(panelSatisUst, "Ən bahalı satış", Color.FromArgb(142, 68, 173), 728, 220);

            flowSatilan.AutoScroll = true;
            flowSatilan.BackColor = fon;
            flowSatilan.Dock = DockStyle.Fill;
            flowSatilan.Padding = new Padding(18, 10, 4, 16);

            // ================= ALT STATUS ZOLAĞI =================
            panelStatus.BackColor = navy;
            panelStatus.Controls.Add(lblStatistika);
            panelStatus.Dock = DockStyle.Bottom;
            panelStatus.Size = new Size(1360, 30);

            lblStatistika.AutoSize = true;
            lblStatistika.Font = new Font("Segoe UI", 9F);
            lblStatistika.ForeColor = Color.White;
            lblStatistika.Location = new Point(16, 6);
            lblStatistika.Text = "";
            panelStatus.Controls.Add(lblStatistika);

            // ================= MAINFORM =================
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = fon;
            ClientSize = new Size(1360, 860);
            // Sıra vacibdir: əvvəl Fill, sonra kənar panellər, ən sonda Top/Bottom
            Controls.Add(panelContent);
            Controls.Add(panelSol);
            Controls.Add(panelStatus);
            Controls.Add(panelTop);
            Font = new Font("Segoe UI", 9F);
            MinimumSize = new Size(1250, 720);
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Emlak Sistemi";
            WindowState = FormWindowState.Maximized;
            Load += MainForm_Load;

            panelTop.ResumeLayout(false);
            panelTop.PerformLayout();
            panelSol.ResumeLayout(false);
            panelSol.PerformLayout();
            panelContent.ResumeLayout(false);
            pageEvler.ResumeLayout(false);
            panelEvFiltr.ResumeLayout(false);
            panelEvFiltr.PerformLayout();
            panelEvAlt.ResumeLayout(false);
            panelEvForm.ResumeLayout(false);
            panelEvForm.PerformLayout();
            pageSaticilar.ResumeLayout(false);
            panelSaticiForm.ResumeLayout(false);
            panelSaticiForm.PerformLayout();
            pageAlicilar.ResumeLayout(false);
            panelAliciForm.ResumeLayout(false);
            panelAliciForm.PerformLayout();
            pageSatilanlar.ResumeLayout(false);
            panelSatisUst.ResumeLayout(false);
            panelSatisUst.PerformLayout();
            panelStatus.ResumeLayout(false);
            panelStatus.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureEv).EndInit();
            ((System.ComponentModel.ISupportInitialize)numOtaq).EndInit();
            ResumeLayout(false);
        }

        // Düymələrin ortaq görünüşü (rəngli düzbucaqlı düymə)
        private void ConfigButton(Button b, string text, Color color, Point loc, Size size)
        {
            b.BackColor = color;
            b.Cursor = Cursors.Hand;
            b.FlatAppearance.BorderSize = 0;
            b.FlatStyle = FlatStyle.Flat;
            b.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            b.ForeColor = Color.White;
            b.Location = loc;
            b.Size = size;
            b.Text = text;
            b.UseVisualStyleBackColor = false;
        }

        // Sol paneldəki menyu düyməsi
        private void NavButton(Button b, string text, int y)
        {
            b.BackColor = Color.White;
            b.Cursor = Cursors.Hand;
            b.FlatAppearance.BorderSize = 0;
            b.FlatStyle = FlatStyle.Flat;
            b.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            b.ForeColor = Color.FromArgb(27, 38, 59);
            b.Location = new Point(12, y);
            b.Size = new Size(212, 40);
            b.Text = text;
            b.TextAlign = ContentAlignment.MiddleLeft;
            b.Padding = new Padding(12, 0, 0, 0);
            b.UseVisualStyleBackColor = false;
            panelSol.Controls.Add(b);
        }

        // Sol paneldəki kiçik göstərici kartını yaradır, dəyər yazılacaq Label-i qaytarır
        private Label StatKart(string basliq, Color reng, int y, bool boyuk)
        {
            Panel kart = new Panel();
            kart.BackColor = boyuk ? Color.FromArgb(230, 247, 243) : Color.FromArgb(245, 247, 250);
            kart.Location = new Point(12, y);
            kart.Size = new Size(212, boyuk ? 66 : 54);

            Panel zolaq = new Panel();
            zolaq.BackColor = reng;
            zolaq.Location = new Point(0, 0);
            zolaq.Size = new Size(5, kart.Height);
            kart.Controls.Add(zolaq);

            Label cap = new Label();
            cap.Text = basliq;
            cap.Font = new Font("Segoe UI", 8F);
            cap.ForeColor = Color.FromArgb(110, 120, 135);
            cap.AutoSize = true;
            cap.Location = new Point(14, boyuk ? 6 : 5);
            kart.Controls.Add(cap);

            Label deyer = new Label();
            deyer.Text = "0";
            deyer.Font = new Font("Segoe UI", boyuk ? 17F : 13F, FontStyle.Bold);
            deyer.ForeColor = reng;
            deyer.AutoSize = true;
            deyer.Location = new Point(14, boyuk ? 26 : 23);
            kart.Controls.Add(deyer);

            panelSol.Controls.Add(kart);
            return deyer;
        }

        // Satılanlar səhifəsinin yuxarısındakı böyük hesabat kartı
        private Label YekunKart(Panel ana, string basliq, Color reng, int x, int en)
        {
            Panel kart = new Panel();
            kart.BackColor = Color.FromArgb(245, 247, 250);
            kart.Location = new Point(x, 38);
            kart.Size = new Size(en, 72);

            Panel zolaq = new Panel();
            zolaq.BackColor = reng;
            zolaq.Location = new Point(0, 0);
            zolaq.Size = new Size(5, kart.Height);
            kart.Controls.Add(zolaq);

            Label cap = new Label();
            cap.Text = basliq;
            cap.Font = new Font("Segoe UI", 8.5F);
            cap.ForeColor = Color.FromArgb(110, 120, 135);
            cap.AutoSize = true;
            cap.Location = new Point(16, 10);
            kart.Controls.Add(cap);

            Label deyer = new Label();
            deyer.Text = "0";
            deyer.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            deyer.ForeColor = reng;
            deyer.AutoSize = true;
            deyer.Location = new Point(16, 32);
            kart.Controls.Add(deyer);

            ana.Controls.Add(kart);
            return deyer;
        }

        private Panel panelTop;
        private Label lblLogo, lblSlogan, lblIstifadeci;
        private Button btnCixis;
        private Panel panelSol;
        private Label lblMenu, lblSolBasliq, lblCem, lblSatilir, lblSatilib, lblDeyer, lblOrta, lblGelir, lblSatisFaiz, lblSaylar;
        private Button btnNavEvler, btnNavSaticilar, btnNavAlicilar, btnNavSatilanlar;
        private Panel sepSol;
        private ProgressBar pbSatis;
        private Panel panelContent;
        private Panel pageEvler, pageSaticilar, pageAlicilar, pageSatilanlar;
        private Panel panelEvFiltr, panelEvAlt;
        private Label lblAxtar, lblFiltrNovu, lblFiltrStatus, lblSirala;
        private TextBox txtAxtar;
        private ComboBox cmbFiltrNovu, cmbFiltrStatus, cmbSirala;
        private Button btnFiltrTemiz;
        private FlowLayoutPanel flowEvler;
        private Panel panelEvForm;
        private Label lblFormBasliq, lblSekilYox;
        private PictureBox pictureEv;
        private Button btnSekil;
        private Label lblB, lblN, lblS, lblU, lblO, lblSa, lblQ, lblT, lblSatici, lblSt, lblAlici, lblTe;
        private TextBox txtBasliq, txtSeher, txtUnvan, txtSahe, txtQiymet, txtTelefon, txtTesvir;
        private ComboBox cmbNovu, cmbStatus, cmbSatici, cmbAlici;
        private NumericUpDown numOtaq;
        private Button btnElave, btnYenile, btnSil, btnSatildi, btnFormTemiz;
        private FlowLayoutPanel flowSaticilar;
        private Panel panelSaticiForm;
        private Label lblSaticiBasliq, lblSAd, lblSSoyad, lblSTel, lblSSeher, lblSQeyd, lblSaticiInfo;
        private TextBox txtSAd, txtSSoyad, txtSTel, txtSSeher, txtSQeyd;
        private Button btnSaticiElave, btnSaticiYenile, btnSaticiSil, btnSaticiTemiz;
        private FlowLayoutPanel flowAlicilar;
        private Panel panelAliciForm;
        private Label lblAliciBasliq, lblAAd, lblASoyad, lblATel, lblASeher, lblAButce, lblAAxtarish, lblAQeyd, lblAliciInfo;
        private TextBox txtAAd, txtASoyad, txtATel, txtASeher, txtAButce, txtAQeyd;
        private ComboBox cmbAAxtarish;
        private Button btnAliciElave, btnAliciYenile, btnAliciSil, btnAliciTemiz;
        private Panel panelSatisUst;
        private Label lblSatisBasliq, lblYekunSay, lblYekunDeyer, lblYekunGelir, lblYekunMaks;
        private FlowLayoutPanel flowSatilan;
        private Panel panelStatus;
        private Label lblStatistika;
    }
}
