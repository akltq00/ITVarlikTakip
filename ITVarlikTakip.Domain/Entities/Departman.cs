using ITVarlikTakip.Domain.Common;

namespace ITVarlikTakip.Domain.Entities;

public class Departman : BaseEntity
{
    public string Ad { get; set; } = string.Empty;
    public string? Kod { get; set; }
    public Guid? UstDepartmanId { get; set; }
    public Departman? UstDepartman { get; set; }
    public ICollection<Departman> AltDepartmanlar { get; set; } = new List<Departman>();
    public ICollection<Varlik> Varliklar { get; set; } = new List<Varlik>();
}
