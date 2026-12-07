namespace BitKovacsAPI.Models
{
    public class FelhAlkVelemenyez
    {
        public int FelhId { get; set; }
        public int AlkId { get; set; }
        public int? Pontszam { get; set; }
        public bool KedvencnekJelol { get; set; }
        public DateTime Datum { get; set; }
        public string? Szoveg { get; set; }

        public Felhasznalo? Felhasznalo { get; set; }
        public Alkatresz? Alkatresz { get; set; }
    }
}