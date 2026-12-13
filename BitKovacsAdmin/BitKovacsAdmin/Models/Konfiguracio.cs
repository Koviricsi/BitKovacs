using System.Text.Json.Serialization;

namespace BitKovacsAdmin.Models
{
    public class Konfiguracio
    {
        public int Id { get; set; }
        public int FelhasznaloId { get; set; }
        public string? Nev { get; set; }
        public string? Leiras { get; set; }
        public DateTime LetrehozasDatum { get; set; }

        [JsonIgnore]
        public string FelhasznaloNev { get; set; } = "";

        [JsonIgnore]
        public string MegjelenesNev => $"#{Id} - {Nev}";
    }

    public class KonfiguracioDTO
    {
        public int? FelhasznaloId { get; set; }
        public string? Nev { get; set; }
        public string? Leiras { get; set; }
        public DateTime? LetrehozasDatum { get; set; }
    }
}
