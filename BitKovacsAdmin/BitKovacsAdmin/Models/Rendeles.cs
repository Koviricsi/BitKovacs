using System.Text.Json.Serialization;

namespace BitKovacsAdmin.Models
{
    public class Rendeles
    {
        public int Id { get; set; }
        public int FelhasznaloId { get; set; }
        public int? KuponId { get; set; }
        public int? SzalCimId { get; set; }
        public int? SzamCimId { get; set; }
        public string? Statusz { get; set; }
        public int BruttoOsszeg { get; set; }
        public int NettoOsszeg { get; set; }
        public DateTime? RendelesDatum { get; set; }
        public string? FizetesiMod { get; set; }
        public string? SzallitasiMod { get; set; }

        public Kupon? Kupon { get; set; }
        public Cim? SzallitasiCim { get; set; }
        public Cim? SzamlazasiCim { get; set; }

        [JsonIgnore]
        public string FelhasznaloNev { get; set; } = "";

        [JsonIgnore]
        public string KuponKod => Kupon?.Kod ?? "-";

        [JsonIgnore]
        public string SzallitasiCimSzoveg => SzallitasiCim?.RovidCim ?? "-";

        [JsonIgnore]
        public string SzamlazasiCimSzoveg => SzamlazasiCim?.RovidCim ?? "-";

        [JsonIgnore]
        public string MegjelenesNev => $"#{Id} - {FelhasznaloNev} ({Statusz})";
    }

    public class RendelesDTO
    {
        public int? FelhasznaloId { get; set; }
        public int? KuponId { get; set; }
        public int? SzalCimId { get; set; }
        public int? SzamCimId { get; set; }
        public string? Statusz { get; set; }
        public int? BruttoOsszeg { get; set; }
        public int? NettoOsszeg { get; set; }
        public DateTime? RendelesDatum { get; set; }
        public string? FizetesiMod { get; set; }
        public string? SzallitasiMod { get; set; }
    }
}
