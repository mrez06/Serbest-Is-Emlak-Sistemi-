namespace EmlakSistemi
{
    // Bir evin məlumatlarını saxlayan sinif
    public class Ev
    {
        public int Id;
        public string Basliq;
        public string Novu;
        public string Seher;
        public string Unvan;
        public int Otaq;
        public int Sahe;
        public int Qiymet;
        public string Telefon;
        public string Status;       // "Satılır" və ya "Satılıb"
        public string Sekil;        // şəkil faylının adı
        public string Tesvir;
        public int SaticiId;        // evi satan şəxsin Id-si
        public int AliciId;         // evi alan şəxsin Id-si (satılmayıbsa 0)
        public string SatisTarixi;  // "dd.MM.yyyy" (satılmayıbsa "")
    }
}
