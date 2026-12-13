using System.Text.Json.Serialization;

namespace BitKovacsAdmin.Models
{
    public class Cim
    {
        public int Id { get; set; }
        public int FelhId { get; set; }
        public string? Orszag { get; set; }
        public string? Telepules { get; set; }
        public string? Iranyitoszam { get; set; }
        public string? KozteruletNev { get; set; }
        public string? KozteruletTipus { get; set; }
        public string? Hazszam { get; set; }
        public string? Epulet { get; set; }
        public string? Emelet { get; set; }
        public string? Ajto { get; set; }
        public string? Adoszam { get; set; }

        [JsonIgnore]
        public string FelhasznaloNev { get; set; } = "";

        [JsonIgnore]
        public string RovidCim => $"#{Id} - {Iranyitoszam} {Telepules}, {KozteruletNev} {KozteruletTipus} {Hazszam}";
    }

    public class CimDTO
    {
        public int? FelhId { get; set; }
        public string? Orszag { get; set; }
        public string? Telepules { get; set; }
        public string? Iranyitoszam { get; set; }
        public string? KozteruletNev { get; set; }
        public string? KozteruletTipus { get; set; }
        public string? Hazszam { get; set; }
        public string? Epulet { get; set; }
        public string? Emelet { get; set; }
        public string? Ajto { get; set; }
        public string? Adoszam { get; set; }
    }
}
