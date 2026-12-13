using System.Text.Json.Serialization;

namespace BitKovacsAdmin.Models
{
    public class KonfAlkTartalmaz
    {
        public int KonfId { get; set; }
        public int AlkId { get; set; }
        public int Mennyiseg { get; set; }

        public Alkatresz? Alkatresz { get; set; }

        [JsonIgnore]
        public string KonfiguracioNev { get; set; } = "";

        [JsonIgnore]
        public string AlkatreszNev => Alkatresz?.Nev ?? AlkId.ToString();
    }

    public class KonfAlkTartalmazDTO
    {
        public int? KonfId { get; set; }
        public int? AlkId { get; set; }
        public int? Mennyiseg { get; set; }
    }
}
