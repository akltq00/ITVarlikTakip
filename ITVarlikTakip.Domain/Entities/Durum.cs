using ITVarlikTakip.Domain.Common;
using ITVarlikTakip.Domain.Enums;

namespace ITVarlikTakip.Domain.Entities;

public class Durum : BaseEntity
{
    public string Ad { get; set; } = string.Empty;
    public DurumTipi Tip { get; set; }
    public string? Renk { get; set; }
    public string? Notlar { get; set; }
    public ICollection<Varlik> Varliklar { get; set; } = new List<Varlik>();
}
