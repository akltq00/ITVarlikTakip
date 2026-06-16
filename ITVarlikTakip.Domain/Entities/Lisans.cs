using ITVarlikTakip.Domain.Common;

namespace ITVarlikTakip.Domain.Entities;

public class Lisans : BaseEntity
{
    public string Ad { get; set; } = string.Empty;
    public string? LisansAnahtari { get; set; }
    public int? KoltukSayisi { get; set; }
    public DateTime? Baslangic { get; set; }
    public DateTime? Bitis { get; set; }
    public string? Uretici { get; set; }
    public Guid? VarlikId { get; set; }
    public Varlik? Varlik { get; set; }
}
