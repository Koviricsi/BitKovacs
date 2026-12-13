using System.Text.Json.Serialization;

namespace BitKovacsAdmin.Models
{
    public class Felhasznalo
    {
        public int Id { get; set; }
        public string? Vezeteknev { get; set; }
        public string? Keresztnev { get; set; }
        public string? Email { get; set; }
        public string? Szerepkor { get; set; }
        public string? Telefonszam { get; set; }

        [JsonIgnore]
        public string MegjelenesNev => $"{Vezeteknev} {Keresztnev} ({Email})";
    }

    public class FelhasznaloDTO
    {
        public string? Vezeteknev { get; set; }
        public string? Keresztnev { get; set; }
        public string? Email { get; set; }
        public string? Szerepkor { get; set; }
        public string? Jelszo { get; set; }
        public string? Telefonszam { get; set; }
    }
}
