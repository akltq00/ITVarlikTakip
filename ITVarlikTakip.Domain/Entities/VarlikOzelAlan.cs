using ITVarlikTakip.Domain.Common;

namespace ITVarlikTakip.Domain.Entities;

public class VarlikOzelAlan : BaseEntity
{
    public Guid VarlikId { get; set; }
    public Varlik Varlik { get; set; } = null!;
    public string Anahtar { get; set; } = string.Empty;
    public string Deger { get; set; } = string.Empty;
}
