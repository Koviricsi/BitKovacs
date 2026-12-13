using System.Text.Json.Serialization;

namespace BitKovacsAdmin.Models
{
    public class FelhAlkVelemenyez
    {
        public int FelhId { get; set; }
        public int AlkId { get; set; }
        public int? Pontszam { get; set; }
        public bool KedvencnekJelol { get; set; }
        public DateTime Datum { get; set; }
        public string? Szoveg { get; set; }

        public Alkatresz? Alkatresz { get; set; }

        [JsonIgnore]
        public string FelhasznaloNev { get; set; } = "";

        [JsonIgnore]
        public string AlkatreszNev => Alkatresz?.Nev ?? AlkId.ToString();
    }

    public class VelemenyDTO
    {
        public int? FelhId { get; set; }
        public int? AlkId { get; set; }
        public int? Pontszam { get; set; }
        public bool? KedvencnekJelol { get; set; }
        public DateTime? Datum { get; set; }
        public string? Szoveg { get; set; }
    }
}
