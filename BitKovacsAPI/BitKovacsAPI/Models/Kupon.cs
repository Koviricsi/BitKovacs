namespace BitKovacsAPI.Models
{
    public class Kupon
    {
        public int Id { get; set; }
        public string? Kod { get; set; }
        public string? Tipus { get; set; }
        public int KedvErtek { get; set; }
        public int MinKosarertek { get; set; }
    }
}
