using ITVarlikTakip.Domain.Entities;
using ITVarlikTakip.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ITVarlikTakip.Infrastructure.Persistence;

public class ApplicationDbContext : IdentityDbContext<UygulamaKullanici, IdentityRole<Guid>, Guid>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<Varlik> Varliklar => Set<Varlik>();
    public DbSet<Kategori> Kategoriler => Set<Kategori>();
    public DbSet<Durum> Durumlar => Set<Durum>();
    public DbSet<Tedarikci> Tedarikciler => Set<Tedarikci>();
    public DbSet<Lokasyon> Lokasyonlar => Set<Lokasyon>();
    public DbSet<Departman> Departmanlar => Set<Departman>();
    public DbSet<VarlikNot> VarlikNotlar => Set<VarlikNot>();
    public DbSet<BakimKaydi> BakimKayitlari => Set<BakimKaydi>();
    public DbSet<VarlikAtama> VarlikAtamalari => Set<VarlikAtama>();
    public DbSet<VarlikOzelAlan> VarlikOzelAlanlar => Set<VarlikOzelAlan>();
    public DbSet<Lisans> Lisanslar => Set<Lisans>();
    public DbSet<AgKaydi> AgKayitlari => Set<AgKaydi>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Varlik>().HasQueryFilter(x => !x.SilindiMi);
        modelBuilder.Entity<Kategori>().HasQueryFilter(x => !x.SilindiMi);
        modelBuilder.Entity<Durum>().HasQueryFilter(x => !x.SilindiMi);
        modelBuilder.Entity<Tedarikci>().HasQueryFilter(x => !x.SilindiMi);
        modelBuilder.Entity<Lokasyon>().HasQueryFilter(x => !x.SilindiMi);
        modelBuilder.Entity<Departman>().HasQueryFilter(x => !x.SilindiMi);
        modelBuilder.Entity<VarlikNot>().HasQueryFilter(x => !x.SilindiMi);
        modelBuilder.Entity<BakimKaydi>().HasQueryFilter(x => !x.SilindiMi);
        modelBuilder.Entity<VarlikAtama>().HasQueryFilter(x => !x.SilindiMi);
        modelBuilder.Entity<VarlikOzelAlan>().HasQueryFilter(x => !x.SilindiMi);
        modelBuilder.Entity<Lisans>().HasQueryFilter(x => !x.SilindiMi);
        modelBuilder.Entity<AgKaydi>().HasQueryFilter(x => !x.SilindiMi);

        modelBuilder.Entity<Varlik>()
            .HasIndex(x => x.EnvanterNo)
            .IsUnique()
            .HasFilter("[SilindiMi] = 0");

        modelBuilder.Entity<Varlik>()
            .Property(x => x.SatinAlmaMaliyeti)
            .HasPrecision(18, 2);

        modelBuilder.Entity<BakimKaydi>()
            .Property(x => x.Maliyet)
            .HasPrecision(18, 2);

        modelBuilder.Entity<Lokasyon>()
            .HasOne(x => x.UstLokasyon)
            .WithMany(x => x.AltLokasyonlar)
            .HasForeignKey(x => x.UstLokasyonId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Departman>()
            .HasOne(x => x.UstDepartman)
            .WithMany(x => x.AltDepartmanlar)
            .HasForeignKey(x => x.UstDepartmanId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Varlik>()
            .HasOne(x => x.Kategori)
            .WithMany(x => x.Varliklar)
            .HasForeignKey(x => x.KategoriId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Varlik>()
            .HasOne(x => x.Durum)
            .WithMany(x => x.Varliklar)
            .HasForeignKey(x => x.DurumId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Varlik>()
            .HasOne(x => x.Lokasyon)
            .WithMany(x => x.Varliklar)
            .HasForeignKey(x => x.LokasyonId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<Varlik>()
            .HasOne(x => x.Departman)
            .WithMany(x => x.Varliklar)
            .HasForeignKey(x => x.DepartmanId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<Varlik>()
            .HasOne(x => x.Tedarikci)
            .WithMany(x => x.Varliklar)
            .HasForeignKey(x => x.TedarikciId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
