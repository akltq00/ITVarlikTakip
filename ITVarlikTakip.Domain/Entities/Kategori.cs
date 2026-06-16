using ITVarlikTakip.Domain.Common;
using ITVarlikTakip.Domain.Enums;

namespace ITVarlikTakip.Domain.Entities;

public class Kategori : BaseEntity
{
    public string Ad { get; set; } = string.Empty;
    public KategoriTipi Tip { get; set; }
    public string? Resim { get; set; }
    public ICollection<Varlik> Varliklar { get; set; } = new List<Varlik>();
}
