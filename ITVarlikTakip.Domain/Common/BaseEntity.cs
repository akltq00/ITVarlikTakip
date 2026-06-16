namespace ITVarlikTakip.Domain.Common;

public abstract class BaseEntity
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTime OlusturulmaTarihi { get; set; } = DateTime.UtcNow;
    public string? OlusturanKullanici { get; set; }
    public DateTime? GuncellenmeTarihi { get; set; }
    public string? GuncelleyenKullanici { get; set; }
    public bool SilindiMi { get; set; } = false;
}
