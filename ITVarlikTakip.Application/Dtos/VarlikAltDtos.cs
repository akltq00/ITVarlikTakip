namespace ITVarlikTakip.Application.Dtos;

public record VarlikNotDto(Guid Id, Guid VarlikId, string Baslik, string Icerik, bool Onemli, DateTime OlusturulmaTarihi);
public record VarlikNotOlusturDto(string Baslik, string Icerik, bool Onemli);
public record VarlikNotGuncelleDto(string Baslik, string Icerik, bool Onemli);

public record BakimKaydiDto(Guid Id, Guid VarlikId, string Baslik, string? Aciklama, DateTime Tarih, decimal? Maliyet, DateTime? SonrakiBakimTarihi, string? YapanKurum, DateTime OlusturulmaTarihi);
public record BakimKaydiOlusturDto(string Baslik, string? Aciklama, DateTime Tarih, decimal? Maliyet, DateTime? SonrakiBakimTarihi, string? YapanKurum);
public record BakimKaydiGuncelleDto(string Baslik, string? Aciklama, DateTime Tarih, decimal? Maliyet, DateTime? SonrakiBakimTarihi, string? YapanKurum);

public record VarlikAtamaDto(Guid Id, Guid VarlikId, string PersonelAdi, string? Eposta, DateTime AtamaTarihi, DateTime? IadeTarihi, string? Not, DateTime OlusturulmaTarihi);
public record VarlikAtamaOlusturDto(string PersonelAdi, string? Eposta, DateTime AtamaTarihi, DateTime? IadeTarihi, string? Not);
public record VarlikAtamaGuncelleDto(string PersonelAdi, string? Eposta, DateTime AtamaTarihi, DateTime? IadeTarihi, string? Not);

public record VarlikOzelAlanDto(Guid Id, Guid VarlikId, string Anahtar, string Deger, DateTime OlusturulmaTarihi);
public record VarlikOzelAlanOlusturDto(string Anahtar, string Deger);
public record VarlikOzelAlanGuncelleDto(string Anahtar, string Deger);

public record LisansDto(Guid Id, string Ad, string? LisansAnahtari, int? KoltukSayisi, DateTime? Baslangic, DateTime? Bitis, string? Uretici, Guid? VarlikId, DateTime OlusturulmaTarihi);
public record LisansOlusturDto(string Ad, string? LisansAnahtari, int? KoltukSayisi, DateTime? Baslangic, DateTime? Bitis, string? Uretici, Guid? VarlikId);
public record LisansGuncelleDto(string Ad, string? LisansAnahtari, int? KoltukSayisi, DateTime? Baslangic, DateTime? Bitis, string? Uretici, Guid? VarlikId);

public record AgKaydiDto(Guid Id, Guid VarlikId, string? IpAdresi, string? MacAdresi, string? Hostname, string? AgNotu, DateTime OlusturulmaTarihi);
public record AgKaydiOlusturDto(string? IpAdresi, string? MacAdresi, string? Hostname, string? AgNotu);
public record AgKaydiGuncelleDto(string? IpAdresi, string? MacAdresi, string? Hostname, string? AgNotu);
