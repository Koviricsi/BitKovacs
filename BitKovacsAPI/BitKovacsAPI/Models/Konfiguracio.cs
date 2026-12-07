namespace BitKovacsAPI.Models
{
    public class Konfiguracio
    {
        public int Id { get; set; }
        public int FelhasznaloId { get; set; }
        public string? Nev { get; set; }
        public string? Leiras { get; set; }
        public DateTime LetrehozasDatum { get; set; }

        public Felhasznalo? Felhasznalo { get; set; }
    }
}
