using System.Text;

namespace EmlakSistemi
{
    public partial class MainForm : Form
    {
        // ---------- Məlumat siyahıları ----------
        List<Ev> evler = new List<Ev>();             // bütün evlər
        List<Satici> saticilar = new List<Satici>(); // satıcılar
        List<Alici> alicilar = new List<Alici>();    // alıcılar (müştərilər)

        // ---------- Fayl adları ----------
        string evFayl = "evler.txt";
        string saticiFayl = "saticilar.txt";
        string aliciFayl = "alicilar.txt";
        string sekilQovluq = "Sekiller";

        // ---------- Seçilmişlər ----------
        string secilenSekil = "";
        Ev secilenEv = null;
        Satici secilenSatici = null;
        Alici secilenAlici = null;
        bool yuklenir = true;        // form açılarkən hadisələri dayandırır
        int komissiyaFaiz = 3;       // agentliyin gəliri: satılan evin 3%-i
        ErrorProvider xeta = new ErrorProvider();   // xanaların yanında qırmızı xəta işarəsi göstərir

        public MainForm(string istifadeci)
        {
            InitializeComponent();
            lblIstifadeci.Text = "İstifadəçi: " + istifadeci;
            xeta.ContainerControl = this;
            xeta.BlinkStyle = ErrorBlinkStyle.NeverBlink;
        }

        // ============================================================
        //  FORM AÇILANDA
        // ============================================================
        private void MainForm_Load(object sender, EventArgs e)
        {
            Directory.CreateDirectory(sekilQovluq);

            // Əvvəl satıcı və alıcılar, sonra evlər yüklənir
            // (evlər onların Id-lərinə istinad edir)
            YukleSaticilar();
            YukleAlicilar();
            YukleEvler();

            cmbFiltrNovu.SelectedIndex = 0;
            cmbFiltrStatus.SelectedIndex = 0;
            cmbSirala.SelectedIndex = 0;
            cmbNovu.SelectedIndex = 0;
            cmbStatus.SelectedIndex = 0;
            cmbAAxtarish.SelectedIndex = 0;
            yuklenir = false;

            ComboDoldur();
            SehifeGoster(0);
        }

        // ============================================================
        //  SƏHİFƏLƏR ARASINDA KEÇİD (sayt tabları kimi)
        //  0 = Evlər, 1 = Satıcılar, 2 = Alıcılar, 3 = Satılanlar
        // ============================================================
        void SehifeGoster(int nomre)
        {
            Panel[] sehifeler = { pageEvler, pageSaticilar, pageAlicilar, pageSatilanlar };
            Button[] duymeler = { btnNavEvler, btnNavSaticilar, btnNavAlicilar, btnNavSatilanlar };

            for (int i = 0; i < sehifeler.Length; i++)
            {
                sehifeler[i].Visible = (i == nomre);
                // Seçilmiş tab yaşıl, digərləri ağ görünür
                duymeler[i].BackColor = (i == nomre) ? Color.FromArgb(0, 150, 136) : Color.White;
                duymeler[i].ForeColor = (i == nomre) ? Color.White : Color.FromArgb(27, 38, 59);
            }
            sehifeler[nomre].BringToFront();

            // Açılan səhifənin məlumatlarını yeniləyirik
            if (nomre == 0) SiyahiniGoster();
            else if (nomre == 1) SaticilariGoster();
            else if (nomre == 2) AlicilariGoster();
            else SatilanlariGoster();
        }

        private void btnNavEvler_Click(object sender, EventArgs e)
        {
            SehifeGoster(0);
        }

        private void btnNavSaticilar_Click(object sender, EventArgs e)
        {
            SehifeGoster(1);
        }

        private void btnNavAlicilar_Click(object sender, EventArgs e)
        {
            SehifeGoster(2);
        }

        private void btnNavSatilanlar_Click(object sender, EventArgs e)
        {
            SehifeGoster(3);
        }

        // Bütün siyahıları və kartları yenidən qurur (hər hansı dəyişiklikdən sonra)
        void MelumatlariYenile()
        {
            ComboDoldur();
            SiyahiniGoster();
            SaticilariGoster();
            AlicilariGoster();
            SatilanlariGoster();
            if (secilenEv != null) FormuDoldur(secilenEv);
        }

        // ============================================================
        //  SATICILAR — FAYLDAN OXU / FAYLA YAZ
        // ============================================================
        void YukleSaticilar()
        {
            if (!File.Exists(saticiFayl))
            {
                NumuneSaticilerEle();
                SaxlaSaticilar();
                return;
            }

            string[] setirler = File.ReadAllLines(saticiFayl, Encoding.UTF8);
            foreach (string setir in setirler)
            {
                string[] h = setir.Split('|');
                if (h.Length < 6) continue;

                Satici s = new Satici();
                s.Id = int.Parse(h[0]);
                s.Ad = h[1];
                s.Soyad = h[2];
                s.Telefon = h[3];
                s.Seher = h[4];
                s.Qeyd = h[5].Replace("~", "\r\n");
                saticilar.Add(s);
            }
        }

        void SaxlaSaticilar()
        {
            List<string> setirler = new List<string>();
            foreach (Satici s in saticilar)
            {
                string qeyd = s.Qeyd.Replace("\r\n", "~").Replace("|", "/");
                setirler.Add(s.Id + "|" + s.Ad.Replace("|", "/") + "|" + s.Soyad.Replace("|", "/") + "|" +
                    s.Telefon.Replace("|", "/") + "|" + s.Seher.Replace("|", "/") + "|" + qeyd);
            }
            File.WriteAllLines(saticiFayl, setirler, Encoding.UTF8);
        }

        void NumuneSaticilerEle()
        {
            NumuneSatici(1, "Əli", "Məmmədov", "050 111 22 33", "Bakı", "Mənzil sahibi");
            NumuneSatici(2, "Rəşad", "Əliyev", "055 222 33 44", "Bakı", "Villa sahibi");
            NumuneSatici(3, "Nigar", "Hüseynova", "070 333 44 55", "Quba", "Bağ evi sahibi");
            NumuneSatici(4, "Elvin", "Quliyev", "051 444 55 66", "Sumqayıt", "Yeni tikili");
            NumuneSatici(5, "Sevinc", "Kərimova", "050 555 66 77", "Gəncə", "");
            NumuneSatici(6, "Orxan", "İsmayılov", "055 666 77 88", "Bakı", "Penthaus sahibi");
        }

        void NumuneSatici(int id, string ad, string soyad, string tel, string seher, string qeyd)
        {
            Satici s = new Satici();
            s.Id = id; s.Ad = ad; s.Soyad = soyad; s.Telefon = tel; s.Seher = seher; s.Qeyd = qeyd;
            saticilar.Add(s);
        }

        // ============================================================
        //  ALICILAR — FAYLDAN OXU / FAYLA YAZ
        // ============================================================
        void YukleAlicilar()
        {
            if (!File.Exists(aliciFayl))
            {
                NumuneAlicilarEle();
                SaxlaAlicilar();
                return;
            }

            string[] setirler = File.ReadAllLines(aliciFayl, Encoding.UTF8);
            foreach (string setir in setirler)
            {
                string[] h = setir.Split('|');
                if (h.Length < 8) continue;

                Alici a = new Alici();
                a.Id = int.Parse(h[0]);
                a.Ad = h[1];
                a.Soyad = h[2];
                a.Telefon = h[3];
                a.Seher = h[4];
                a.Butce = int.Parse(h[5]);
                a.Axtarish = h[6];
                a.Qeyd = h[7].Replace("~", "\r\n");
                alicilar.Add(a);
            }
        }

        void SaxlaAlicilar()
        {
            List<string> setirler = new List<string>();
            foreach (Alici a in alicilar)
            {
                string qeyd = a.Qeyd.Replace("\r\n", "~").Replace("|", "/");
                setirler.Add(a.Id + "|" + a.Ad.Replace("|", "/") + "|" + a.Soyad.Replace("|", "/") + "|" +
                    a.Telefon.Replace("|", "/") + "|" + a.Seher.Replace("|", "/") + "|" + a.Butce + "|" +
                    a.Axtarish + "|" + qeyd);
            }
            File.WriteAllLines(aliciFayl, setirler, Encoding.UTF8);
        }

        void NumuneAlicilarEle()
        {
            NumuneAlici(1, "Kamran", "Nəsirov", "055 900 11 22", "Bakı", 200000, "Mənzil", "3 otaqlı, mərkəzdə");
            NumuneAlici(2, "Leyla", "Əhmədova", "050 900 22 33", "Bakı", 700000, "Villa", "Dənizə yaxın");
            NumuneAlici(3, "Tural", "Həsənli", "051 900 33 44", "Sumqayıt", 90000, "Mənzil", "Yeni tikili");
            NumuneAlici(4, "Aysel", "Rzayeva", "070 900 44 55", "Quba", 140000, "Həyət evi", "Bağlı ev");
            NumuneAlici(5, "Murad", "Süleymanov", "055 900 55 66", "Bakı", 500000, "Fərqi yoxdur", "");
        }

        void NumuneAlici(int id, string ad, string soyad, string tel, string seher, int butce, string axtarish, string qeyd)
        {
            Alici a = new Alici();
            a.Id = id; a.Ad = ad; a.Soyad = soyad; a.Telefon = tel; a.Seher = seher;
            a.Butce = butce; a.Axtarish = axtarish; a.Qeyd = qeyd;
            alicilar.Add(a);
        }

        // ============================================================
        //  EVLƏR — FAYLDAN OXU / FAYLA YAZ
        //  Format: Id|Başlıq|Növü|Şəhər|Ünvan|Otaq|Sahə|Qiymət|Telefon|
        //          Status|Şəkil|Təsvir|SatıcıId|AlıcıId|SatışTarixi
        // ============================================================
        void YukleEvler()
        {
            if (!File.Exists(evFayl))
            {
                NumuneEvlerEle();
                SaxlaEvler();
                return;
            }

            string[] setirler = File.ReadAllLines(evFayl, Encoding.UTF8);
            foreach (string setir in setirler)
            {
                string[] h = setir.Split('|');
                if (h.Length < 12) continue;

                Ev ev = new Ev();
                ev.Id = int.Parse(h[0]);
                ev.Basliq = h[1];
                ev.Novu = h[2];
                ev.Seher = h[3];
                ev.Unvan = h[4];
                ev.Otaq = int.Parse(h[5]);
                ev.Sahe = int.Parse(h[6]);
                ev.Qiymet = int.Parse(h[7]);
                ev.Telefon = h[8];
                ev.Status = h[9];
                ev.Sekil = h[10];
                ev.Tesvir = h[11].Replace("~", "\r\n");

                if (h.Length >= 15)
                {
                    // Yeni format: satıcı, alıcı və satış tarixi də var
                    ev.SaticiId = int.Parse(h[12]);
                    ev.AliciId = int.Parse(h[13]);
                    ev.SatisTarixi = h[14];
                }
                else
                {
                    // Köhnə format (satıcı yoxdur): satıcını növbə ilə təyin edirik
                    ev.SaticiId = saticilar.Count == 0 ? 0 : saticilar[(ev.Id - 1) % saticilar.Count].Id;
                    ev.AliciId = 0;
                    ev.SatisTarixi = "";
                }
                evler.Add(ev);
            }
        }

        void SaxlaEvler()
        {
            List<string> setirler = new List<string>();
            foreach (Ev ev in evler)
            {
                string tesvir = ev.Tesvir.Replace("\r\n", "~").Replace("|", "/");
                setirler.Add(ev.Id + "|" + ev.Basliq.Replace("|", "/") + "|" + ev.Novu + "|" +
                    ev.Seher.Replace("|", "/") + "|" + ev.Unvan.Replace("|", "/") + "|" + ev.Otaq + "|" + ev.Sahe + "|" +
                    ev.Qiymet + "|" + ev.Telefon + "|" + ev.Status + "|" + ev.Sekil + "|" + tesvir + "|" +
                    ev.SaticiId + "|" + ev.AliciId + "|" + ev.SatisTarixi);
            }
            File.WriteAllLines(evFayl, setirler, Encoding.UTF8);
        }

        // İlk dəfə açılanda nümunə evlər (2-si satılmış kimi göstərilir)
        void NumuneEvlerEle()
        {
            NumuneEv(1, "Müasir 3 otaqlı mənzil", "Mənzil", "Bakı", "Nəsimi r., 28 May küç.", 3, 95, 185000, "050 111 22 33", "ev1.jpg", "Təmirli, mərkəzdə, metroya yaxın.", 1);
            NumuneEv(2, "Dənizkənarı villa", "Villa", "Bakı", "Mərdəkan qəs.", 6, 320, 650000, "055 222 33 44", "ev2.jpg", "Hovuzlu, geniş həyət, dəniz mənzərəsi.", 2);
            NumuneEv(3, "Bağ evi", "Həyət evi", "Quba", "Quba şəhəri", 4, 150, 120000, "070 333 44 55", "ev3.jpg", "Meyvə bağı, təmiz hava, sənədləri hazırdır.", 3);
            NumuneEv(4, "2 otaqlı yeni tikili", "Mənzil", "Sumqayıt", "9-cu mikrorayon", 2, 62, 78000, "051 444 55 66", "ev4.jpg", "Kupça var, ipoteka mümkündür.", 4);
            NumuneEv(5, "İkimərtəbəli həyət evi", "Həyət evi", "Gəncə", "Kapaz r.", 5, 210, 230000, "050 555 66 77", "ev5.jpg", "Qaraj, qazlaşdırılıb, təmirlidir.", 5);
            NumuneEv(6, "Lüks penthaus", "Mənzil", "Bakı", "Yasamal r.", 4, 180, 420000, "055 666 77 88", "ev6.jpg", "Panorama mənzərə, 2 qaraj yeri.", 6);

            // Nümunə olsun deyə 2 ev satılmış kimi qeyd olunur
            evler[2].Status = "Satılıb";  evler[2].AliciId = 4;  evler[2].SatisTarixi = "05.12.2026";  // Aysel Rzayeva
            evler[3].Status = "Satılıb";  evler[3].AliciId = 3;  evler[3].SatisTarixi = "10.12.2026";  // Tural Həsənli
        }

        void NumuneEv(int id, string basliq, string novu, string seher, string unvan, int otaq, int sahe, int qiymet, string tel, string sekil, string tesvir, int saticiId)
        {
            Ev ev = new Ev();
            ev.Id = id; ev.Basliq = basliq; ev.Novu = novu; ev.Seher = seher; ev.Unvan = unvan;
            ev.Otaq = otaq; ev.Sahe = sahe; ev.Qiymet = qiymet; ev.Telefon = tel;
            ev.Status = "Satılır"; ev.Sekil = sekil; ev.Tesvir = tesvir;
            ev.SaticiId = saticiId; ev.AliciId = 0; ev.SatisTarixi = "";
            evler.Add(ev);
        }

        // ============================================================
        //  KÖMƏKÇİ METODLAR (Id ilə axtarış, komissiya, combo doldurma)
        // ============================================================
        Satici SaticiTap(int id)
        {
            foreach (Satici s in saticilar)
                if (s.Id == id) return s;
            return null;
        }

        Alici AliciTap(int id)
        {
            foreach (Alici a in alicilar)
                if (a.Id == id) return a;
            return null;
        }

        string SaticiAdi(int id)
        {
            Satici s = SaticiTap(id);
            return (s == null) ? "—" : s.TamAd;
        }

        string AliciAdi(int id)
        {
            Alici a = AliciTap(id);
            return (a == null) ? "—" : a.TamAd;
        }

        // Satışdan agentliyin gəliri (3% komissiya)
        int komissiyaHesabla(int qiymet)
        {
            return qiymet * komissiyaFaiz / 100;
        }

        // Satıcı və alıcı combo-larını siyahılardan yenidən doldurur
        void ComboDoldur()
        {
            cmbSatici.Items.Clear();
            foreach (Satici s in saticilar)
                cmbSatici.Items.Add(s.TamAd);
            cmbSatici.SelectedIndex = -1;

            cmbAlici.Items.Clear();
            foreach (Alici a in alicilar)
                cmbAlici.Items.Add(a.TamAd);
            cmbAlici.SelectedIndex = -1;
        }

        // ============================================================
        //  EVLƏR SƏHİFƏSİ — KARTLAR
        // ============================================================
        void SiyahiniGoster()
        {
            flowEvler.Controls.Clear();
            string axtar = txtAxtar.Text.Trim().ToLower();

            // 1) Filtrlərə uyğun evləri ayrıca siyahıya yığırıq
            List<Ev> goster = new List<Ev>();
            foreach (Ev ev in evler)
            {
                if (cmbFiltrNovu.Text != "Hamısı" && ev.Novu != cmbFiltrNovu.Text) continue;
                if (cmbFiltrStatus.Text != "Hamısı" && ev.Status != cmbFiltrStatus.Text) continue;
                if (axtar != "")
                {
                    string metn = (ev.Basliq + " " + ev.Seher + " " + ev.Unvan).ToLower();
                    if (!metn.Contains(axtar)) continue;
                }
                goster.Add(ev);
            }

            // 2) Sıralama
            if (cmbSirala.Text == "Qiymət: artan")
                goster.Sort((a, b) => a.Qiymet.CompareTo(b.Qiymet));
            else if (cmbSirala.Text == "Qiymət: azalan")
                goster.Sort((a, b) => b.Qiymet.CompareTo(a.Qiymet));
            else if (cmbSirala.Text == "Sahə: böyük əvvəl")
                goster.Sort((a, b) => b.Sahe.CompareTo(a.Sahe));

            // 3) Hər ev üçün bir kart yaradıb panelə əlavə edirik
            foreach (Ev ev in goster)
                flowEvler.Controls.Add(KartYarat(ev));

            if (goster.Count == 0)
            {
                Label bos = new Label();
                bos.Text = "Uyğun ev tapılmadı.";
                bos.Font = new Font("Segoe UI", 10F);
                bos.ForeColor = Color.Gray;
                bos.AutoSize = true;
                bos.Margin = new Padding(10, 10, 0, 0);
                flowEvler.Controls.Add(bos);

                secilenEv = null;
                FormuTemizle();
            }
            else if (secilenEv != null)
            {
                Vurgula(flowEvler, secilenEv);   // seçilmiş kart yenidən işıqlansın
            }

            StatistikaGoster();
        }

        // ---------- BİR EV ÜÇÜN KART (blok) YARADIR ----------
        Panel KartYarat(Ev ev)
        {
            Panel kart = new Panel();
            kart.Size = new Size(270, 376);
            kart.BackColor = Color.White;
            kart.Margin = new Padding(0, 0, 16, 16);
            kart.Tag = ev;

            // --- şəkil ---
            PictureBox sekil = new PictureBox();
            sekil.Location = new Point(10, 10);
            sekil.Size = new Size(250, 140);
            sekil.SizeMode = PictureBoxSizeMode.Zoom;
            sekil.BackColor = Color.FromArgb(233, 238, 243);
            SekilQoy(sekil, ev.Sekil);
            kart.Controls.Add(sekil);

            // --- başlıq ---
            Label basliq = new Label();
            basliq.Text = ev.Basliq;
            basliq.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            basliq.ForeColor = Color.FromArgb(27, 38, 59);
            basliq.Location = new Point(12, 158);
            basliq.Size = new Size(246, 24);
            basliq.AutoEllipsis = true;
            kart.Controls.Add(basliq);

            // --- şəhər və ünvan ---
            Label yer = new Label();
            yer.Text = ev.Seher + " • " + ev.Unvan;
            yer.Font = new Font("Segoe UI", 8.5F);
            yer.ForeColor = Color.Gray;
            yer.Location = new Point(12, 182);
            yer.Size = new Size(246, 18);
            yer.AutoEllipsis = true;
            kart.Controls.Add(yer);

            // --- kiçik xüsusiyyətlər: otaq, sahə, növ ---
            int x = 12;
            x = Rozet(kart, ev.Otaq + " otaq", x, 206);
            x = Rozet(kart, ev.Sahe + " m²", x, 206);
            Rozet(kart, ev.Novu, x, 206);

            // --- ayırıcı xətt ---
            Panel xett = new Panel();
            xett.BackColor = Color.FromArgb(232, 236, 241);
            xett.Location = new Point(12, 238);
            xett.Size = new Size(246, 1);
            kart.Controls.Add(xett);

            // --- qiymət ---
            Label qiymet = new Label();
            qiymet.Text = ev.Qiymet.ToString("N0") + " ₼";
            qiymet.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            qiymet.ForeColor = Color.FromArgb(0, 150, 136);
            qiymet.Location = new Point(12, 246);
            qiymet.AutoSize = true;
            kart.Controls.Add(qiymet);

            // --- status nişanı ---
            Label status = new Label();
            status.Text = ev.Status;
            status.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            status.ForeColor = Color.White;
            status.BackColor = ev.Status == "Satılır" ? Color.FromArgb(39, 174, 96) : Color.FromArgb(127, 140, 153);
            status.TextAlign = ContentAlignment.MiddleCenter;
            status.Location = new Point(192, 248);
            status.Size = new Size(66, 24);
            kart.Controls.Add(status);

            // --- telefon ---
            Label tel = new Label();
            tel.Text = "☎  " + ev.Telefon;
            tel.Font = new Font("Segoe UI", 8.5F);
            tel.ForeColor = Color.FromArgb(110, 120, 135);
            tel.Location = new Point(12, 276);
            tel.AutoSize = true;
            kart.Controls.Add(tel);

            // --- satıcı (kim satır) ---
            Label satici = new Label();
            satici.Text = "Satıcı: " + SaticiAdi(ev.SaticiId);
            satici.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            satici.ForeColor = Color.FromArgb(52, 73, 94);
            satici.Location = new Point(12, 294);
            satici.Size = new Size(246, 18);
            satici.AutoEllipsis = true;
            kart.Controls.Add(satici);

            // --- alıcı (kim alıb) ---
            Label alici = new Label();
            alici.Text = "Alıcı: " + (ev.Status == "Satılıb" ? AliciAdi(ev.AliciId) : "—");
            alici.Font = new Font("Segoe UI", 9F, ev.Status == "Satılıb" ? FontStyle.Bold : FontStyle.Regular);
            alici.ForeColor = ev.Status == "Satılıb" ? Color.FromArgb(39, 150, 90) : Color.Gray;
            alici.Location = new Point(12, 312);
            alici.Size = new Size(246, 18);
            alici.AutoEllipsis = true;
            kart.Controls.Add(alici);

            // --- "Seç" düyməsi ---
            Button sec = new Button();
            sec.Text = "Seç / redaktə et";
            sec.Location = new Point(12, 336);
            sec.Size = new Size(246, 30);
            sec.FlatStyle = FlatStyle.Flat;
            sec.FlatAppearance.BorderSize = 0;
            sec.BackColor = Color.FromArgb(238, 243, 247);
            sec.ForeColor = Color.FromArgb(27, 38, 59);
            sec.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            sec.Cursor = Cursors.Hand;
            kart.Controls.Add(sec);

            // Kartın (və içindəki bütün elementlərin) üzərinə klikləyəndə seçilsin
            TiklanabilirEt(kart, ev, Kart_Click);
            return kart;
        }

        // Kiçik "rozet" (otaq / sahə / növ) yaradır, növbəti rozetin X yerini qaytarır
        int Rozet(Panel kart, string text, int x, int y)
        {
            Label l = new Label();
            l.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            l.BackColor = Color.FromArgb(238, 243, 247);
            l.ForeColor = Color.FromArgb(70, 80, 95);
            l.Padding = new Padding(7, 4, 7, 4);
            l.AutoSize = true;
            l.Text = text;
            l.Location = new Point(x, y);
            kart.Controls.Add(l);
            return x + l.Width + 6;
        }

        // Şəkli PictureBox-a yerləşdirir; fayl yoxdursa "Şəkil yoxdur" yazır
        void SekilQoy(PictureBox pb, string ad)
        {
            pb.Image = null;
            string yol = Path.Combine(sekilQovluq, ad);
            if (ad != "" && File.Exists(yol))
            {
                // Faylı kilidləməmək üçün yaddaşdan oxuyuruq
                pb.Image = Image.FromStream(new MemoryStream(File.ReadAllBytes(yol)));
                return;
            }

            Label yoxdur = new Label();
            yoxdur.Text = "Şəkil yoxdur";
            yoxdur.Dock = DockStyle.Fill;
            yoxdur.TextAlign = ContentAlignment.MiddleCenter;
            yoxdur.ForeColor = Color.Gray;
            pb.Controls.Add(yoxdur);
        }

        // Verilən kontrolun özünə və bütün alt elementlərinə eyni klik hadisəsini bağlayır
        void TiklanabilirEt(Control c, object etiket, EventHandler hadise)
        {
            c.Tag = etiket;
            c.Cursor = Cursors.Hand;
            c.Click += hadise;
            foreach (Control alt in c.Controls)
                TiklanabilirEt(alt, etiket, hadise);
        }

        // Seçilmiş kartı açıq yaşıl fonla işıqlandırır, digərlərini ağ edir
        void Vurgula(FlowLayoutPanel flow, object secilen)
        {
            foreach (Control c in flow.Controls)
            {
                if (c is Panel)
                    c.BackColor = (c.Tag == secilen) ? Color.FromArgb(226, 244, 240) : Color.White;
            }
        }

        // ---------- Ev kartına klikləyəndə ----------
        void Kart_Click(object sender, EventArgs e)
        {
            Ev ev = ((Control)sender).Tag as Ev;
            if (ev == null) return;

            secilenEv = ev;
            Vurgula(flowEvler, ev);
            FormuDoldur(ev);
        }

        // ---------- Sol paneldəki göstəricilər ----------
        void StatistikaGoster()
        {
            int satilir = 0, satilib = 0, deyer = 0, satilanDeyer = 0, cemQiymet = 0;

            foreach (Ev ev in evler)
            {
                cemQiymet += ev.Qiymet;
                if (ev.Status == "Satılır") { satilir++; deyer += ev.Qiymet; }
                else { satilib++; satilanDeyer += ev.Qiymet; }
            }

            int gelir = komissiyaHesabla(satilanDeyer);
            int orta = evler.Count == 0 ? 0 : cemQiymet / evler.Count;
            int faiz = evler.Count == 0 ? 0 : satilib * 100 / evler.Count;

            lblCem.Text = evler.Count.ToString();
            lblSatilir.Text = satilir.ToString();
            lblSatilib.Text = satilib.ToString();
            lblDeyer.Text = deyer.ToString("N0") + " ₼";
            lblOrta.Text = orta.ToString("N0") + " ₼";
            lblGelir.Text = gelir.ToString("N0") + " ₼";

            pbSatis.Value = faiz;
            lblSatisFaiz.Text = "Satış faizi: %" + faiz;
            lblSaylar.Text = "Satıcılar: " + saticilar.Count + "   |   Alıcılar: " + alicilar.Count;

            lblStatistika.Text = "Cəmi " + evler.Count + " ev   |   Satılır: " + satilir +
                "   |   Satılıb: " + satilib + "   |   Satıcı: " + saticilar.Count +
                "   |   Alıcı: " + alicilar.Count + "   |   Gəlirimiz: " + gelir.ToString("N0") + " ₼";
        }

        // ---------- Seçilmiş evin məlumatlarını formaya yaz ----------
        void FormuDoldur(Ev ev)
        {
            ButunXetalariSil();
            txtBasliq.Text = ev.Basliq;
            cmbNovu.Text = ev.Novu;
            txtSeher.Text = ev.Seher;
            txtUnvan.Text = ev.Unvan;
            numOtaq.Value = ev.Otaq;
            txtSahe.Text = ev.Sahe.ToString();
            txtQiymet.Text = ev.Qiymet.ToString();
            txtTelefon.Text = ev.Telefon;
            cmbStatus.Text = ev.Status;
            txtTesvir.Text = ev.Tesvir;

            // Satıcı combo-sunda uyğun şəxsi seçirik
            cmbSatici.SelectedIndex = -1;
            for (int i = 0; i < saticilar.Count; i++)
                if (saticilar[i].Id == ev.SaticiId) cmbSatici.SelectedIndex = i;

            // Alıcı combo-sunda uyğun şəxsi seçirik (yoxdursa seçilmir)
            cmbAlici.SelectedIndex = -1;
            for (int i = 0; i < alicilar.Count; i++)
                if (alicilar[i].Id == ev.AliciId) cmbAlici.SelectedIndex = i;

            secilenSekil = ev.Sekil;
            SekilGoster(secilenSekil);
        }

        // ---------- Şəkli sağ formadakı kiçik önizləmədə göstər ----------
        void SekilGoster(string ad)
        {
            pictureEv.Image = null;
            lblSekilYox.Visible = true;
            if (ad == "") return;

            string yol = Path.Combine(sekilQovluq, ad);
            if (!File.Exists(yol)) return;

            byte[] baytlar = File.ReadAllBytes(yol);
            pictureEv.Image = Image.FromStream(new MemoryStream(baytlar));
            lblSekilYox.Visible = false;
        }

        // ---------- Şəkil seç ----------
        private void btnSekil_Click(object sender, EventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Filter = "Şəkillər|*.jpg;*.jpeg;*.png;*.bmp";

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                string ad = Path.GetFileName(dialog.FileName);
                string hedef = Path.Combine(sekilQovluq, ad);
                // Şəkli proqramın "Sekiller" qovluğuna kopyalayırıq
                if (Path.GetFullPath(dialog.FileName) != Path.GetFullPath(hedef))
                    File.Copy(dialog.FileName, hedef, true);

                secilenSekil = ad;
                SekilGoster(ad);
            }
        }

        // ---------- Ev formasındakı məlumatları yoxla və Ev obyektinə yaz ----------
        bool YoxlaVeOxu(Ev ev)
        {
            ButunXetalariSil();
            bool duzgundur = true;

            if (txtBasliq.Text.Trim() == "")
            {
                xeta.SetError(txtBasliq, "Başlıq boş ola bilməz.");
                duzgundur = false;
            }
            int sahe = 0, qiymet = 0;
            if (!int.TryParse(txtSahe.Text.Trim(), out sahe) || sahe <= 0)
            {
                xeta.SetError(txtSahe, "Sahə müsbət rəqəm olmalıdır.");
                duzgundur = false;
            }
            if (!int.TryParse(txtQiymet.Text.Trim(), out qiymet) || qiymet <= 0)
            {
                xeta.SetError(txtQiymet, "Qiymət müsbət rəqəm olmalıdır.");
                duzgundur = false;
            }
            if (!TelefonDuzgundur(txtTelefon.Text))
            {
                xeta.SetError(txtTelefon, "Telefon düzgün deyil: ən azı 7 rəqəm, yalnız rəqəm və + - ( ) işarələri.");
                duzgundur = false;
            }
            if (cmbSatici.SelectedIndex < 0)
            {
                xeta.SetError(cmbSatici, "Satıcı seçilməlidir. Yoxdursa «Satıcılar» bölməsində əlavə edin.");
                duzgundur = false;
            }
            if (cmbStatus.Text == "Satılıb" && cmbAlici.SelectedIndex < 0)
            {
                xeta.SetError(cmbAlici, "«Satılıb» statusu üçün alıcı seçilməlidir. Yoxdursa «Alıcılar» bölməsində əlavə edin.");
                duzgundur = false;
            }
            if (!duzgundur)
            {
                MessageBox.Show("Zəhmət olmasa qırmızı işarəli xanaları düzəldin!");
                return false;
            }

            ev.Basliq = txtBasliq.Text.Trim();
            ev.Novu = cmbNovu.Text;
            ev.Seher = txtSeher.Text.Trim();
            ev.Unvan = txtUnvan.Text.Trim();
            ev.Otaq = (int)numOtaq.Value;
            ev.Sahe = sahe;
            ev.Qiymet = qiymet;
            ev.Telefon = txtTelefon.Text.Trim();
            ev.Status = cmbStatus.Text;
            ev.Sekil = secilenSekil;
            ev.Tesvir = txtTesvir.Text;
            ev.SaticiId = saticilar[cmbSatici.SelectedIndex].Id;

            // Statusa uyğun olaraq alıcı və satış tarixi
            if (ev.Status == "Satılıb")
            {
                ev.AliciId = alicilar[cmbAlici.SelectedIndex].Id;
                if (ev.SatisTarixi == null || ev.SatisTarixi == "")
                    ev.SatisTarixi = DateTime.Now.ToString("dd.MM.yyyy");
            }
            else
            {
                ev.AliciId = 0;
                ev.SatisTarixi = "";
            }
            return true;
        }

        // ---------- Yeni ev əlavə et ----------
        private void btnElave_Click(object sender, EventArgs e)
        {
            Ev yeni = new Ev();
            if (!YoxlaVeOxu(yeni)) return;

            int maxId = 0;
            foreach (Ev ev in evler)
                if (ev.Id > maxId) maxId = ev.Id;
            yeni.Id = maxId + 1;

            evler.Add(yeni);
            secilenEv = yeni;
            SaxlaEvler();
            MelumatlariYenile();
            MessageBox.Show("Ev əlavə olundu!");
        }

        // ---------- Seçilmiş evi yenilə ----------
        private void btnYenile_Click(object sender, EventArgs e)
        {
            if (secilenEv == null)
            {
                MessageBox.Show("Əvvəlcə kartdan ev seçin!");
                return;
            }
            if (!YoxlaVeOxu(secilenEv)) return;

            SaxlaEvler();
            MelumatlariYenile();
            MessageBox.Show("Məlumatlar yeniləndi!");
        }

        // ---------- Sil ----------
        private void btnSil_Click(object sender, EventArgs e)
        {
            if (secilenEv == null)
            {
                MessageBox.Show("Əvvəlcə kartdan ev seçin!");
                return;
            }

            DialogResult cavab = MessageBox.Show("Bu ev silinsin?", "Təsdiq", MessageBoxButtons.YesNo);
            if (cavab == DialogResult.Yes)
            {
                evler.Remove(secilenEv);
                secilenEv = null;
                SaxlaEvler();
                MelumatlariYenile();
                FormuTemizle();
            }
        }

        // ---------- EVİ SAT: alıcı seçilmişdirsə satış tamamlanır ----------
        private void btnSatildi_Click(object sender, EventArgs e)
        {
            if (secilenEv == null)
            {
                MessageBox.Show("Əvvəlcə kartdan ev seçin!");
                return;
            }
            if (secilenEv.Status == "Satılıb")
            {
                MessageBox.Show("Bu ev artıq satılıb.");
                return;
            }
            if (cmbAlici.SelectedIndex < 0)
            {
                MessageBox.Show("Satış üçün əvvəlcə «Alıcı» xanasından alıcını seçin.\nAlıcı yoxdursa «Alıcılar» bölməsində əlavə edin.");
                return;
            }

            Alici alici = alicilar[cmbAlici.SelectedIndex];
            secilenEv.Status = "Satılıb";
            secilenEv.AliciId = alici.Id;
            secilenEv.SatisTarixi = DateTime.Now.ToString("dd.MM.yyyy");
            cmbStatus.Text = "Satılıb";

            SaxlaEvler();
            MelumatlariYenile();
            MessageBox.Show("Ev satıldı!\nSatıcı: " + SaticiAdi(secilenEv.SaticiId) +
                "\nAlıcı: " + alici.TamAd +
                "\nGəlirimiz: " + komissiyaHesabla(secilenEv.Qiymet).ToString("N0") + " ₼");
        }

        // ---------- Ev formasını təmizlə ----------
        void FormuTemizle()
        {
            ButunXetalariSil();
            txtBasliq.Clear();
            txtSeher.Clear();
            txtUnvan.Clear();
            txtSahe.Clear();
            txtQiymet.Clear();
            txtTelefon.Clear();
            txtTesvir.Clear();
            numOtaq.Value = 1;
            cmbNovu.SelectedIndex = 0;
            cmbStatus.SelectedIndex = 0;
            cmbSatici.SelectedIndex = -1;
            cmbAlici.SelectedIndex = -1;
            secilenSekil = "";
            SekilGoster("");
            Vurgula(flowEvler, null);
        }

        private void btnFormTemiz_Click(object sender, EventArgs e)
        {
            secilenEv = null;
            FormuTemizle();
        }

        // ============================================================
        //  SATICILAR SƏHİFƏSİ
        // ============================================================
        void SaticilariGoster()
        {
            flowSaticilar.Controls.Clear();
            foreach (Satici s in saticilar)
                flowSaticilar.Controls.Add(SaticiKartYarat(s));

            if (secilenSatici != null)
                Vurgula(flowSaticilar, secilenSatici);
        }

        Panel SaticiKartYarat(Satici s)
        {
            // Satıcının evlərinin statistikası
            int evSayi = 0, satilanSayi = 0, umumiDeyer = 0;
            foreach (Ev ev in evler)
            {
                if (ev.SaticiId != s.Id) continue;
                evSayi++;
                umumiDeyer += ev.Qiymet;
                if (ev.Status == "Satılıb") satilanSayi++;
            }

            Panel kart = new Panel();
            kart.Size = new Size(280, 164);
            kart.BackColor = Color.White;
            kart.Margin = new Padding(0, 0, 16, 16);
            kart.Tag = s;

            // Adın baş hərflərindən "avatar"
            Label avatar = new Label();
            avatar.Text = BasHerf(s.Ad) + BasHerf(s.Soyad);
            avatar.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            avatar.ForeColor = Color.White;
            avatar.BackColor = AvatarRengi(s.Id);
            avatar.TextAlign = ContentAlignment.MiddleCenter;
            avatar.Location = new Point(14, 14);
            avatar.Size = new Size(46, 46);
            kart.Controls.Add(avatar);

            Label ad = new Label();
            ad.Text = s.TamAd;
            ad.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            ad.ForeColor = Color.FromArgb(27, 38, 59);
            ad.Location = new Point(70, 14);
            ad.Size = new Size(198, 22);
            ad.AutoEllipsis = true;
            kart.Controls.Add(ad);

            Label tel = new Label();
            tel.Text = "☎  " + s.Telefon;
            tel.Font = new Font("Segoe UI", 9F);
            tel.ForeColor = Color.Gray;
            tel.Location = new Point(70, 38);
            tel.Size = new Size(198, 18);
            tel.AutoEllipsis = true;
            kart.Controls.Add(tel);

            Label seher = new Label();
            seher.Text = "Şəhər: " + (s.Seher == "" ? "—" : s.Seher);
            seher.Font = new Font("Segoe UI", 9F);
            seher.ForeColor = Color.FromArgb(110, 120, 135);
            seher.Location = new Point(14, 68);
            seher.Size = new Size(252, 18);
            kart.Controls.Add(seher);

            Label stat = new Label();
            stat.Text = "Evləri: " + evSayi + "   •   Satılan: " + satilanSayi;
            stat.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            stat.ForeColor = Color.FromArgb(27, 38, 59);
            stat.Location = new Point(14, 90);
            stat.Size = new Size(252, 18);
            kart.Controls.Add(stat);

            Label deyer = new Label();
            deyer.Text = "Ümumi dəyər: " + umumiDeyer.ToString("N0") + " ₼";
            deyer.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            deyer.ForeColor = Color.FromArgb(0, 150, 136);
            deyer.Location = new Point(14, 110);
            deyer.Size = new Size(252, 18);
            kart.Controls.Add(deyer);

            Button sec = new Button();
            sec.Text = "Seç / redaktə et";
            sec.Location = new Point(14, 130);
            sec.Size = new Size(252, 26);
            sec.FlatStyle = FlatStyle.Flat;
            sec.FlatAppearance.BorderSize = 0;
            sec.BackColor = Color.FromArgb(238, 243, 247);
            sec.ForeColor = Color.FromArgb(27, 38, 59);
            sec.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            sec.Cursor = Cursors.Hand;
            kart.Controls.Add(sec);

            TiklanabilirEt(kart, s, SaticiKart_Click);
            return kart;
        }

        string BasHerf(string metn)
        {
            if (metn == null || metn.Trim() == "") return "?";
            return metn.Trim().Substring(0, 1).ToUpper();
        }

        Color AvatarRengi(int id)
        {
            Color[] rengler = {
                Color.FromArgb(0, 150, 136), Color.FromArgb(52, 101, 164),
                Color.FromArgb(230, 126, 34), Color.FromArgb(142, 68, 173),
                Color.FromArgb(39, 174, 96), Color.FromArgb(192, 57, 43)
            };
            return rengler[Math.Abs(id) % rengler.Length];
        }

        void SaticiKart_Click(object sender, EventArgs e)
        {
            Satici s = ((Control)sender).Tag as Satici;
            if (s == null) return;

            secilenSatici = s;
            Vurgula(flowSaticilar, s);
            SaticiFormuDoldur(s);
        }

        void SaticiFormuDoldur(Satici s)
        {
            ButunXetalariSil();
            txtSAd.Text = s.Ad;
            txtSSoyad.Text = s.Soyad;
            txtSTel.Text = s.Telefon;
            txtSSeher.Text = s.Seher;
            txtSQeyd.Text = s.Qeyd;
        }

        void SaticiFormuTemizle()
        {
            secilenSatici = null;
            ButunXetalariSil();
            txtSAd.Clear();
            txtSSoyad.Clear();
            txtSTel.Clear();
            txtSSeher.Clear();
            txtSQeyd.Clear();
            Vurgula(flowSaticilar, null);
        }

        bool YoxlaSatici(Satici s)
        {
            ButunXetalariSil();
            bool duzgundur = true;

            if (txtSAd.Text.Trim() == "")
            {
                xeta.SetError(txtSAd, "Ad boş ola bilməz.");
                duzgundur = false;
            }
            if (txtSSoyad.Text.Trim() == "")
            {
                xeta.SetError(txtSSoyad, "Soyad boş ola bilməz.");
                duzgundur = false;
            }
            if (!TelefonDuzgundur(txtSTel.Text))
            {
                xeta.SetError(txtSTel, "Telefon düzgün deyil: ən azı 7 rəqəm, yalnız rəqəm və + - ( ) işarələri.");
                duzgundur = false;
            }
            if (!duzgundur)
            {
                MessageBox.Show("Zəhmət olmasa qırmızı işarəli xanaları düzəldin!");
                return false;
            }

            s.Ad = txtSAd.Text.Trim();
            s.Soyad = txtSSoyad.Text.Trim();
            s.Telefon = txtSTel.Text.Trim();
            s.Seher = txtSSeher.Text.Trim();
            s.Qeyd = txtSQeyd.Text;
            return true;
        }

        private void btnSaticiElave_Click(object sender, EventArgs e)
        {
            Satici yeni = new Satici();
            if (!YoxlaSatici(yeni)) return;

            int maxId = 0;
            foreach (Satici s in saticilar)
                if (s.Id > maxId) maxId = s.Id;
            yeni.Id = maxId + 1;

            saticilar.Add(yeni);
            secilenSatici = yeni;
            SaxlaSaticilar();
            MelumatlariYenile();
            Vurgula(flowSaticilar, yeni);
            MessageBox.Show("Satıcı əlavə olundu!");
        }

        private void btnSaticiYenile_Click(object sender, EventArgs e)
        {
            if (secilenSatici == null)
            {
                MessageBox.Show("Əvvəlcə kartdan satıcı seçin!");
                return;
            }
            if (!YoxlaSatici(secilenSatici)) return;

            SaxlaSaticilar();
            MelumatlariYenile();
            Vurgula(flowSaticilar, secilenSatici);
            MessageBox.Show("Satıcı məlumatları yeniləndi!");
        }

        private void btnSaticiSil_Click(object sender, EventArgs e)
        {
            if (secilenSatici == null)
            {
                MessageBox.Show("Əvvəlcə kartdan satıcı seçin!");
                return;
            }

            // Satıcının evi varsa silmək olmaz
            int say = 0;
            foreach (Ev ev in evler)
                if (ev.SaticiId == secilenSatici.Id) say++;

            if (say > 0)
            {
                MessageBox.Show("Bu satıcının " + say + " evi var.\nƏvvəlcə həmin evləri silin və ya başqa satıcı seçin.");
                return;
            }

            DialogResult cavab = MessageBox.Show(secilenSatici.TamAd + " silinsin?", "Təsdiq", MessageBoxButtons.YesNo);
            if (cavab == DialogResult.Yes)
            {
                saticilar.Remove(secilenSatici);
                SaxlaSaticilar();
                SaticiFormuTemizle();
                MelumatlariYenile();
            }
        }

        private void btnSaticiTemiz_Click(object sender, EventArgs e)
        {
            SaticiFormuTemizle();
        }

        // ============================================================
        //  ALICILAR SƏHİFƏSİ
        // ============================================================
        void AlicilariGoster()
        {
            flowAlicilar.Controls.Clear();
            foreach (Alici a in alicilar)
                flowAlicilar.Controls.Add(AliciKartYarat(a));

            if (secilenAlici != null)
                Vurgula(flowAlicilar, secilenAlici);
        }

        Panel AliciKartYarat(Alici a)
        {
            // Alıcının aldığı evlər
            int aldigiSay = 0;
            string aldigiEv = "";
            foreach (Ev ev in evler)
            {
                if (ev.AliciId == a.Id && ev.Status == "Satılıb")
                {
                    aldigiSay++;
                    if (aldigiEv == "") aldigiEv = ev.Basliq;
                }
            }

            Panel kart = new Panel();
            kart.Size = new Size(280, 164);
            kart.BackColor = Color.White;
            kart.Margin = new Padding(0, 0, 16, 16);
            kart.Tag = a;

            Label avatar = new Label();
            avatar.Text = BasHerf(a.Ad) + BasHerf(a.Soyad);
            avatar.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            avatar.ForeColor = Color.White;
            avatar.BackColor = AvatarRengi(a.Id + 3);
            avatar.TextAlign = ContentAlignment.MiddleCenter;
            avatar.Location = new Point(14, 14);
            avatar.Size = new Size(46, 46);
            kart.Controls.Add(avatar);

            Label ad = new Label();
            ad.Text = a.TamAd;
            ad.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            ad.ForeColor = Color.FromArgb(27, 38, 59);
            ad.Location = new Point(70, 14);
            ad.Size = new Size(198, 22);
            ad.AutoEllipsis = true;
            kart.Controls.Add(ad);

            Label tel = new Label();
            tel.Text = "☎  " + a.Telefon;
            tel.Font = new Font("Segoe UI", 9F);
            tel.ForeColor = Color.Gray;
            tel.Location = new Point(70, 38);
            tel.Size = new Size(198, 18);
            tel.AutoEllipsis = true;
            kart.Controls.Add(tel);

            Label butce = new Label();
            butce.Text = "Büdcə: " + a.Butce.ToString("N0") + " ₼   •   " + a.Axtarish;
            butce.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            butce.ForeColor = Color.FromArgb(0, 150, 136);
            butce.Location = new Point(14, 68);
            butce.Size = new Size(252, 18);
            butce.AutoEllipsis = true;
            kart.Controls.Add(butce);

            Label seher = new Label();
            seher.Text = "Şəhər: " + (a.Seher == "" ? "—" : a.Seher);
            seher.Font = new Font("Segoe UI", 9F);
            seher.ForeColor = Color.FromArgb(110, 120, 135);
            seher.Location = new Point(14, 88);
            seher.Size = new Size(252, 18);
            kart.Controls.Add(seher);

            Label aldigi = new Label();
            aldigi.Text = aldigiSay > 0 ? "Aldığı ev: " + aldigiEv + (aldigiSay > 1 ? " (+" + (aldigiSay - 1) + ")" : "") : "Hələ ev almır";
            aldigi.Font = new Font("Segoe UI", 9F, aldigiSay > 0 ? FontStyle.Bold : FontStyle.Regular);
            aldigi.ForeColor = aldigiSay > 0 ? Color.FromArgb(39, 150, 90) : Color.Gray;
            aldigi.Location = new Point(14, 106);
            aldigi.Size = new Size(252, 18);
            aldigi.AutoEllipsis = true;
            kart.Controls.Add(aldigi);

            Button sec = new Button();
            sec.Text = "Seç / redaktə et";
            sec.Location = new Point(14, 130);
            sec.Size = new Size(252, 26);
            sec.FlatStyle = FlatStyle.Flat;
            sec.FlatAppearance.BorderSize = 0;
            sec.BackColor = Color.FromArgb(238, 243, 247);
            sec.ForeColor = Color.FromArgb(27, 38, 59);
            sec.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            sec.Cursor = Cursors.Hand;
            kart.Controls.Add(sec);

            TiklanabilirEt(kart, a, AliciKart_Click);
            return kart;
        }

        void AliciKart_Click(object sender, EventArgs e)
        {
            Alici a = ((Control)sender).Tag as Alici;
            if (a == null) return;

            secilenAlici = a;
            Vurgula(flowAlicilar, a);
            AliciFormuDoldur(a);
        }

        void AliciFormuDoldur(Alici a)
        {
            ButunXetalariSil();
            txtAAd.Text = a.Ad;
            txtASoyad.Text = a.Soyad;
            txtATel.Text = a.Telefon;
            txtASeher.Text = a.Seher;
            txtAButce.Text = a.Butce.ToString();
            cmbAAxtarish.Text = a.Axtarish;
            txtAQeyd.Text = a.Qeyd;
        }

        void AliciFormuTemizle()
        {
            secilenAlici = null;
            ButunXetalariSil();
            txtAAd.Clear();
            txtASoyad.Clear();
            txtATel.Clear();
            txtASeher.Clear();
            txtAButce.Clear();
            txtAQeyd.Clear();
            cmbAAxtarish.SelectedIndex = 0;
            Vurgula(flowAlicilar, null);
        }

        bool YoxlaAlici(Alici a)
        {
            ButunXetalariSil();
            bool duzgundur = true;

            if (txtAAd.Text.Trim() == "")
            {
                xeta.SetError(txtAAd, "Ad boş ola bilməz.");
                duzgundur = false;
            }
            if (txtASoyad.Text.Trim() == "")
            {
                xeta.SetError(txtASoyad, "Soyad boş ola bilməz.");
                duzgundur = false;
            }
            if (!TelefonDuzgundur(txtATel.Text))
            {
                xeta.SetError(txtATel, "Telefon düzgün deyil: ən azı 7 rəqəm, yalnız rəqəm və + - ( ) işarələri.");
                duzgundur = false;
            }

            // Büdcə boş ola bilər; doldurulubsa mənfi olmamalı və rəqəm olmalıdır
            int butce = 0;
            if (txtAButce.Text.Trim() != "")
            {
                if (!int.TryParse(txtAButce.Text.Trim(), out butce) || butce < 0)
                {
                    xeta.SetError(txtAButce, "Büdcə mənfi ola bilməz, yalnız rəqəm yazın.");
                    duzgundur = false;
                }
            }
            if (!duzgundur)
            {
                MessageBox.Show("Zəhmət olmasa qırmızı işarəli xanaları düzəldin!");
                return false;
            }

            a.Ad = txtAAd.Text.Trim();
            a.Soyad = txtASoyad.Text.Trim();
            a.Telefon = txtATel.Text.Trim();
            a.Seher = txtASeher.Text.Trim();
            a.Butce = butce;
            a.Axtarish = cmbAAxtarish.Text;
            a.Qeyd = txtAQeyd.Text;
            return true;
        }

        private void btnAliciElave_Click(object sender, EventArgs e)
        {
            Alici yeni = new Alici();
            if (!YoxlaAlici(yeni)) return;

            int maxId = 0;
            foreach (Alici a in alicilar)
                if (a.Id > maxId) maxId = a.Id;
            yeni.Id = maxId + 1;

            alicilar.Add(yeni);
            secilenAlici = yeni;
            SaxlaAlicilar();
            MelumatlariYenile();
            Vurgula(flowAlicilar, yeni);
            MessageBox.Show("Alıcı əlavə olundu!");
        }

        private void btnAliciYenile_Click(object sender, EventArgs e)
        {
            if (secilenAlici == null)
            {
                MessageBox.Show("Əvvəlcə kartdan alıcı seçin!");
                return;
            }
            if (!YoxlaAlici(secilenAlici)) return;

            SaxlaAlicilar();
            MelumatlariYenile();
            Vurgula(flowAlicilar, secilenAlici);
            MessageBox.Show("Alıcı məlumatları yeniləndi!");
        }

        private void btnAliciSil_Click(object sender, EventArgs e)
        {
            if (secilenAlici == null)
            {
                MessageBox.Show("Əvvəlcə kartdan alıcı seçin!");
                return;
            }

            // Alıcının aldığı ev varsa silmək olmaz
            int say = 0;
            foreach (Ev ev in evler)
                if (ev.AliciId == secilenAlici.Id && ev.Status == "Satılıb") say++;

            if (say > 0)
            {
                MessageBox.Show("Bu alıcının aldığı " + say + " ev var, ona görə silinə bilməz.");
                return;
            }

            DialogResult cavab = MessageBox.Show(secilenAlici.TamAd + " silinsin?", "Təsdiq", MessageBoxButtons.YesNo);
            if (cavab == DialogResult.Yes)
            {
                alicilar.Remove(secilenAlici);
                SaxlaAlicilar();
                AliciFormuTemizle();
                MelumatlariYenile();
            }
        }

        private void btnAliciTemiz_Click(object sender, EventArgs e)
        {
            AliciFormuTemizle();
        }

        // ============================================================
        //  SATILANLAR SƏHİFƏSİ (satış hesabatı + satılmış evlər)
        // ============================================================
        void SatilanlariGoster()
        {
            flowSatilan.Controls.Clear();

            List<Ev> satilanlar = new List<Ev>();
            int cemi = 0, maks = 0;
            Ev maksEv = null;

            foreach (Ev ev in evler)
            {
                if (ev.Status != "Satılıb") continue;
                satilanlar.Add(ev);
                cemi += ev.Qiymet;
                if (ev.Qiymet > maks) { maks = ev.Qiymet; maksEv = ev; }
            }

            // Ən yeni satış yuxarıda olsun
            satilanlar.Sort((a, b) => b.Id.CompareTo(a.Id));

            lblYekunSay.Text = satilanlar.Count.ToString();
            lblYekunDeyer.Text = cemi.ToString("N0") + " ₼";
            lblYekunGelir.Text = komissiyaHesabla(cemi).ToString("N0") + " ₼";
            lblYekunMaks.Text = (maksEv == null) ? "—" : maksEv.Qiymet.ToString("N0") + " ₼";

            if (satilanlar.Count == 0)
            {
                Label bos = new Label();
                bos.Text = "Hələ satılmış ev yoxdur.\n«Evlər» bölməsində evi seçin, «Alıcı» xanasından alıcını seçin və «Satıldı» düyməsini basın.";
                bos.Font = new Font("Segoe UI", 10F);
                bos.ForeColor = Color.Gray;
                bos.AutoSize = true;
                bos.Margin = new Padding(10, 20, 0, 0);
                flowSatilan.Controls.Add(bos);
                return;
            }

            foreach (Ev ev in satilanlar)
                flowSatilan.Controls.Add(SatilanKartYarat(ev));
        }

        // Satılan bir ev üçün geniş sətir-kart: ev + satıcı + alıcı + komissiya
        Panel SatilanKartYarat(Ev ev)
        {
            Panel kart = new Panel();
            kart.Size = new Size(850, 116);
            kart.BackColor = Color.White;
            kart.Margin = new Padding(0, 0, 12, 12);
            kart.Tag = ev;

            // --- kiçik şəkil ---
            PictureBox sekil = new PictureBox();
            sekil.Location = new Point(12, 12);
            sekil.Size = new Size(132, 92);
            sekil.SizeMode = PictureBoxSizeMode.Zoom;
            sekil.BackColor = Color.FromArgb(233, 238, 243);
            SekilQoy(sekil, ev.Sekil);
            kart.Controls.Add(sekil);

            // --- evin adı, yeri, qiyməti ---
            Label basliq = new Label();
            basliq.Text = ev.Basliq;
            basliq.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            basliq.ForeColor = Color.FromArgb(27, 38, 59);
            basliq.Location = new Point(156, 12);
            basliq.Size = new Size(280, 24);
            basliq.AutoEllipsis = true;
            kart.Controls.Add(basliq);

            Label yer = new Label();
            yer.Text = ev.Seher + " • " + ev.Unvan;
            yer.Font = new Font("Segoe UI", 8.5F);
            yer.ForeColor = Color.Gray;
            yer.Location = new Point(156, 38);
            yer.Size = new Size(280, 18);
            yer.AutoEllipsis = true;
            kart.Controls.Add(yer);

            Label qiymet = new Label();
            qiymet.Text = ev.Qiymet.ToString("N0") + " ₼";
            qiymet.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            qiymet.ForeColor = Color.FromArgb(0, 150, 136);
            qiymet.Location = new Point(156, 62);
            qiymet.AutoSize = true;
            kart.Controls.Add(qiymet);

            // --- kim satdı / kim aldı / nə vaxt ---
            Label satici = new Label();
            satici.Text = "Satıcı: " + SaticiAdi(ev.SaticiId);
            satici.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            satici.ForeColor = Color.FromArgb(52, 73, 94);
            satici.Location = new Point(456, 14);
            satici.Size = new Size(200, 20);
            satici.AutoEllipsis = true;
            kart.Controls.Add(satici);

            Label alici = new Label();
            alici.Text = "Alıcı: " + AliciAdi(ev.AliciId);
            alici.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            alici.ForeColor = Color.FromArgb(39, 150, 90);
            alici.Location = new Point(456, 40);
            alici.Size = new Size(200, 20);
            alici.AutoEllipsis = true;
            kart.Controls.Add(alici);

            Label tarix = new Label();
            tarix.Text = "Tarix: " + ev.SatisTarixi;
            tarix.Font = new Font("Segoe UI", 9F);
            tarix.ForeColor = Color.FromArgb(110, 120, 135);
            tarix.Location = new Point(456, 66);
            tarix.Size = new Size(200, 18);
            kart.Controls.Add(tarix);

            // --- komissiya (gəlir) nişanı ---
            Label gelir = new Label();
            gelir.Text = "Gəlir: +" + komissiyaHesabla(ev.Qiymet).ToString("N0") + " ₼";
            gelir.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            gelir.ForeColor = Color.FromArgb(39, 174, 96);
            gelir.BackColor = Color.FromArgb(230, 247, 243);
            gelir.TextAlign = ContentAlignment.MiddleCenter;
            gelir.Location = new Point(676, 14);
            gelir.Size = new Size(160, 30);
            kart.Controls.Add(gelir);

            Label bax = new Label();
            bax.Text = "Evə bax →";
            bax.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            bax.ForeColor = Color.FromArgb(0, 150, 136);
            bax.Location = new Point(676, 58);
            bax.Size = new Size(160, 20);
            kart.Controls.Add(bax);

            // Karta klikləyəndə Evlər səhifəsinə keçib həmin evi seçirik
            TiklanabilirEt(kart, ev, SatilanKart_Click);
            return kart;
        }

        void SatilanKart_Click(object sender, EventArgs e)
        {
            Ev ev = ((Control)sender).Tag as Ev;
            if (ev == null) return;

            // Filtr/axtarış səbəbindən ev siyahıda gizli qalmasın deyə filtrləri sıfırlayırıq
            yuklenir = true;
            txtAxtar.Clear();
            cmbFiltrNovu.SelectedIndex = 0;
            cmbFiltrStatus.SelectedIndex = 0;
            cmbSirala.SelectedIndex = 0;
            yuklenir = false;

            secilenEv = ev;
            SehifeGoster(0);
            FormuDoldur(ev);
        }

        // ============================================================
        //  AXTARIŞ, FİLTR VƏ SIRALAMA
        // ============================================================
        private void txtAxtar_TextChanged(object sender, EventArgs e)
        {
            if (!yuklenir) SiyahiniGoster();
        }

        private void cmbFiltr_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!yuklenir) SiyahiniGoster();
        }

        private void btnFiltrTemiz_Click(object sender, EventArgs e)
        {
            yuklenir = true;
            txtAxtar.Clear();
            cmbFiltrNovu.SelectedIndex = 0;
            cmbFiltrStatus.SelectedIndex = 0;
            cmbSirala.SelectedIndex = 0;
            yuklenir = false;
            SiyahiniGoster();
        }

        // ============================================================
        //  XANA YOXLAMASI VƏ ERROR PROVIDER (qırmızı xəta işarəsi)
        // ============================================================
        // Bütün xanalardakı xəta işarələrini silir
        void ButunXetalariSil()
        {
            Control[] xanalar = {
                txtBasliq, txtSeher, txtUnvan, txtSahe, txtQiymet, txtTelefon,
                txtSAd, txtSSoyad, txtSTel, txtAAd, txtASoyad, txtATel, txtAButce,
                cmbSatici, cmbAlici
            };
            foreach (Control c in xanalar)
                xeta.SetError(c, "");
        }

        // Telefondakı bütün simvollar rəqəm və ya + - ( ) boşluqdur?
        bool TelefonSimvollariDuzgundur(string metn)
        {
            foreach (char c in metn)
                if (!char.IsDigit(c) && " +-()".IndexOf(c) < 0) return false;
            return true;
        }

        // Telefon düzgündür: yalnız icazəli simvollar və ən azı 7 rəqəm
        bool TelefonDuzgundur(string metn)
        {
            if (!TelefonSimvollariDuzgundur(metn)) return false;
            int reqem = 0;
            foreach (char c in metn)
                if (char.IsDigit(c)) reqem++;
            return reqem >= 7;
        }

        // Telefon xanalarına hərf yazmaq olmaz (yalnız rəqəm və + - ( ) boşluq)
        private void Telefon_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar)) return;
            if (char.IsDigit(e.KeyChar) || " +-()".IndexOf(e.KeyChar) >= 0)
            {
                xeta.SetError((Control)sender, "");
                return;
            }
            e.Handled = true;   // hərfi qəbul etmirik
            xeta.SetError((Control)sender, "Telefon nömrəsində hərf ola bilməz! Yalnız rəqəm, boşluq və + - ( ) yazın.");
        }

        // Yapışdırma və s. ilə hərf düşərsə dərhal xəta göstəririk
        private void Telefon_TextChanged(object sender, EventArgs e)
        {
            TextBox tb = (TextBox)sender;
            if (tb.Text.Trim() == "")
                xeta.SetError(tb, "");
            else if (!TelefonSimvollariDuzgundur(tb.Text))
                xeta.SetError(tb, "Telefon nömrəsində hərf ola bilməz! Yalnız rəqəm, boşluq və + - ( ) yazın.");
            else
                xeta.SetError(tb, "");
        }

        // Rəqəm xanalarına (sahə, qiymət, büdcə) yalnız rəqəm yazmaq olar
        private void Rakam_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar) || char.IsDigit(e.KeyChar))
            {
                xeta.SetError((Control)sender, "");
                return;
            }
            e.Handled = true;
            xeta.SetError((Control)sender, "Bu xanaya yalnız rəqəm yazmaq olar!");
        }

        // Yapışdırma ilə səhv mətn düşərsə xəta işarəsi göstəririk
        private void Rakam_TextChanged(object sender, EventArgs e)
        {
            TextBox tb = (TextBox)sender;
            int deyer;
            if (tb.Text.Trim() == "")
                xeta.SetError(tb, "");
            else if (!int.TryParse(tb.Text.Trim(), out deyer) || deyer < 0)
                xeta.SetError(tb, "Yalnız mənfi olmayan rəqəm yazılmalıdır!");
            else
                xeta.SetError(tb, "");
        }

        // Ad və soyad xanalarına rəqəm yazmaq olmaz (hərf, boşluq, - və ' olar)
        private void Ad_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar)) return;
            if (char.IsLetter(e.KeyChar) || e.KeyChar == ' ' || e.KeyChar == '-' || e.KeyChar == '\'')
            {
                xeta.SetError((Control)sender, "");
                return;
            }
            e.Handled = true;
            xeta.SetError((Control)sender, "Ad və soyadda rəqəm və simvol ola bilməz!");
        }

        // ============================================================
        //  ÇIXIŞ
        // ============================================================
        private void btnCixis_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
