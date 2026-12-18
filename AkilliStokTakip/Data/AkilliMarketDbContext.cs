using AkilliStokTakip.Models;
using Microsoft.EntityFrameworkCore;

namespace AkilliStokTakip.Data;

public class AkilliMarketDbContext : DbContext
{
    public AkilliMarketDbContext()
    {
    }

    public AkilliMarketDbContext(DbContextOptions<AkilliMarketDbContext> options)
        : base(options)
    {
    }

    public DbSet<Sube> Subeler => Set<Sube>();
    public DbSet<Kategori> Kategoriler => Set<Kategori>();
    public DbSet<Tedarikci> Tedarikciler => Set<Tedarikci>();
    public DbSet<Urun> Urunler => Set<Urun>();
    public DbSet<SubeStok> SubeStoklari => Set<SubeStok>();
    public DbSet<StokHareketi> StokHareketleri => Set<StokHareketi>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            string connectionString = BaglantiYardimcisi.BaglantiDizesiniGetir();
            optionsBuilder.UseSqlServer(connectionString);
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Sube>(entity =>
        {
            entity.ToTable("Subeler");
            entity.HasKey(e => e.SubeId);
            entity.Property(e => e.SubeKodu).HasMaxLength(20).IsRequired();
            entity.Property(e => e.SubeAdi).HasMaxLength(100).IsRequired();
            entity.Property(e => e.Sehir).HasMaxLength(60).IsRequired();
            entity.Property(e => e.Adres).HasMaxLength(250).IsRequired();
            entity.HasIndex(e => e.SubeKodu).IsUnique();
        });

        modelBuilder.Entity<Kategori>(entity =>
        {
            entity.ToTable("Kategoriler");
            entity.HasKey(e => e.KategoriId);
            entity.Property(e => e.KategoriAdi).HasMaxLength(80).IsRequired();
            entity.Property(e => e.ReyonKodu).HasMaxLength(20).IsRequired();
            entity.Property(e => e.Aciklama).HasMaxLength(250);
            entity.HasIndex(e => e.KategoriAdi).IsUnique();
        });

        modelBuilder.Entity<Tedarikci>(entity =>
        {
            entity.ToTable("Tedarikciler");
            entity.HasKey(e => e.TedarikciId);
            entity.Property(e => e.FirmaAdi).HasMaxLength(120).IsRequired();
            entity.Property(e => e.Telefon).HasMaxLength(30);
            entity.Property(e => e.Eposta).HasMaxLength(100);
            entity.Property(e => e.Adres).HasMaxLength(250);
        });

        modelBuilder.Entity<Urun>(entity =>
        {
            entity.ToTable("Urunler");
            entity.HasKey(e => e.UrunId);
            entity.Property(e => e.Barkod).HasMaxLength(40).IsRequired();
            entity.Property(e => e.UrunAdi).HasMaxLength(120).IsRequired();
            entity.Property(e => e.BirimFiyat).HasColumnType("decimal(18,2)").IsRequired();
            entity.Property(e => e.KritikStokEsigi).IsRequired();
            entity.HasIndex(e => e.Barkod).IsUnique();

            entity.HasOne(e => e.Kategori)
                  .WithMany(k => k.Urunler)
                  .HasForeignKey(e => e.KategoriId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Tedarikci)
                  .WithMany(t => t.Urunler)
                  .HasForeignKey(e => e.TedarikciId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<SubeStok>(entity =>
        {
            entity.ToTable("SubeStoklari");
            entity.HasKey(e => e.SubeStokId);
            entity.Property(e => e.Miktar).IsRequired();
            entity.Property(e => e.SonGuncellemeTarihi).IsRequired();

            entity.HasOne(e => e.Sube)
                  .WithMany(s => s.SubeStoklari)
                  .HasForeignKey(e => e.SubeId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Urun)
                  .WithMany(u => u.SubeStoklari)
                  .HasForeignKey(e => e.UrunId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(e => new { e.SubeId, e.UrunId }).IsUnique();
        });

        modelBuilder.Entity<StokHareketi>(entity =>
        {
            entity.ToTable("StokHareketleri");
            entity.HasKey(e => e.HareketId);
            entity.Property(e => e.HareketTipi).HasMaxLength(20).IsRequired();
            entity.Property(e => e.Miktar).IsRequired();
            entity.Property(e => e.KilogramMiktar).HasColumnType("decimal(18,3)");
            entity.Property(e => e.BirimMaliyet).HasColumnType("decimal(18,2)").IsRequired();
            entity.Property(e => e.IslemTarihi).IsRequired();
            entity.Property(e => e.Aciklama).HasMaxLength(250);

            entity.HasOne(e => e.Sube)
                  .WithMany(s => s.StokHareketleri)
                  .HasForeignKey(e => e.SubeId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Urun)
                  .WithMany(u => u.StokHareketleri)
                  .HasForeignKey(e => e.UrunId)
                  .OnDelete(DeleteBehavior.Restrict);
        });
    }
}