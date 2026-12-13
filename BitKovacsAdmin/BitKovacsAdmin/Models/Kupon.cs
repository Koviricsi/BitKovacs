using System.Text.Json.Serialization;

namespace BitKovacsAdmin.Models
{
    public class Kupon
    {
        public int Id { get; set; }
        public string? Kod { get; set; }
        public string? Tipus { get; set; }
        public int KedvErtek { get; set; }
        public int MinKosarertek { get; set; }

        [JsonIgnore]
        public string MegjelenesNev => $"{Kod} ({Tipus}: {KedvErtek})";
    }

    public class KuponDTO
    {
        public string? Kod { get; set; }
        public string? Tipus { get; set; }
        public int? KedvErtek { get; set; }
        public int? MinKosarertek { get; set; }
    }
}
