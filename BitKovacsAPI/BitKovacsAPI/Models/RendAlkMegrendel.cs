namespace BitKovacsAPI.Models
{
    public class RendAlkMegrendel
    {
        public int RendId { get; set; }
        public int AlkId { get; set; }
        public int Mennyiseg { get; set; }
        public int NettoAr { get; set; }
        public int Afa { get; set; }

        public Rendeles? Rendeles { get; set; }
        public Alkatresz? Alkatresz { get; set; }
    }
}