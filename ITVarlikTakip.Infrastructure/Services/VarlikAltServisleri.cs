using ITVarlikTakip.Application.Abstractions;
using ITVarlikTakip.Application.Dtos;
using ITVarlikTakip.Domain.Entities;
using ITVarlikTakip.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace ITVarlikTakip.Infrastructure.Services;

public class VarlikNotService(ApplicationDbContext db) : IVarlikNotService
{
    public async Task<IReadOnlyList<VarlikNotDto>> VarlikNotlariniGetirAsync(Guid varlikId, CancellationToken ct = default) =>
        await db.VarlikNotlar.AsNoTracking().Where(x => x.VarlikId == varlikId).OrderByDescending(x => x.OlusturulmaTarihi)
            .Select(x => new VarlikNotDto(x.Id, x.VarlikId, x.Baslik, x.Icerik, x.Onemli, x.OlusturulmaTarihi)).ToListAsync(ct);

    public async Task<VarlikNotDto?> GetirAsync(Guid id, CancellationToken ct = default) =>
        await db.VarlikNotlar.AsNoTracking().Where(x => x.Id == id)
            .Select(x => new VarlikNotDto(x.Id, x.VarlikId, x.Baslik, x.Icerik, x.Onemli, x.OlusturulmaTarihi)).FirstOrDefaultAsync(ct);

    public async Task<VarlikNotDto> OlusturAsync(Guid varlikId, VarlikNotOlusturDto dto, CancellationToken ct = default)
    {
        var e = new VarlikNot { VarlikId = varlikId, Baslik = dto.Baslik, Icerik = dto.Icerik, Onemli = dto.Onemli };
        db.VarlikNotlar.Add(e);
        await db.SaveChangesAsync(ct);
        return (await GetirAsync(e.Id, ct))!;
    }

    public async Task<VarlikNotDto?> GuncelleAsync(Guid id, VarlikNotGuncelleDto dto, CancellationToken ct = default)
    {
        var e = await db.VarlikNotlar.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (e is null) return null;
        e.Baslik = dto.Baslik; e.Icerik = dto.Icerik; e.Onemli = dto.Onemli; e.GuncellenmeTarihi = DateTime.UtcNow;
        await db.SaveChangesAsync(ct);
        return await GetirAsync(id, ct);
    }

    public async Task<bool> YumusakSilAsync(Guid id, CancellationToken ct = default)
    {
        var e = await db.VarlikNotlar.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (e is null) return false;
        e.SilindiMi = true; e.GuncellenmeTarihi = DateTime.UtcNow;
        await db.SaveChangesAsync(ct);
        return true;
    }
}

public class BakimKaydiService(ApplicationDbContext db) : IBakimKaydiService
{
    public async Task<IReadOnlyList<BakimKaydiDto>> VarlikKayitlariniGetirAsync(Guid varlikId, CancellationToken ct = default) =>
        await db.BakimKayitlari.AsNoTracking().Where(x => x.VarlikId == varlikId).OrderByDescending(x => x.Tarih)
            .Select(x => new BakimKaydiDto(x.Id, x.VarlikId, x.Baslik, x.Aciklama, x.Tarih, x.Maliyet, x.SonrakiBakimTarihi, x.YapanKurum, x.OlusturulmaTarihi)).ToListAsync(ct);

    public async Task<BakimKaydiDto?> GetirAsync(Guid id, CancellationToken ct = default) =>
        await db.BakimKayitlari.AsNoTracking().Where(x => x.Id == id)
            .Select(x => new BakimKaydiDto(x.Id, x.VarlikId, x.Baslik, x.Aciklama, x.Tarih, x.Maliyet, x.SonrakiBakimTarihi, x.YapanKurum, x.OlusturulmaTarihi)).FirstOrDefaultAsync(ct);

    public async Task<BakimKaydiDto> OlusturAsync(Guid varlikId, BakimKaydiOlusturDto dto, CancellationToken ct = default)
    {
        var e = new BakimKaydi
        {
            VarlikId = varlikId,
            Baslik = dto.Baslik,
            Aciklama = dto.Aciklama,
            Tarih = dto.Tarih,
            Maliyet = dto.Maliyet,
            SonrakiBakimTarihi = dto.SonrakiBakimTarihi,
            YapanKurum = dto.YapanKurum
        };
        db.BakimKayitlari.Add(e);
        await db.SaveChangesAsync(ct);
        return (await GetirAsync(e.Id, ct))!;
    }

    public async Task<BakimKaydiDto?> GuncelleAsync(Guid id, BakimKaydiGuncelleDto dto, CancellationToken ct = default)
    {
        var e = await db.BakimKayitlari.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (e is null) return null;
        e.Baslik = dto.Baslik; e.Aciklama = dto.Aciklama; e.Tarih = dto.Tarih; e.Maliyet = dto.Maliyet;
        e.SonrakiBakimTarihi = dto.SonrakiBakimTarihi; e.YapanKurum = dto.YapanKurum; e.GuncellenmeTarihi = DateTime.UtcNow;
        await db.SaveChangesAsync(ct);
        return await GetirAsync(id, ct);
    }

    public async Task<bool> YumusakSilAsync(Guid id, CancellationToken ct = default)
    {
        var e = await db.BakimKayitlari.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (e is null) return false;
        e.SilindiMi = true; e.GuncellenmeTarihi = DateTime.UtcNow;
        await db.SaveChangesAsync(ct);
        return true;
    }
}

public class VarlikAtamaService(ApplicationDbContext db) : IVarlikAtamaService
{
    public async Task<IReadOnlyList<VarlikAtamaDto>> VarlikAtamalariniGetirAsync(Guid varlikId, CancellationToken ct = default) =>
        await db.VarlikAtamalari.AsNoTracking().Where(x => x.VarlikId == varlikId).OrderByDescending(x => x.AtamaTarihi)
            .Select(x => new VarlikAtamaDto(x.Id, x.VarlikId, x.PersonelAdi, x.Eposta, x.AtamaTarihi, x.IadeTarihi, x.Not, x.OlusturulmaTarihi)).ToListAsync(ct);

    public async Task<VarlikAtamaDto?> GetirAsync(Guid id, CancellationToken ct = default) =>
        await db.VarlikAtamalari.AsNoTracking().Where(x => x.Id == id)
            .Select(x => new VarlikAtamaDto(x.Id, x.VarlikId, x.PersonelAdi, x.Eposta, x.AtamaTarihi, x.IadeTarihi, x.Not, x.OlusturulmaTarihi)).FirstOrDefaultAsync(ct);

    public async Task<VarlikAtamaDto> OlusturAsync(Guid varlikId, VarlikAtamaOlusturDto dto, CancellationToken ct = default)
    {
        var e = new VarlikAtama
        {
            VarlikId = varlikId,
            PersonelAdi = dto.PersonelAdi,
            Eposta = dto.Eposta,
            AtamaTarihi = dto.AtamaTarihi,
            IadeTarihi = dto.IadeTarihi,
            Not = dto.Not
        };
        db.VarlikAtamalari.Add(e);
        await db.SaveChangesAsync(ct);
        return (await GetirAsync(e.Id, ct))!;
    }

    public async Task<VarlikAtamaDto?> GuncelleAsync(Guid id, VarlikAtamaGuncelleDto dto, CancellationToken ct = default)
    {
        var e = await db.VarlikAtamalari.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (e is null) return null;
        e.PersonelAdi = dto.PersonelAdi; e.Eposta = dto.Eposta; e.AtamaTarihi = dto.AtamaTarihi; e.IadeTarihi = dto.IadeTarihi; e.Not = dto.Not;
        e.GuncellenmeTarihi = DateTime.UtcNow;
        await db.SaveChangesAsync(ct);
        return await GetirAsync(id, ct);
    }

    public async Task<bool> YumusakSilAsync(Guid id, CancellationToken ct = default)
    {
        var e = await db.VarlikAtamalari.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (e is null) return false;
        e.SilindiMi = true; e.GuncellenmeTarihi = DateTime.UtcNow;
        await db.SaveChangesAsync(ct);
        return true;
    }
}

public class VarlikOzelAlanService(ApplicationDbContext db) : IVarlikOzelAlanService
{
    public async Task<IReadOnlyList<VarlikOzelAlanDto>> VarlikAlanlariniGetirAsync(Guid varlikId, CancellationToken ct = default) =>
        await db.VarlikOzelAlanlar.AsNoTracking().Where(x => x.VarlikId == varlikId).OrderBy(x => x.Anahtar)
            .Select(x => new VarlikOzelAlanDto(x.Id, x.VarlikId, x.Anahtar, x.Deger, x.OlusturulmaTarihi)).ToListAsync(ct);

    public async Task<VarlikOzelAlanDto?> GetirAsync(Guid id, CancellationToken ct = default) =>
        await db.VarlikOzelAlanlar.AsNoTracking().Where(x => x.Id == id)
            .Select(x => new VarlikOzelAlanDto(x.Id, x.VarlikId, x.Anahtar, x.Deger, x.OlusturulmaTarihi)).FirstOrDefaultAsync(ct);

    public async Task<VarlikOzelAlanDto> OlusturAsync(Guid varlikId, VarlikOzelAlanOlusturDto dto, CancellationToken ct = default)
    {
        var e = new VarlikOzelAlan { VarlikId = varlikId, Anahtar = dto.Anahtar, Deger = dto.Deger };
        db.VarlikOzelAlanlar.Add(e);
        await db.SaveChangesAsync(ct);
        return (await GetirAsync(e.Id, ct))!;
    }

    public async Task<VarlikOzelAlanDto?> GuncelleAsync(Guid id, VarlikOzelAlanGuncelleDto dto, CancellationToken ct = default)
    {
        var e = await db.VarlikOzelAlanlar.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (e is null) return null;
        e.Anahtar = dto.Anahtar; e.Deger = dto.Deger; e.GuncellenmeTarihi = DateTime.UtcNow;
        await db.SaveChangesAsync(ct);
        return await GetirAsync(id, ct);
    }

    public async Task<bool> YumusakSilAsync(Guid id, CancellationToken ct = default)
    {
        var e = await db.VarlikOzelAlanlar.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (e is null) return false;
        e.SilindiMi = true; e.GuncellenmeTarihi = DateTime.UtcNow;
        await db.SaveChangesAsync(ct);
        return true;
    }
}

public class LisansService(ApplicationDbContext db) : ILisansService
{
    public async Task<IReadOnlyList<LisansDto>> TumunuGetirAsync(CancellationToken ct = default) =>
        await db.Lisanslar.AsNoTracking().OrderBy(x => x.Ad)
            .Select(x => new LisansDto(x.Id, x.Ad, x.LisansAnahtari, x.KoltukSayisi, x.Baslangic, x.Bitis, x.Uretici, x.VarlikId, x.OlusturulmaTarihi)).ToListAsync(ct);

    public async Task<IReadOnlyList<LisansDto>> VarlikLisanslariniGetirAsync(Guid varlikId, CancellationToken ct = default) =>
        await db.Lisanslar.AsNoTracking().Where(x => x.VarlikId == varlikId).OrderBy(x => x.Ad)
            .Select(x => new LisansDto(x.Id, x.Ad, x.LisansAnahtari, x.KoltukSayisi, x.Baslangic, x.Bitis, x.Uretici, x.VarlikId, x.OlusturulmaTarihi)).ToListAsync(ct);

    public async Task<LisansDto?> GetirAsync(Guid id, CancellationToken ct = default) =>
        await db.Lisanslar.AsNoTracking().Where(x => x.Id == id)
            .Select(x => new LisansDto(x.Id, x.Ad, x.LisansAnahtari, x.KoltukSayisi, x.Baslangic, x.Bitis, x.Uretici, x.VarlikId, x.OlusturulmaTarihi)).FirstOrDefaultAsync(ct);

    public async Task<LisansDto> OlusturAsync(LisansOlusturDto dto, CancellationToken ct = default)
    {
        var e = new Lisans
        {
            Ad = dto.Ad,
            LisansAnahtari = dto.LisansAnahtari,
            KoltukSayisi = dto.KoltukSayisi,
            Baslangic = dto.Baslangic,
            Bitis = dto.Bitis,
            Uretici = dto.Uretici,
            VarlikId = dto.VarlikId
        };
        db.Lisanslar.Add(e);
        await db.SaveChangesAsync(ct);
        return (await GetirAsync(e.Id, ct))!;
    }

    public async Task<LisansDto?> GuncelleAsync(Guid id, LisansGuncelleDto dto, CancellationToken ct = default)
    {
        var e = await db.Lisanslar.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (e is null) return null;
        e.Ad = dto.Ad; e.LisansAnahtari = dto.LisansAnahtari; e.KoltukSayisi = dto.KoltukSayisi;
        e.Baslangic = dto.Baslangic; e.Bitis = dto.Bitis; e.Uretici = dto.Uretici; e.VarlikId = dto.VarlikId; e.GuncellenmeTarihi = DateTime.UtcNow;
        await db.SaveChangesAsync(ct);
        return await GetirAsync(id, ct);
    }

    public async Task<bool> YumusakSilAsync(Guid id, CancellationToken ct = default)
    {
        var e = await db.Lisanslar.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (e is null) return false;
        e.SilindiMi = true; e.GuncellenmeTarihi = DateTime.UtcNow;
        await db.SaveChangesAsync(ct);
        return true;
    }
}

public class AgKaydiService(ApplicationDbContext db) : IAgKaydiService
{
    public async Task<IReadOnlyList<AgKaydiDto>> VarlikKayitlariniGetirAsync(Guid varlikId, CancellationToken ct = default) =>
        await db.AgKayitlari.AsNoTracking().Where(x => x.VarlikId == varlikId).OrderBy(x => x.IpAdresi)
            .Select(x => new AgKaydiDto(x.Id, x.VarlikId, x.IpAdresi, x.MacAdresi, x.Hostname, x.AgNotu, x.OlusturulmaTarihi)).ToListAsync(ct);

    public async Task<AgKaydiDto?> GetirAsync(Guid id, CancellationToken ct = default) =>
        await db.AgKayitlari.AsNoTracking().Where(x => x.Id == id)
            .Select(x => new AgKaydiDto(x.Id, x.VarlikId, x.IpAdresi, x.MacAdresi, x.Hostname, x.AgNotu, x.OlusturulmaTarihi)).FirstOrDefaultAsync(ct);

    public async Task<AgKaydiDto> OlusturAsync(Guid varlikId, AgKaydiOlusturDto dto, CancellationToken ct = default)
    {
        var e = new AgKaydi { VarlikId = varlikId, IpAdresi = dto.IpAdresi, MacAdresi = dto.MacAdresi, Hostname = dto.Hostname, AgNotu = dto.AgNotu };
        db.AgKayitlari.Add(e);
        await db.SaveChangesAsync(ct);
        return (await GetirAsync(e.Id, ct))!;
    }

    public async Task<AgKaydiDto?> GuncelleAsync(Guid id, AgKaydiGuncelleDto dto, CancellationToken ct = default)
    {
        var e = await db.AgKayitlari.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (e is null) return null;
        e.IpAdresi = dto.IpAdresi; e.MacAdresi = dto.MacAdresi; e.Hostname = dto.Hostname; e.AgNotu = dto.AgNotu; e.GuncellenmeTarihi = DateTime.UtcNow;
        await db.SaveChangesAsync(ct);
        return await GetirAsync(id, ct);
    }

    public async Task<bool> YumusakSilAsync(Guid id, CancellationToken ct = default)
    {
        var e = await db.AgKayitlari.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (e is null) return false;
        e.SilindiMi = true; e.GuncellenmeTarihi = DateTime.UtcNow;
        await db.SaveChangesAsync(ct);
        return true;
    }
}
