using System.Text.Json.Serialization;

namespace BitKovacsAdmin.Models
{
    public class Alkatresz
    {
        public int Id { get; set; }
        public int KategoriaId { get; set; }
        public string? Nev { get; set; }
        public int Keszlet { get; set; }
        public int NettoAr { get; set; }
        public int Afa { get; set; }
        public decimal Pontszam { get; set; }
        public string? Adatok { get; set; }

        public Kategoria? Kategoria { get; set; }

        [JsonIgnore]
        public string KategoriaNev => Kategoria?.Nev ?? KategoriaId.ToString();

        [JsonIgnore]
        public string MegjelenesNev => $"{Nev} (#{Id})";
    }

    public class AlkatreszDTO
    {
        public int? KategoriaId { get; set; }
        public string? Nev { get; set; }
        public int? Keszlet { get; set; }
        public int? NettoAr { get; set; }
        public int? Afa { get; set; }
        public decimal? Pontszam { get; set; }
        public string? Adatok { get; set; }
    }
}
