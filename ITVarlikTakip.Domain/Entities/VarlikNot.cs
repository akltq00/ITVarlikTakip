using ITVarlikTakip.Domain.Common;

namespace ITVarlikTakip.Domain.Entities;

public class VarlikNot : BaseEntity
{
    public Guid VarlikId { get; set; }
    public Varlik Varlik { get; set; } = null!;
    public string Baslik { get; set; } = string.Empty;
    public string Icerik { get; set; } = string.Empty;
    public bool Onemli { get; set; }
}
