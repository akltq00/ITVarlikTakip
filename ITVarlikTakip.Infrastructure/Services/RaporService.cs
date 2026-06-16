using ITVarlikTakip.Application.Abstractions;
using ITVarlikTakip.Application.Dtos;
using ITVarlikTakip.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace ITVarlikTakip.Infrastructure.Services;

public class RaporService(ApplicationDbContext db) : IRaporService
{
    public async Task<OzetPanelDto> OzetPanelAsync(CancellationToken ct = default)
    {
        var simdi = DateTime.UtcNow;
        var g30 = simdi.AddDays(30);

        var toplamVarlik = await db.Varliklar.AsNoTracking().CountAsync(ct);
        var aktifAtama = await db.VarlikAtamalari.AsNoTracking().CountAsync(x => x.IadeTarihi == null, ct);
        var yaklasanGaranti = await db.Varliklar.AsNoTracking().CountAsync(x => x.GarantiBitis != null && x.GarantiBitis <= g30 && x.GarantiBitis >= simdi, ct);
        var yaklasanLisans = await db.Lisanslar.AsNoTracking().CountAsync(x => x.Bitis != null && x.Bitis <= g30 && x.Bitis >= simdi, ct);

        var kat = await db.Varliklar.AsNoTracking()
            .GroupBy(x => x.Kategori.Ad)
            .Select(g => new AdetGrupDto(g.Key, g.Count()))
            .ToListAsync(ct);

        var dur = await db.Varliklar.AsNoTracking()
            .GroupBy(x => x.Durum.Ad)
            .Select(g => new AdetGrupDto(g.Key, g.Count()))
            .ToListAsync(ct);

        return new OzetPanelDto(toplamVarlik, aktifAtama, yaklasanGaranti, yaklasanLisans, kat, dur);
    }
}
