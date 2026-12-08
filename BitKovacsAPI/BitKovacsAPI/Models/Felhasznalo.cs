namespace BitKovacsAPI.Models
{
    public class Felhasznalo
    {
        public int Id { get; set; }
        public string? Vezeteknev { get; set; }
        public string? Keresztnev { get; set; }
        public string? Email { get; set; }
        public string? Szerepkor { get; set; }
        public byte[]? Jelszo { get; set; }
        public string? Telefonszam { get; set; }
        public string? Token { get; set; }
    }
}
