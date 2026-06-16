using ITVarlikTakip.Domain.Common;

namespace ITVarlikTakip.Domain.Entities;

public class BakimKaydi : BaseEntity
{
    public Guid VarlikId { get; set; }
    public Varlik Varlik { get; set; } = null!;
    public string Baslik { get; set; } = string.Empty;
    public string? Aciklama { get; set; }
    public DateTime Tarih { get; set; } = DateTime.UtcNow;
    public decimal? Maliyet { get; set; }
    public DateTime? SonrakiBakimTarihi { get; set; }
    public string? YapanKurum { get; set; }
}
