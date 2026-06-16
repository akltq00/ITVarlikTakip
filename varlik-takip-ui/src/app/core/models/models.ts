export interface SayfalamaSonucu<T> {
  oge: T[];
  toplam: number;
  sayfa: number;
  sayfaBoyutu: number;
}

export interface VarlikListeOgesi {
  id: string;
  ad: string;
  envanterNo: string;
  kategoriAd: string;
  durumAd: string;
  lokasyonAd?: string;
  departmanAd?: string;
  olusturulmaTarihi: string;
}

export interface VarlikDetay {
  id: string;
  ad: string;
  envanterNo: string;
  seriNumarasi?: string;
  model?: string;
  uretici?: string;
  satinAlmaTarihi?: string;
  satinAlmaMaliyeti?: number;
  garantiBitis?: string;
  aciklama?: string;
  barkod?: string;
  kategoriId: string;
  kategoriAd: string;
  durumId: string;
  durumAd: string;
  lokasyonId?: string;
  lokasyonAd?: string;
  departmanId?: string;
  departmanAd?: string;
  tedarikciId?: string;
  tedarikciAd?: string;
  olusturulmaTarihi: string;
  guncellenmeTarihi?: string;
}

export interface VarlikForm {
  ad: string;
  envanterNo: string;
  seriNumarasi?: string;
  model?: string;
  uretici?: string;
  satinAlmaTarihi?: string;
  satinAlmaMaliyeti?: number;
  garantiBitis?: string;
  aciklama?: string;
  barkod?: string;
  kategoriId: string;
  durumId: string;
  lokasyonId?: string;
  departmanId?: string;
  tedarikciId?: string;
}

export interface Kategori {
  id: string;
  ad: string;
  tip: number;
  resim?: string;
  olusturulmaTarihi: string;
}

export interface Durum {
  id: string;
  ad: string;
  tip: number;
  renk?: string;
  notlar?: string;
  olusturulmaTarihi: string;
}

export interface Tedarikci {
  id: string;
  ad: string;
  yetkiliKisi?: string;
  eposta?: string;
  telefon?: string;
  adres?: string;
  webSitesi?: string;
  olusturulmaTarihi: string;
}

export interface Lokasyon {
  id: string;
  ad: string;
  adres?: string;
  sehir?: string;
  ulke?: string;
  ustLokasyonId?: string;
  olusturulmaTarihi: string;
}

export interface Departman {
  id: string;
  ad: string;
  kod?: string;
  ustDepartmanId?: string;
  olusturulmaTarihi: string;
}

export interface VarlikNot {
  id: string;
  varlikId: string;
  baslik: string;
  icerik: string;
  onemli: boolean;
  olusturulmaTarihi: string;
}

export interface BakimKaydi {
  id: string;
  varlikId: string;
  baslik: string;
  aciklama?: string;
  tarih: string;
  maliyet?: number;
  sonrakiBakimTarihi?: string;
  yapanKurum?: string;
  olusturulmaTarihi: string;
}

export interface VarlikAtama {
  id: string;
  varlikId: string;
  personelAdi: string;
  eposta?: string;
  atamaTarihi: string;
  iadeTarihi?: string;
  not?: string;
  olusturulmaTarihi: string;
}

export interface Lisans {
  id: string;
  ad: string;
  lisansAnahtari?: string;
  koltukSayisi?: number;
  baslangic?: string;
  bitis?: string;
  uretici?: string;
  varlikId?: string;
  olusturulmaTarihi: string;
}

export interface AgKaydi {
  id: string;
  varlikId: string;
  ipAdresi?: string;
  macAdresi?: string;
  hostname?: string;
  agNotu?: string;
  olusturulmaTarihi: string;
}

export interface OzetPanel {
  toplamVarlik: number;
  aktifAtama: number;
  yaklasanGaranti30Gun: number;
  yaklasanLisans30Gun: number;
  kategoriBazinda: AdetGrup[];
  durumBazinda: AdetGrup[];
}

export interface AdetGrup {
  ad: string;
  adet: number;
}

export interface GirisIstegi {
  eposta: string;
  sifre: string;
}

export interface GirisYaniti {
  erisimJetonu: string;
  sonKullanma: string;
  eposta: string;
  roller: string[];
}
