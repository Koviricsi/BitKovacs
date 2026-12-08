using BitKovacsAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace BitKovacsAPI.Database
{
    public class BitKovacsContext : DbContext
    {
        public BitKovacsContext(DbContextOptions<BitKovacsContext> options) : base(options)
        {
        }

        public DbSet<Alkatresz> Alkatresz { get; set; }
        public DbSet<Cim> Cim { get; set; }
        public DbSet<Felhasznalo> Felhasznalo { get; set; }
        public DbSet<FelhAlkVelemenyez> FelhAlkVelemenyez { get; set; }
        public DbSet<Kategoria> Kategoria { get; set; }
        public DbSet<Konfiguracio> Konfiguracio { get; set; }
        public DbSet<KonfAlkTartalmaz> KonfAlkTartalmaz { get; set; }
        public DbSet<Kupon> Kupon { get; set; }
        public DbSet<Rendeles> Rendeles { get; set; }
        public DbSet<RendAlkMegrendel> RendAlkMegrendel { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Alkatresz>(entity =>
            {
                entity.ToTable("alkatresz");
                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.KategoriaId).HasColumnName("kategoria_id");
                entity.Property(e => e.Nev).HasColumnName("nev");
                entity.Property(e => e.Keszlet).HasColumnName("keszlet");
                entity.Property(e => e.NettoAr).HasColumnName("netto_ar");
                entity.Property(e => e.Afa).HasColumnName("afa");
                entity.Property(e => e.Pontszam).HasColumnName("pontszam");
                entity.Property(e => e.Adatok).HasColumnName("adatok");
                entity.HasOne(e => e.Kategoria).WithMany().HasForeignKey(e => e.KategoriaId);
            });

            modelBuilder.Entity<Cim>(entity =>
            {
                entity.ToTable("cim");
                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.FelhId).HasColumnName("felh_id");
                entity.Property(e => e.Orszag).HasColumnName("orszag");
                entity.Property(e => e.Telepules).HasColumnName("telepules");
                entity.Property(e => e.Iranyitoszam).HasColumnName("iranyitoszam");
                entity.Property(e => e.KozteruletNev).HasColumnName("kozterulet_nev");
                entity.Property(e => e.KozteruletTipus).HasColumnName("kozterulet_tipus");
                entity.Property(e => e.Hazszam).HasColumnName("hazszam");
                entity.Property(e => e.Epulet).HasColumnName("epulet");
                entity.Property(e => e.Emelet).HasColumnName("emelet");
                entity.Property(e => e.Ajto).HasColumnName("ajto");
                entity.Property(e => e.Adoszam).HasColumnName("adoszam");
                entity.HasOne(e => e.Felhasznalo).WithMany().HasForeignKey(e => e.FelhId);
            });

            modelBuilder.Entity<Felhasznalo>(entity =>
            {
                entity.ToTable("felhasznalo");
                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.Vezeteknev).HasColumnName("vezeteknev");
                entity.Property(e => e.Keresztnev).HasColumnName("keresztnev");
                entity.Property(e => e.Email).HasColumnName("email");
                entity.Property(e => e.Szerepkor).HasColumnName("szerepkor");
                entity.Property(e => e.Jelszo).HasColumnName("jelszo");
                entity.Property(e => e.Telefonszam).HasColumnName("telefonszam");
                entity.Property(e => e.Token).HasColumnName("token");
            });

            modelBuilder.Entity<FelhAlkVelemenyez>(entity =>
            {
                entity.ToTable("felh_alk_velemenyez");
                entity.HasKey(e => new { e.FelhId, e.AlkId });
                entity.Property(e => e.FelhId).HasColumnName("felh_id");
                entity.Property(e => e.AlkId).HasColumnName("alk_id");
                entity.Property(e => e.Pontszam).HasColumnName("pontszam");
                entity.Property(e => e.KedvencnekJelol).HasColumnName("kedvencnek_jelol");
                entity.Property(e => e.Datum).HasColumnName("datum");
                entity.Property(e => e.Szoveg).HasColumnName("szoveg");
                entity.HasOne(e => e.Felhasznalo).WithMany().HasForeignKey(e => e.FelhId);
                entity.HasOne(e => e.Alkatresz).WithMany().HasForeignKey(e => e.AlkId);
            });

            modelBuilder.Entity<Kategoria>(entity =>
            {
                entity.ToTable("kategoria");
                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.SzuloId).HasColumnName("szulo_id");
                entity.Property(e => e.Nev).HasColumnName("nev");
                entity.HasOne(e => e.Szulo).WithMany().HasForeignKey(e => e.SzuloId);
            });

            modelBuilder.Entity<Konfiguracio>(entity =>
            {
                entity.ToTable("konfiguracio");
                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.FelhasznaloId).HasColumnName("felhasznalo_id");
                entity.Property(e => e.Nev).HasColumnName("nev");
                entity.Property(e => e.Leiras).HasColumnName("leiras");
                entity.Property(e => e.LetrehozasDatum).HasColumnName("letrehozas_datum");
                entity.HasOne(e => e.Felhasznalo).WithMany().HasForeignKey(e => e.FelhasznaloId);
            });

            modelBuilder.Entity<KonfAlkTartalmaz>(entity =>
            {
                entity.ToTable("konf_alk_tartalmaz");
                entity.HasKey(e => new { e.KonfId, e.AlkId });
                entity.Property(e => e.KonfId).HasColumnName("konf_id");
                entity.Property(e => e.AlkId).HasColumnName("alk_id");
                entity.Property(e => e.Mennyiseg).HasColumnName("mennyiseg");
                entity.HasOne(e => e.Konfiguracio).WithMany().HasForeignKey(e => e.KonfId);
                entity.HasOne(e => e.Alkatresz).WithMany().HasForeignKey(e => e.AlkId);
            });

            modelBuilder.Entity<Kupon>(entity =>
            {
                entity.ToTable("kupon");
                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.Kod).HasColumnName("kod");
                entity.Property(e => e.Tipus).HasColumnName("tipus");
                entity.Property(e => e.KedvErtek).HasColumnName("kedv_ertek");
                entity.Property(e => e.MinKosarertek).HasColumnName("min_kosarertek");
            });

            modelBuilder.Entity<Rendeles>(entity =>
            {
                entity.ToTable("rendeles");
                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.FelhasznaloId).HasColumnName("felhasznalo_id");
                entity.Property(e => e.KuponId).HasColumnName("kupon_id");
                entity.Property(e => e.SzalCimId).HasColumnName("szal_cim_id");
                entity.Property(e => e.SzamCimId).HasColumnName("szam_cim_id");
                entity.Property(e => e.Statusz).HasColumnName("statusz");
                entity.Property(e => e.BruttoOsszeg).HasColumnName("brutto_osszeg");
                entity.Property(e => e.NettoOsszeg).HasColumnName("netto_osszeg");
                entity.Property(e => e.RendelesDatum).HasColumnName("rendeles_datum");
                entity.Property(e => e.FizetesiMod).HasColumnName("fizetesi_mod");
                entity.Property(e => e.SzallitasiMod).HasColumnName("szallitasi_mod");
                entity.HasOne(e => e.Felhasznalo).WithMany().HasForeignKey(e => e.FelhasznaloId);
                entity.HasOne(e => e.Kupon).WithMany().HasForeignKey(e => e.KuponId);
                entity.HasOne(e => e.SzallitasiCim).WithMany().HasForeignKey(e => e.SzalCimId);
                entity.HasOne(e => e.SzamlazasiCim).WithMany().HasForeignKey(e => e.SzamCimId);
            });

            modelBuilder.Entity<RendAlkMegrendel>(entity =>
            {
                entity.ToTable("rend_alk_megrendel");
                entity.HasKey(e => new { e.RendId, e.AlkId });
                entity.Property(e => e.RendId).HasColumnName("rend_id");
                entity.Property(e => e.AlkId).HasColumnName("alk_id");
                entity.Property(e => e.Mennyiseg).HasColumnName("mennyiseg");
                entity.Property(e => e.NettoAr).HasColumnName("netto_ar");
                entity.Property(e => e.Afa).HasColumnName("afa");
                entity.HasOne(e => e.Rendeles).WithMany().HasForeignKey(e => e.RendId);
                entity.HasOne(e => e.Alkatresz).WithMany().HasForeignKey(e => e.AlkId);
            });
        }
    }
}
