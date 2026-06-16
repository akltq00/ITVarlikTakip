using ITVarlikTakip.Domain.Common;

namespace ITVarlikTakip.Domain.Entities;

public class Lokasyon : BaseEntity
{
    public string Ad { get; set; } = string.Empty;
    public string? Adres { get; set; }
    public string? Sehir { get; set; }
    public string? Ulke { get; set; }
    public Guid? UstLokasyonId { get; set; }
    public Lokasyon? UstLokasyon { get; set; }
    public ICollection<Lokasyon> AltLokasyonlar { get; set; } = new List<Lokasyon>();
    public ICollection<Varlik> Varliklar { get; set; } = new List<Varlik>();
}
