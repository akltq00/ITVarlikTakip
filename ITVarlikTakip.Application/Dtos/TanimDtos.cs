using ITVarlikTakip.Domain.Enums;

namespace ITVarlikTakip.Application.Dtos;

public record KategoriDto(Guid Id, string Ad, KategoriTipi Tip, string? Resim, DateTime OlusturulmaTarihi);
public record KategoriOlusturDto(string Ad, KategoriTipi Tip, string? Resim);
public record KategoriGuncelleDto(string Ad, KategoriTipi Tip, string? Resim);

public record DurumDto(Guid Id, string Ad, DurumTipi Tip, string? Renk, string? Notlar, DateTime OlusturulmaTarihi);
public record DurumOlusturDto(string Ad, DurumTipi Tip, string? Renk, string? Notlar);
public record DurumGuncelleDto(string Ad, DurumTipi Tip, string? Renk, string? Notlar);

public record TedarikciDto(Guid Id, string Ad, string? YetkiliKisi, string? Eposta, string? Telefon, string? Adres, string? WebSitesi, DateTime OlusturulmaTarihi);
public record TedarikciOlusturDto(string Ad, string? YetkiliKisi, string? Eposta, string? Telefon, string? Adres, string? WebSitesi);
public record TedarikciGuncelleDto(string Ad, string? YetkiliKisi, string? Eposta, string? Telefon, string? Adres, string? WebSitesi);

public record LokasyonDto(Guid Id, string Ad, string? Adres, string? Sehir, string? Ulke, Guid? UstLokasyonId, DateTime OlusturulmaTarihi);
public record LokasyonOlusturDto(string Ad, string? Adres, string? Sehir, string? Ulke, Guid? UstLokasyonId);
public record LokasyonGuncelleDto(string Ad, string? Adres, string? Sehir, string? Ulke, Guid? UstLokasyonId);

public record DepartmanDto(Guid Id, string Ad, string? Kod, Guid? UstDepartmanId, DateTime OlusturulmaTarihi);
public record DepartmanOlusturDto(string Ad, string? Kod, Guid? UstDepartmanId);
public record DepartmanGuncelleDto(string Ad, string? Kod, Guid? UstDepartmanId);
