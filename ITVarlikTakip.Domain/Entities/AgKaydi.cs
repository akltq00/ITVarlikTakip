using ITVarlikTakip.Domain.Common;

namespace ITVarlikTakip.Domain.Entities;

public class AgKaydi : BaseEntity
{
    public Guid VarlikId { get; set; }
    public Varlik Varlik { get; set; } = null!;
    public string? IpAdresi { get; set; }
    public string? MacAdresi { get; set; }
    public string? Hostname { get; set; }
    public string? AgNotu { get; set; }
}
