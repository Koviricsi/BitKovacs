namespace BitKovacsAPI.Models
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

        public Felhasznalo? Felhasznalo { get; set; }
        public Kupon? Kupon { get; set; }
        public Cim? SzallitasiCim { get; set; }
        public Cim? SzamlazasiCim { get; set; }
    }
}
