using System.Text.Json.Serialization;

namespace BitKovacsAdmin.Models
{
    public class Kategoria
    {
        public int Id { get; set; }
        public int? SzuloId { get; set; }
        public string? Nev { get; set; }

        public Kategoria? Szulo { get; set; }

        [JsonIgnore]
        public string SzuloNev => Szulo?.Nev ?? "-";

        [JsonIgnore]
        public string MegjelenesNev => $"{Nev} (#{Id})";
    }

    public class KategoriaDTO
    {
        public int? SzuloId { get; set; }
        public string? Nev { get; set; }
    }
}
