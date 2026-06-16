using ITVarlikTakip.Domain.Common;

namespace ITVarlikTakip.Domain.Entities;

public class VarlikAtama : BaseEntity
{
    public Guid VarlikId { get; set; }
    public Varlik Varlik { get; set; } = null!;
    public string PersonelAdi { get; set; } = string.Empty;
    public string? Eposta { get; set; }
    public DateTime AtamaTarihi { get; set; } = DateTime.UtcNow;
    public DateTime? IadeTarihi { get; set; }
    public string? Not { get; set; }
}
