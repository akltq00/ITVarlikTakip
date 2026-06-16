using ITVarlikTakip.Application.Abstractions;
using ITVarlikTakip.Application.Common.Models;
using ITVarlikTakip.Application.Dtos;
using ITVarlikTakip.Domain.Entities;
using ITVarlikTakip.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace ITVarlikTakip.Infrastructure.Services;

public class VarlikService(ApplicationDbContext db) : IVarlikService
{
    public async Task<SayfalamaSonucu<VarlikListeOgesiDto>> ListeleAsync(VarlikFiltreDto filtre, SayfalamaIstegi sayfa, CancellationToken ct = default)
    {
        var q = db.Varliklar
            .AsNoTracking()
            .Include(x => x.Kategori)
            .Include(x => x.Durum)
            .Include(x => x.Lokasyon)
            .Include(x => x.Departman)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(filtre.Arama))
        {
            var a = filtre.Arama.Trim();
            q = q.Where(x => x.Ad.Contains(a) || x.EnvanterNo.Contains(a) || (x.SeriNumarasi != null && x.SeriNumarasi.Contains(a)));
        }
        if (filtre.KategoriId is { } kid) q = q.Where(x => x.KategoriId == kid);
        if (filtre.DurumId is { } did) q = q.Where(x => x.DurumId == did);
        if (filtre.LokasyonId is { } lid) q = q.Where(x => x.LokasyonId == lid);
        if (filtre.DepartmanId is { } depid) q = q.Where(x => x.DepartmanId == depid);
        if (filtre.TedarikciId is { } tid) q = q.Where(x => x.TedarikciId == tid);

        var toplam = await q.CountAsync(ct);
        var liste = await q
            .OrderByDescending(x => x.OlusturulmaTarihi)
            .Skip((sayfa.GecerliSayfa - 1) * sayfa.GecerliSayfaBoyutu)
            .Take(sayfa.GecerliSayfaBoyutu)
            .Select(x => new VarlikListeOgesiDto(
                x.Id,
                x.Ad,
                x.EnvanterNo,
                x.Kategori.Ad,
                x.Durum.Ad,
                x.Lokasyon != null ? x.Lokasyon.Ad : null,
                x.Departman != null ? x.Departman.Ad : null,
                x.OlusturulmaTarihi))
            .ToListAsync(ct);

        return new SayfalamaSonucu<VarlikListeOgesiDto>(liste, toplam, sayfa.GecerliSayfa, sayfa.GecerliSayfaBoyutu);
    }

    public async Task<VarlikDetayDto?> GetirAsync(Guid id, CancellationToken ct = default)
    {
        return await db.Varliklar.AsNoTracking()
            .Include(x => x.Kategori)
            .Include(x => x.Durum)
            .Include(x => x.Lokasyon)
            .Include(x => x.Departman)
            .Include(x => x.Tedarikci)
            .Where(x => x.Id == id)
            .Select(x => new VarlikDetayDto(
                x.Id,
                x.Ad,
                x.EnvanterNo,
                x.SeriNumarasi,
                x.Model,
                x.Uretici,
                x.SatinAlmaTarihi,
                x.SatinAlmaMaliyeti,
                x.GarantiBitis,
                x.Aciklama,
                x.Barkod,
                x.KategoriId,
                x.Kategori.Ad,
                x.DurumId,
                x.Durum.Ad,
                x.LokasyonId,
                x.Lokasyon != null ? x.Lokasyon.Ad : null,
                x.DepartmanId,
                x.Departman != null ? x.Departman.Ad : null,
                x.TedarikciId,
                x.Tedarikci != null ? x.Tedarikci.Ad : null,
                x.OlusturulmaTarihi,
                x.GuncellenmeTarihi))
            .FirstOrDefaultAsync(ct);
    }

    public async Task<VarlikDetayDto> OlusturAsync(VarlikOlusturDto dto, CancellationToken ct = default)
    {
        var entity = new Varlik
        {
            Ad = dto.Ad,
            EnvanterNo = dto.EnvanterNo,
            SeriNumarasi = dto.SeriNumarasi,
            Model = dto.Model,
            Uretici = dto.Uretici,
            SatinAlmaTarihi = dto.SatinAlmaTarihi,
            SatinAlmaMaliyeti = dto.SatinAlmaMaliyeti,
            GarantiBitis = dto.GarantiBitis,
            Aciklama = dto.Aciklama,
            Barkod = dto.Barkod,
            KategoriId = dto.KategoriId,
            DurumId = dto.DurumId,
            LokasyonId = dto.LokasyonId,
            DepartmanId = dto.DepartmanId,
            TedarikciId = dto.TedarikciId
        };
        db.Varliklar.Add(entity);
        await db.SaveChangesAsync(ct);
        return (await GetirAsync(entity.Id, ct))!;
    }

    public async Task<VarlikDetayDto?> GuncelleAsync(Guid id, VarlikGuncelleDto dto, CancellationToken ct = default)
    {
        var entity = await db.Varliklar.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (entity is null) return null;
        entity.Ad = dto.Ad;
        entity.EnvanterNo = dto.EnvanterNo;
        entity.SeriNumarasi = dto.SeriNumarasi;
        entity.Model = dto.Model;
        entity.Uretici = dto.Uretici;
        entity.SatinAlmaTarihi = dto.SatinAlmaTarihi;
        entity.SatinAlmaMaliyeti = dto.SatinAlmaMaliyeti;
        entity.GarantiBitis = dto.GarantiBitis;
        entity.Aciklama = dto.Aciklama;
        entity.Barkod = dto.Barkod;
        entity.KategoriId = dto.KategoriId;
        entity.DurumId = dto.DurumId;
        entity.LokasyonId = dto.LokasyonId;
        entity.DepartmanId = dto.DepartmanId;
        entity.TedarikciId = dto.TedarikciId;
        entity.GuncellenmeTarihi = DateTime.UtcNow;
        await db.SaveChangesAsync(ct);
        return await GetirAsync(id, ct);
    }

    public async Task<bool> YumusakSilAsync(Guid id, CancellationToken ct = default)
    {
        var entity = await db.Varliklar.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (entity is null) return false;
        entity.SilindiMi = true;
        entity.GuncellenmeTarihi = DateTime.UtcNow;
        await db.SaveChangesAsync(ct);
        return true;
    }

    public Task<int> ToplamSayAsync(CancellationToken ct = default) =>
        db.Varliklar.AsNoTracking().CountAsync(ct);
}
