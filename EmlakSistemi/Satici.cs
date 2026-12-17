namespace EmlakSistemi
{
    // Evi satan şəxsi (satıcını) saxlayan sinif
    public class Satici
    {
        public int Id;
        public string Ad;
        public string Soyad;
        public string Telefon;
        public string Seher;
        public string Qeyd;

        // Ad və soyadı birlikdə qaytarır (kartlarda və combo-larda göstərmək üçün)
        public string TamAd
        {
            get { return Ad + " " + Soyad; }
        }
    }
}
