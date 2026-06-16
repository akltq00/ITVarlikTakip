using ITVarlikTakip.Application.Abstractions;
using ITVarlikTakip.Application.Dtos;
using ITVarlikTakip.Domain.Entities;
using ITVarlikTakip.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace ITVarlikTakip.Infrastructure.Services;

public class KategoriService(ApplicationDbContext db) : IKategoriService
{
    public async Task<IReadOnlyList<KategoriDto>> TumunuGetirAsync(CancellationToken ct = default) =>
        await db.Kategoriler.AsNoTracking().OrderBy(x => x.Ad)
            .Select(x => new KategoriDto(x.Id, x.Ad, x.Tip, x.Resim, x.OlusturulmaTarihi)).ToListAsync(ct);

    public async Task<KategoriDto?> GetirAsync(Guid id, CancellationToken ct = default) =>
        await db.Kategoriler.AsNoTracking().Where(x => x.Id == id)
            .Select(x => new KategoriDto(x.Id, x.Ad, x.Tip, x.Resim, x.OlusturulmaTarihi)).FirstOrDefaultAsync(ct);

    public async Task<KategoriDto> OlusturAsync(KategoriOlusturDto dto, CancellationToken ct = default)
    {
        var e = new Kategori { Ad = dto.Ad, Tip = dto.Tip, Resim = dto.Resim };
        db.Kategoriler.Add(e);
        await db.SaveChangesAsync(ct);
        return (await GetirAsync(e.Id, ct))!;
    }

    public async Task<KategoriDto?> GuncelleAsync(Guid id, KategoriGuncelleDto dto, CancellationToken ct = default)
    {
        var e = await db.Kategoriler.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (e is null) return null;
        e.Ad = dto.Ad; e.Tip = dto.Tip; e.Resim = dto.Resim; e.GuncellenmeTarihi = DateTime.UtcNow;
        await db.SaveChangesAsync(ct);
        return await GetirAsync(id, ct);
    }

    public async Task<bool> YumusakSilAsync(Guid id, CancellationToken ct = default)
    {
        var e = await db.Kategoriler.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (e is null) return false;
        e.SilindiMi = true; e.GuncellenmeTarihi = DateTime.UtcNow;
        await db.SaveChangesAsync(ct);
        return true;
    }
}

public class DurumService(ApplicationDbContext db) : IDurumService
{
    public async Task<IReadOnlyList<DurumDto>> TumunuGetirAsync(CancellationToken ct = default) =>
        await db.Durumlar.AsNoTracking().OrderBy(x => x.Ad)
            .Select(x => new DurumDto(x.Id, x.Ad, x.Tip, x.Renk, x.Notlar, x.OlusturulmaTarihi)).ToListAsync(ct);

    public async Task<DurumDto?> GetirAsync(Guid id, CancellationToken ct = default) =>
        await db.Durumlar.AsNoTracking().Where(x => x.Id == id)
            .Select(x => new DurumDto(x.Id, x.Ad, x.Tip, x.Renk, x.Notlar, x.OlusturulmaTarihi)).FirstOrDefaultAsync(ct);

    public async Task<DurumDto> OlusturAsync(DurumOlusturDto dto, CancellationToken ct = default)
    {
        var e = new Durum { Ad = dto.Ad, Tip = dto.Tip, Renk = dto.Renk, Notlar = dto.Notlar };
        db.Durumlar.Add(e);
        await db.SaveChangesAsync(ct);
        return (await GetirAsync(e.Id, ct))!;
    }

    public async Task<DurumDto?> GuncelleAsync(Guid id, DurumGuncelleDto dto, CancellationToken ct = default)
    {
        var e = await db.Durumlar.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (e is null) return null;
        e.Ad = dto.Ad; e.Tip = dto.Tip; e.Renk = dto.Renk; e.Notlar = dto.Notlar; e.GuncellenmeTarihi = DateTime.UtcNow;
        await db.SaveChangesAsync(ct);
        return await GetirAsync(id, ct);
    }

    public async Task<bool> YumusakSilAsync(Guid id, CancellationToken ct = default)
    {
        var e = await db.Durumlar.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (e is null) return false;
        e.SilindiMi = true; e.GuncellenmeTarihi = DateTime.UtcNow;
        await db.SaveChangesAsync(ct);
        return true;
    }
}

public class TedarikciService(ApplicationDbContext db) : ITedarikciService
{
    public async Task<IReadOnlyList<TedarikciDto>> TumunuGetirAsync(CancellationToken ct = default) =>
        await db.Tedarikciler.AsNoTracking().OrderBy(x => x.Ad)
            .Select(x => new TedarikciDto(x.Id, x.Ad, x.YetkiliKisi, x.Eposta, x.Telefon, x.Adres, x.WebSitesi, x.OlusturulmaTarihi)).ToListAsync(ct);

    public async Task<TedarikciDto?> GetirAsync(Guid id, CancellationToken ct = default) =>
        await db.Tedarikciler.AsNoTracking().Where(x => x.Id == id)
            .Select(x => new TedarikciDto(x.Id, x.Ad, x.YetkiliKisi, x.Eposta, x.Telefon, x.Adres, x.WebSitesi, x.OlusturulmaTarihi)).FirstOrDefaultAsync(ct);

    public async Task<TedarikciDto> OlusturAsync(TedarikciOlusturDto dto, CancellationToken ct = default)
    {
        var e = new Tedarikci { Ad = dto.Ad, YetkiliKisi = dto.YetkiliKisi, Eposta = dto.Eposta, Telefon = dto.Telefon, Adres = dto.Adres, WebSitesi = dto.WebSitesi };
        db.Tedarikciler.Add(e);
        await db.SaveChangesAsync(ct);
        return (await GetirAsync(e.Id, ct))!;
    }

    public async Task<TedarikciDto?> GuncelleAsync(Guid id, TedarikciGuncelleDto dto, CancellationToken ct = default)
    {
        var e = await db.Tedarikciler.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (e is null) return null;
        e.Ad = dto.Ad; e.YetkiliKisi = dto.YetkiliKisi; e.Eposta = dto.Eposta; e.Telefon = dto.Telefon; e.Adres = dto.Adres; e.WebSitesi = dto.WebSitesi;
        e.GuncellenmeTarihi = DateTime.UtcNow;
        await db.SaveChangesAsync(ct);
        return await GetirAsync(id, ct);
    }

    public async Task<bool> YumusakSilAsync(Guid id, CancellationToken ct = default)
    {
        var e = await db.Tedarikciler.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (e is null) return false;
        e.SilindiMi = true; e.GuncellenmeTarihi = DateTime.UtcNow;
        await db.SaveChangesAsync(ct);
        return true;
    }
}

public class LokasyonService(ApplicationDbContext db) : ILokasyonService
{
    public async Task<IReadOnlyList<LokasyonDto>> TumunuGetirAsync(CancellationToken ct = default) =>
        await db.Lokasyonlar.AsNoTracking().OrderBy(x => x.Ad)
            .Select(x => new LokasyonDto(x.Id, x.Ad, x.Adres, x.Sehir, x.Ulke, x.UstLokasyonId, x.OlusturulmaTarihi)).ToListAsync(ct);

    public async Task<LokasyonDto?> GetirAsync(Guid id, CancellationToken ct = default) =>
        await db.Lokasyonlar.AsNoTracking().Where(x => x.Id == id)
            .Select(x => new LokasyonDto(x.Id, x.Ad, x.Adres, x.Sehir, x.Ulke, x.UstLokasyonId, x.OlusturulmaTarihi)).FirstOrDefaultAsync(ct);

    public async Task<LokasyonDto> OlusturAsync(LokasyonOlusturDto dto, CancellationToken ct = default)
    {
        var e = new Lokasyon { Ad = dto.Ad, Adres = dto.Adres, Sehir = dto.Sehir, Ulke = dto.Ulke, UstLokasyonId = dto.UstLokasyonId };
        db.Lokasyonlar.Add(e);
        await db.SaveChangesAsync(ct);
        return (await GetirAsync(e.Id, ct))!;
    }

    public async Task<LokasyonDto?> GuncelleAsync(Guid id, LokasyonGuncelleDto dto, CancellationToken ct = default)
    {
        var e = await db.Lokasyonlar.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (e is null) return null;
        e.Ad = dto.Ad; e.Adres = dto.Adres; e.Sehir = dto.Sehir; e.Ulke = dto.Ulke; e.UstLokasyonId = dto.UstLokasyonId;
        e.GuncellenmeTarihi = DateTime.UtcNow;
        await db.SaveChangesAsync(ct);
        return await GetirAsync(id, ct);
    }

    public async Task<bool> YumusakSilAsync(Guid id, CancellationToken ct = default)
    {
        var e = await db.Lokasyonlar.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (e is null) return false;
        e.SilindiMi = true; e.GuncellenmeTarihi = DateTime.UtcNow;
        await db.SaveChangesAsync(ct);
        return true;
    }
}

public class DepartmanService(ApplicationDbContext db) : IDepartmanService
{
    public async Task<IReadOnlyList<DepartmanDto>> TumunuGetirAsync(CancellationToken ct = default) =>
        await db.Departmanlar.AsNoTracking().OrderBy(x => x.Ad)
            .Select(x => new DepartmanDto(x.Id, x.Ad, x.Kod, x.UstDepartmanId, x.OlusturulmaTarihi)).ToListAsync(ct);

    public async Task<DepartmanDto?> GetirAsync(Guid id, CancellationToken ct = default) =>
        await db.Departmanlar.AsNoTracking().Where(x => x.Id == id)
            .Select(x => new DepartmanDto(x.Id, x.Ad, x.Kod, x.UstDepartmanId, x.OlusturulmaTarihi)).FirstOrDefaultAsync(ct);

    public async Task<DepartmanDto> OlusturAsync(DepartmanOlusturDto dto, CancellationToken ct = default)
    {
        var e = new Departman { Ad = dto.Ad, Kod = dto.Kod, UstDepartmanId = dto.UstDepartmanId };
        db.Departmanlar.Add(e);
        await db.SaveChangesAsync(ct);
        return (await GetirAsync(e.Id, ct))!;
    }

    public async Task<DepartmanDto?> GuncelleAsync(Guid id, DepartmanGuncelleDto dto, CancellationToken ct = default)
    {
        var e = await db.Departmanlar.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (e is null) return null;
        e.Ad = dto.Ad; e.Kod = dto.Kod; e.UstDepartmanId = dto.UstDepartmanId; e.GuncellenmeTarihi = DateTime.UtcNow;
        await db.SaveChangesAsync(ct);
        return await GetirAsync(id, ct);
    }

    public async Task<bool> YumusakSilAsync(Guid id, CancellationToken ct = default)
    {
        var e = await db.Departmanlar.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (e is null) return false;
        e.SilindiMi = true; e.GuncellenmeTarihi = DateTime.UtcNow;
        await db.SaveChangesAsync(ct);
        return true;
    }
}
