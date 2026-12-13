using System.Text.Json.Serialization;

namespace BitKovacsAdmin.Models
{
    public class RendAlkMegrendel
    {
        public int RendId { get; set; }
        public int AlkId { get; set; }
        public int Mennyiseg { get; set; }
        public int NettoAr { get; set; }
        public int Afa { get; set; }

        public Alkatresz? Alkatresz { get; set; }

        [JsonIgnore]
        public string RendelesMegnevezes { get; set; } = "";

        [JsonIgnore]
        public string AlkatreszNev => Alkatresz?.Nev ?? AlkId.ToString();
    }

    public class RendAlkMegrendelDTO
    {
        public int? RendId { get; set; }
        public int? AlkId { get; set; }
        public int? Mennyiseg { get; set; }
        public int? NettoAr { get; set; }
        public int? Afa { get; set; }
    }
}
