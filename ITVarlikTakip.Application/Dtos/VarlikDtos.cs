namespace ITVarlikTakip.Application.Dtos;

public record VarlikListeOgesiDto(
    Guid Id,
    string Ad,
    string EnvanterNo,
    string KategoriAd,
    string DurumAd,
    string? LokasyonAd,
    string? DepartmanAd,
    DateTime OlusturulmaTarihi);

public record VarlikDetayDto(
    Guid Id,
    string Ad,
    string EnvanterNo,
    string? SeriNumarasi,
    string? Model,
    string? Uretici,
    DateTime? SatinAlmaTarihi,
    decimal? SatinAlmaMaliyeti,
    DateTime? GarantiBitis,
    string? Aciklama,
    string? Barkod,
    Guid KategoriId,
    string KategoriAd,
    Guid DurumId,
    string DurumAd,
    Guid? LokasyonId,
    string? LokasyonAd,
    Guid? DepartmanId,
    string? DepartmanAd,
    Guid? TedarikciId,
    string? TedarikciAd,
    DateTime OlusturulmaTarihi,
    DateTime? GuncellenmeTarihi);

public record VarlikOlusturDto(
    string Ad,
    string EnvanterNo,
    string? SeriNumarasi,
    string? Model,
    string? Uretici,
    DateTime? SatinAlmaTarihi,
    decimal? SatinAlmaMaliyeti,
    DateTime? GarantiBitis,
    string? Aciklama,
    string? Barkod,
    Guid KategoriId,
    Guid DurumId,
    Guid? LokasyonId,
    Guid? DepartmanId,
    Guid? TedarikciId);

public record VarlikGuncelleDto(
    string Ad,
    string EnvanterNo,
    string? SeriNumarasi,
    string? Model,
    string? Uretici,
    DateTime? SatinAlmaTarihi,
    decimal? SatinAlmaMaliyeti,
    DateTime? GarantiBitis,
    string? Aciklama,
    string? Barkod,
    Guid KategoriId,
    Guid DurumId,
    Guid? LokasyonId,
    Guid? DepartmanId,
    Guid? TedarikciId);

public record VarlikFiltreDto(
    string? Arama,
    Guid? KategoriId,
    Guid? DurumId,
    Guid? LokasyonId,
    Guid? DepartmanId,
    Guid? TedarikciId);
