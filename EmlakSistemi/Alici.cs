namespace EmlakSistemi
{
    // Evi alan şəxsi (alıcını / müştərini) saxlayan sinif
    public class Alici
    {
        public int Id;
        public string Ad;
        public string Soyad;
        public string Telefon;
        public string Seher;      // ev axtardığı şəhər
        public int Butce;         // büdcəsi (₼)
        public string Axtarish;   // axtardığı ev növü: "Mənzil", "Həyət evi", "Villa", "Fərqi yoxdur"
        public string Qeyd;

        public string TamAd
        {
            get { return Ad + " " + Soyad; }
        }
    }
}
