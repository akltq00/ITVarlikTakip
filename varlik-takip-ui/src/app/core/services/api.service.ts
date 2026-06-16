import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { environment } from '../../../environments/environment';
import {
  AgKaydi, BakimKaydi, Departman, Durum, Kategori, Lisans,
  Lokasyon, OzetPanel, SayfalamaSonucu, Tedarikci,
  VarlikAtama, VarlikDetay, VarlikForm, VarlikListeOgesi, VarlikNot
} from '../models/models';

@Injectable({ providedIn: 'root' })
export class ApiService {
  private http = inject(HttpClient);
  private base = environment.apiUrl;

  // Varlıklar
  varliklarListele(params: Record<string, any> = {}) {
    let p = new HttpParams();
    Object.entries(params).forEach(([k, v]) => { if (v != null && v !== '') p = p.set(k, String(v)); });
    return this.http.get<SayfalamaSonucu<VarlikListeOgesi>>(`${this.base}/varliklar`, { params: p });
  }
  varlikGetir(id: string) { return this.http.get<VarlikDetay>(`${this.base}/varliklar/${id}`); }
  varlikOlustur(dto: VarlikForm) { return this.http.post<VarlikDetay>(`${this.base}/varliklar`, dto); }
  varlikGuncelle(id: string, dto: VarlikForm) { return this.http.put<VarlikDetay>(`${this.base}/varliklar/${id}`, dto); }
  varlikSil(id: string) { return this.http.delete(`${this.base}/varliklar/${id}`); }

  // Kategoriler
  kategorilerGetir() { return this.http.get<Kategori[]>(`${this.base}/kategoriler`); }
  kategoriOlustur(dto: any) { return this.http.post<Kategori>(`${this.base}/kategoriler`, dto); }
  kategoriGuncelle(id: string, dto: any) { return this.http.put<Kategori>(`${this.base}/kategoriler/${id}`, dto); }
  kategoriSil(id: string) { return this.http.delete(`${this.base}/kategoriler/${id}`); }

  // Durumlar
  durumlarGetir() { return this.http.get<Durum[]>(`${this.base}/durumlar`); }
  durumOlustur(dto: any) { return this.http.post<Durum>(`${this.base}/durumlar`, dto); }
  durumGuncelle(id: string, dto: any) { return this.http.put<Durum>(`${this.base}/durumlar/${id}`, dto); }
  durumSil(id: string) { return this.http.delete(`${this.base}/durumlar/${id}`); }

  // Tedarikciler
  tedarikcilerGetir() { return this.http.get<Tedarikci[]>(`${this.base}/tedarikciler`); }
  tedarikciOlustur(dto: any) { return this.http.post<Tedarikci>(`${this.base}/tedarikciler`, dto); }
  tedarikciGuncelle(id: string, dto: any) { return this.http.put<Tedarikci>(`${this.base}/tedarikciler/${id}`, dto); }
  tedarikciSil(id: string) { return this.http.delete(`${this.base}/tedarikciler/${id}`); }

  // Lokasyonlar
  lokasyonlarGetir() { return this.http.get<Lokasyon[]>(`${this.base}/lokasyonlar`); }
  lokasyonOlustur(dto: any) { return this.http.post<Lokasyon>(`${this.base}/lokasyonlar`, dto); }
  lokasyonGuncelle(id: string, dto: any) { return this.http.put<Lokasyon>(`${this.base}/lokasyonlar/${id}`, dto); }
  lokasyonSil(id: string) { return this.http.delete(`${this.base}/lokasyonlar/${id}`); }

  // Departmanlar
  departmanlarGetir() { return this.http.get<Departman[]>(`${this.base}/departmanlar`); }
  departmanOlustur(dto: any) { return this.http.post<Departman>(`${this.base}/departmanlar`, dto); }
  departmanGuncelle(id: string, dto: any) { return this.http.put<Departman>(`${this.base}/departmanlar/${id}`, dto); }
  departmanSil(id: string) { return this.http.delete(`${this.base}/departmanlar/${id}`); }

  // Notlar
  varlikNotlarGetir(varlikId: string) { return this.http.get<VarlikNot[]>(`${this.base}/varliklar/${varlikId}/notlar`); }
  varlikNotOlustur(varlikId: string, dto: any) { return this.http.post<VarlikNot>(`${this.base}/varliklar/${varlikId}/notlar`, dto); }
  varlikNotGuncelle(varlikId: string, id: string, dto: any) { return this.http.put<VarlikNot>(`${this.base}/varliklar/${varlikId}/notlar/${id}`, dto); }
  varlikNotSil(varlikId: string, id: string) { return this.http.delete(`${this.base}/varliklar/${varlikId}/notlar/${id}`); }

  // Bakım Kayıtları
  bakimKayitlariGetir(varlikId: string) { return this.http.get<BakimKaydi[]>(`${this.base}/varliklar/${varlikId}/bakim-kayitlari`); }
  bakimKaydiOlustur(varlikId: string, dto: any) { return this.http.post<BakimKaydi>(`${this.base}/varliklar/${varlikId}/bakim-kayitlari`, dto); }
  bakimKaydiGuncelle(varlikId: string, id: string, dto: any) { return this.http.put<BakimKaydi>(`${this.base}/varliklar/${varlikId}/bakim-kayitlari/${id}`, dto); }
  bakimKaydiSil(varlikId: string, id: string) { return this.http.delete(`${this.base}/varliklar/${varlikId}/bakim-kayitlari/${id}`); }

  // Atamalar
  atamalariGetir(varlikId: string) { return this.http.get<VarlikAtama[]>(`${this.base}/varliklar/${varlikId}/atamalar`); }
  atamaOlustur(varlikId: string, dto: any) { return this.http.post<VarlikAtama>(`${this.base}/varliklar/${varlikId}/atamalar`, dto); }
  atamaGuncelle(varlikId: string, id: string, dto: any) { return this.http.put<VarlikAtama>(`${this.base}/varliklar/${varlikId}/atamalar/${id}`, dto); }
  atamaSil(varlikId: string, id: string) { return this.http.delete(`${this.base}/varliklar/${varlikId}/atamalar/${id}`); }

  // Lisanslar
  lisanslarGetir() { return this.http.get<Lisans[]>(`${this.base}/lisanslar`); }
  varlikLisanslariGetir(varlikId: string) { return this.http.get<Lisans[]>(`${this.base}/lisanslar/varlik/${varlikId}`); }
  lisansOlustur(dto: any) { return this.http.post<Lisans>(`${this.base}/lisanslar`, dto); }
  lisansGuncelle(id: string, dto: any) { return this.http.put<Lisans>(`${this.base}/lisanslar/${id}`, dto); }
  lisansSil(id: string) { return this.http.delete(`${this.base}/lisanslar/${id}`); }

  // Ağ Kayıtları
  agKayitlariGetir(varlikId: string) { return this.http.get<AgKaydi[]>(`${this.base}/varliklar/${varlikId}/ag-kayitlari`); }
  agKaydiOlustur(varlikId: string, dto: any) { return this.http.post<AgKaydi>(`${this.base}/varliklar/${varlikId}/ag-kayitlari`, dto); }
  agKaydiGuncelle(varlikId: string, id: string, dto: any) { return this.http.put<AgKaydi>(`${this.base}/varliklar/${varlikId}/ag-kayitlari/${id}`, dto); }
  agKaydiSil(varlikId: string, id: string) { return this.http.delete(`${this.base}/varliklar/${varlikId}/ag-kayitlari/${id}`); }

  // Raporlar
  ozetPanel() { return this.http.get<OzetPanel>(`${this.base}/raporlar/ozet-panel`); }
}
