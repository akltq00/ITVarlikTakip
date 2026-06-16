namespace ITVarlikTakip.Application.Dtos;

public record OzetPanelDto(
    int ToplamVarlik,
    int AktifAtama,
    int YaklasanGaranti30Gun,
    int YaklasanLisans30Gun,
    IReadOnlyList<AdetGrupDto> KategoriBazinda,
    IReadOnlyList<AdetGrupDto> DurumBazinda);

public record AdetGrupDto(string Ad, int Adet);
