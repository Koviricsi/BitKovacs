namespace BitKovacsAPI.Models
{
    public class Kategoria
    {
        public int Id { get; set; }
        public int? SzuloId { get; set; }
        public string? Nev { get; set; }

        public Kategoria? Szulo { get; set; }
    }
}
