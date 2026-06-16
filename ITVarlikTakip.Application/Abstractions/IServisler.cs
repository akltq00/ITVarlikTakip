using ITVarlikTakip.Application.Common.Models;
using ITVarlikTakip.Application.Dtos;

namespace ITVarlikTakip.Application.Abstractions;

public interface IVarlikService
{
    Task<SayfalamaSonucu<VarlikListeOgesiDto>> ListeleAsync(VarlikFiltreDto filtre, SayfalamaIstegi sayfa, CancellationToken ct = default);
    Task<VarlikDetayDto?> GetirAsync(Guid id, CancellationToken ct = default);
    Task<VarlikDetayDto> OlusturAsync(VarlikOlusturDto dto, CancellationToken ct = default);
    Task<VarlikDetayDto?> GuncelleAsync(Guid id, VarlikGuncelleDto dto, CancellationToken ct = default);
    Task<bool> YumusakSilAsync(Guid id, CancellationToken ct = default);
    Task<int> ToplamSayAsync(CancellationToken ct = default);
}

public interface IKategoriService
{
    Task<IReadOnlyList<KategoriDto>> TumunuGetirAsync(CancellationToken ct = default);
    Task<KategoriDto?> GetirAsync(Guid id, CancellationToken ct = default);
    Task<KategoriDto> OlusturAsync(KategoriOlusturDto dto, CancellationToken ct = default);
    Task<KategoriDto?> GuncelleAsync(Guid id, KategoriGuncelleDto dto, CancellationToken ct = default);
    Task<bool> YumusakSilAsync(Guid id, CancellationToken ct = default);
}

public interface IDurumService
{
    Task<IReadOnlyList<DurumDto>> TumunuGetirAsync(CancellationToken ct = default);
    Task<DurumDto?> GetirAsync(Guid id, CancellationToken ct = default);
    Task<DurumDto> OlusturAsync(DurumOlusturDto dto, CancellationToken ct = default);
    Task<DurumDto?> GuncelleAsync(Guid id, DurumGuncelleDto dto, CancellationToken ct = default);
    Task<bool> YumusakSilAsync(Guid id, CancellationToken ct = default);
}

public interface ITedarikciService
{
    Task<IReadOnlyList<TedarikciDto>> TumunuGetirAsync(CancellationToken ct = default);
    Task<TedarikciDto?> GetirAsync(Guid id, CancellationToken ct = default);
    Task<TedarikciDto> OlusturAsync(TedarikciOlusturDto dto, CancellationToken ct = default);
    Task<TedarikciDto?> GuncelleAsync(Guid id, TedarikciGuncelleDto dto, CancellationToken ct = default);
    Task<bool> YumusakSilAsync(Guid id, CancellationToken ct = default);
}

public interface ILokasyonService
{
    Task<IReadOnlyList<LokasyonDto>> TumunuGetirAsync(CancellationToken ct = default);
    Task<LokasyonDto?> GetirAsync(Guid id, CancellationToken ct = default);
    Task<LokasyonDto> OlusturAsync(LokasyonOlusturDto dto, CancellationToken ct = default);
    Task<LokasyonDto?> GuncelleAsync(Guid id, LokasyonGuncelleDto dto, CancellationToken ct = default);
    Task<bool> YumusakSilAsync(Guid id, CancellationToken ct = default);
}

public interface IDepartmanService
{
    Task<IReadOnlyList<DepartmanDto>> TumunuGetirAsync(CancellationToken ct = default);
    Task<DepartmanDto?> GetirAsync(Guid id, CancellationToken ct = default);
    Task<DepartmanDto> OlusturAsync(DepartmanOlusturDto dto, CancellationToken ct = default);
    Task<DepartmanDto?> GuncelleAsync(Guid id, DepartmanGuncelleDto dto, CancellationToken ct = default);
    Task<bool> YumusakSilAsync(Guid id, CancellationToken ct = default);
}

public interface IVarlikNotService
{
    Task<IReadOnlyList<VarlikNotDto>> VarlikNotlariniGetirAsync(Guid varlikId, CancellationToken ct = default);
    Task<VarlikNotDto?> GetirAsync(Guid id, CancellationToken ct = default);
    Task<VarlikNotDto> OlusturAsync(Guid varlikId, VarlikNotOlusturDto dto, CancellationToken ct = default);
    Task<VarlikNotDto?> GuncelleAsync(Guid id, VarlikNotGuncelleDto dto, CancellationToken ct = default);
    Task<bool> YumusakSilAsync(Guid id, CancellationToken ct = default);
}

public interface IBakimKaydiService
{
    Task<IReadOnlyList<BakimKaydiDto>> VarlikKayitlariniGetirAsync(Guid varlikId, CancellationToken ct = default);
    Task<BakimKaydiDto?> GetirAsync(Guid id, CancellationToken ct = default);
    Task<BakimKaydiDto> OlusturAsync(Guid varlikId, BakimKaydiOlusturDto dto, CancellationToken ct = default);
    Task<BakimKaydiDto?> GuncelleAsync(Guid id, BakimKaydiGuncelleDto dto, CancellationToken ct = default);
    Task<bool> YumusakSilAsync(Guid id, CancellationToken ct = default);
}

public interface IVarlikAtamaService
{
    Task<IReadOnlyList<VarlikAtamaDto>> VarlikAtamalariniGetirAsync(Guid varlikId, CancellationToken ct = default);
    Task<VarlikAtamaDto?> GetirAsync(Guid id, CancellationToken ct = default);
    Task<VarlikAtamaDto> OlusturAsync(Guid varlikId, VarlikAtamaOlusturDto dto, CancellationToken ct = default);
    Task<VarlikAtamaDto?> GuncelleAsync(Guid id, VarlikAtamaGuncelleDto dto, CancellationToken ct = default);
    Task<bool> YumusakSilAsync(Guid id, CancellationToken ct = default);
}

public interface IVarlikOzelAlanService
{
    Task<IReadOnlyList<VarlikOzelAlanDto>> VarlikAlanlariniGetirAsync(Guid varlikId, CancellationToken ct = default);
    Task<VarlikOzelAlanDto?> GetirAsync(Guid id, CancellationToken ct = default);
    Task<VarlikOzelAlanDto> OlusturAsync(Guid varlikId, VarlikOzelAlanOlusturDto dto, CancellationToken ct = default);
    Task<VarlikOzelAlanDto?> GuncelleAsync(Guid id, VarlikOzelAlanGuncelleDto dto, CancellationToken ct = default);
    Task<bool> YumusakSilAsync(Guid id, CancellationToken ct = default);
}

public interface ILisansService
{
    Task<IReadOnlyList<LisansDto>> TumunuGetirAsync(CancellationToken ct = default);
    Task<IReadOnlyList<LisansDto>> VarlikLisanslariniGetirAsync(Guid varlikId, CancellationToken ct = default);
    Task<LisansDto?> GetirAsync(Guid id, CancellationToken ct = default);
    Task<LisansDto> OlusturAsync(LisansOlusturDto dto, CancellationToken ct = default);
    Task<LisansDto?> GuncelleAsync(Guid id, LisansGuncelleDto dto, CancellationToken ct = default);
    Task<bool> YumusakSilAsync(Guid id, CancellationToken ct = default);
}

public interface IAgKaydiService
{
    Task<IReadOnlyList<AgKaydiDto>> VarlikKayitlariniGetirAsync(Guid varlikId, CancellationToken ct = default);
    Task<AgKaydiDto?> GetirAsync(Guid id, CancellationToken ct = default);
    Task<AgKaydiDto> OlusturAsync(Guid varlikId, AgKaydiOlusturDto dto, CancellationToken ct = default);
    Task<AgKaydiDto?> GuncelleAsync(Guid id, AgKaydiGuncelleDto dto, CancellationToken ct = default);
    Task<bool> YumusakSilAsync(Guid id, CancellationToken ct = default);
}

public interface IRaporService
{
    Task<OzetPanelDto> OzetPanelAsync(CancellationToken ct = default);
}

public interface IKimlikService
{
    Task<GirisYaniti?> GirisYapAsync(GirisIstegi istek, CancellationToken ct = default);
}
