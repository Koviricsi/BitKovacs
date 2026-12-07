namespace BitKovacsAPI.Models
{
    public class KonfAlkTartalmaz
    {
        public int KonfId { get; set; }
        public int AlkId { get; set; }
        public int Mennyiseg { get; set; }

        public Konfiguracio? Konfiguracio { get; set; }
        public Alkatresz? Alkatresz { get; set; }
    }
}