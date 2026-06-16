using ITVarlikTakip.Domain.Common;

namespace ITVarlikTakip.Domain.Entities;

public class Varlik : BaseEntity
{
    public string Ad { get; set; } = string.Empty;
    public string EnvanterNo { get; set; } = string.Empty;
    public string? SeriNumarasi { get; set; }
    public string? Model { get; set; }
    public string? Uretici { get; set; }
    public DateTime? SatinAlmaTarihi { get; set; }
    public decimal? SatinAlmaMaliyeti { get; set; }
    public DateTime? GarantiBitis { get; set; }
    public string? Aciklama { get; set; }
    public string? Barkod { get; set; }

    public Guid KategoriId { get; set; }
    public Kategori Kategori { get; set; } = null!;
    public Guid DurumId { get; set; }
    public Durum Durum { get; set; } = null!;
    public Guid? LokasyonId { get; set; }
    public Lokasyon? Lokasyon { get; set; }
    public Guid? DepartmanId { get; set; }
    public Departman? Departman { get; set; }
    public Guid? TedarikciId { get; set; }
    public Tedarikci? Tedarikci { get; set; }

    public ICollection<VarlikNot> Notlar { get; set; } = new List<VarlikNot>();
    public ICollection<BakimKaydi> BakimKayitlari { get; set; } = new List<BakimKaydi>();
    public ICollection<VarlikAtama> Atamalar { get; set; } = new List<VarlikAtama>();
    public ICollection<VarlikOzelAlan> OzelAlanlar { get; set; } = new List<VarlikOzelAlan>();
    public ICollection<Lisans> Lisanslar { get; set; } = new List<Lisans>();
    public ICollection<AgKaydi> AgKayitlari { get; set; } = new List<AgKaydi>();
}
