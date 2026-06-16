using Bogus;
using ITVarlikTakip.Domain.Entities;
using ITVarlikTakip.Domain.Enums;
using ITVarlikTakip.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace ITVarlikTakip.Infrastructure.Persistence;

public static class VeriTohumlayici
{
    public static async Task TohumlaAsync(IServiceProvider services, CancellationToken ct = default)
    {
        await using var scope = services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<UygulamaKullanici>>();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole<Guid>>>();
        var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("VeriTohumlayici");

        await context.Database.MigrateAsync(ct);

        // 1. Kimlik ve Rol Ayarları
        const string adminRol = "Yonetici";
        if (!await roleManager.RoleExistsAsync(adminRol))
        {
            await roleManager.CreateAsync(new IdentityRole<Guid> { Name = adminRol, NormalizedName = adminRol.ToUpperInvariant() });
        }

        const string eposta = "admin@itvarlik.com";
        if (await userManager.FindByEmailAsync(eposta) is null)
        {
            var adminUser = new UygulamaKullanici { UserName = eposta, Email = eposta, TamAd = "Sistem Yöneticisi", EmailConfirmed = true };
            await userManager.CreateAsync(adminUser, "Admin123!");
            await userManager.AddToRoleAsync(adminUser, adminRol);
        }

        if (await context.Varliklar.AnyAsync(ct)) return;

        // 2. Bogus Kurulumu (Türkçe Yerelleştirme)
        var faker = new Faker("tr");

        // 3. Sabit Durumlar
        var durumlar = new List<Durum>
        {
            new() { Ad = "Kullanımda", Tip = DurumTipi.Kullanımda, Renk = "#22c55e" },
            new() { Ad = "Stokta", Tip = DurumTipi.Beklemede, Renk = "#eab308" },
            new() { Ad = "Arızalı", Tip = DurumTipi.Arızalı, Renk = "#ef4444" },
            new() { Ad = "Bakımda", Tip = DurumTipi.Tamirde, Renk = "#f97316" },
            new() { Ad = "Hurda", Tip = DurumTipi.Arşivlendi, Renk = "#64748b" }
        };
        context.Durumlar.AddRange(durumlar);

        // 4. Kategoriler (10 Adet)
        var kategoriAdlari = new[] { "Dizüstü Bilgisayar", "Masaüstü Bilgisayar", "Monitör", "Yazıcı", "Ağ Cihazı", "Sunucu", "Depolama (NAS)", "IP Telefon", "Tablet", "Projeksiyon" };
        var kategoriler = kategoriAdlari.Select(ad => new Kategori { Ad = ad, Tip = KategoriTipi.Varlik }).ToList();
        context.Kategoriler.AddRange(kategoriler);

        // 5. Departmanlar (10 Adet)
        var departmanAdlari = new[] { "Bilgi İşlem", "İnsan Kaynakları", "Pazarlama", "Finans", "Ar-Ge", "Lojistik", "Hukuk", "Satın Alma", "Üretim", "Halkla İlişkiler" };
        var departmanlar = departmanAdlari.Select(ad => new Departman { Ad = ad, Kod = ad[..2].ToUpper() }).ToList();
        context.Departmanlar.AddRange(departmanlar);

        // 6. Lokasyonlar
        var lokasyonlar = new List<Lokasyon>
        {
            new() { Ad = "Genel Müdürlük", Sehir = "İstanbul", Ulke = "Türkiye", Adres = "Levent Plaza" },
            new() { Ad = "Bursa Fabrika", Sehir = "Bursa", Ulke = "Türkiye", Adres = "NOSAB" },
            new() { Ad = "Ankara Ofis", Sehir = "Ankara", Ulke = "Türkiye", Adres = "Çankaya" }
        };
        context.Lokasyonlar.AddRange(lokasyonlar);

        // 7. Tedarikçiler (200 Adet)
        var ureticiler = new[] { "Dell", "HP", "Lenovo", "Apple", "Cisco", "Asus", "Logitech", "Samsung" };
        var tedarikciFaker = new Faker<Tedarikci>("tr")
            .RuleFor(t => t.Ad, f => f.Company.CompanyName())
            .RuleFor(t => t.YetkiliKisi, f => f.Name.FullName())
            .RuleFor(t => t.Eposta, (f, t) => f.Internet.Email(t.YetkiliKisi))
            .RuleFor(t => t.Telefon, f => f.Phone.PhoneNumber("+90 ### ### ## ##"));
        
        var tedarikciler = tedarikciFaker.Generate(200);
        context.Tedarikciler.AddRange(tedarikciler);

        await context.SaveChangesAsync(ct);

        // 8. Varlıklar (3000 Adet)
        var varlikFaker = new Faker<Varlik>("tr")
            .RuleFor(v => v.Ad, f => f.Commerce.ProductName())
            .RuleFor(v => v.EnvanterNo, f => $"INV-{10000 + f.IndexGlobal}")
            .RuleFor(v => v.Model, f => f.Commerce.Color() + " Series Pro")
            .RuleFor(v => v.Uretici, f => f.PickRandom(ureticiler))
            .RuleFor(v => v.SeriNumarasi, f => f.Random.AlphaNumeric(12).ToUpper())
            .RuleFor(v => v.SatinAlmaTarihi, f => f.Date.Past(3))
            .RuleFor(v => v.GarantiBitis, (f, v) => v.SatinAlmaTarihi.Value.AddYears(2))
            .RuleFor(v => v.Kategori, f => f.PickRandom(kategoriler))
            .RuleFor(v => v.Durum, f => f.PickRandom(durumlar))
            .RuleFor(v => v.Lokasyon, f => f.PickRandom(lokasyonlar))
            .RuleFor(v => v.Departman, f => f.PickRandom(departmanlar))
            .RuleFor(v => v.Tedarikci, f => f.PickRandom(tedarikciler));

        var varliklar = varlikFaker.Generate(3000);
        context.Varliklar.AddRange(varliklar);
        
        // Bellek yönetimi için SaveChanges
        await context.SaveChangesAsync(ct);

        // 9. Lisanslar (900 Adet)
        var lisansAdlari = new[] { "Windows 11 Pro", "Office 2021", "Adobe Creative Cloud", "JetBrains All Products", "Visual Studio Enterprise", "ESET Endpoint Security" };
        var lisansFaker = new Faker<Lisans>("tr")
            .RuleFor(l => l.Ad, f => f.PickRandom(lisansAdlari))
            .RuleFor(l => l.Uretici, f => f.PickRandom("Microsoft", "Adobe", "JetBrains", "ESET"))
            .RuleFor(l => l.Baslangic, f => f.Date.Past(1))
            .RuleFor(l => l.Bitis, f => f.Date.Future(1))
            .RuleFor(l => l.KoltukSayisi, f => f.Random.Number(1, 50))
            .RuleFor(l => l.Varlik, f => f.PickRandom(varliklar));

        var lisanslar = lisansFaker.Generate(900);
        context.Lisanslar.AddRange(lisanslar);

        await context.SaveChangesAsync(ct);
        logger.LogInformation("3000 Varlık, 900 Lisans ve 200 Tedarikçi başarıyla tohumlandı.");
    }
}