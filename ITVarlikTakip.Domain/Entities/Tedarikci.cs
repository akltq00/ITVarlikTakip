using ITVarlikTakip.Domain.Common;

namespace ITVarlikTakip.Domain.Entities;

public class Tedarikci : BaseEntity
{
    public string Ad { get; set; } = string.Empty;
    public string? YetkiliKisi { get; set; }
    public string? Eposta { get; set; }
    public string? Telefon { get; set; }
    public string? Adres { get; set; }
    public string? WebSitesi { get; set; }
    public ICollection<Varlik> Varliklar { get; set; } = new List<Varlik>();
}
