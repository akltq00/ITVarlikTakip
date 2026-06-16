import { Component, inject, OnInit, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { DatePipe } from '@angular/common';
import { ApiService } from '../../../core/services/api.service';
import { Kategori, Durum, Lokasyon, Departman, VarlikListeOgesi } from '../../../core/models/models';

@Component({
  selector: 'app-varlik-liste',
  imports: [FormsModule, RouterLink, DatePipe],
  template: `
    <div class="page">
      <div class="page-header">
        <div>
          <h2>Varlıklar</h2>
          <span class="subtitle">{{ toplam() }} varlık</span>
        </div>
        <a routerLink="/varliklar/yeni" class="btn-primary">+ Yeni Varlık</a>
      </div>

      <div class="filter-bar">
        <input class="search-input" [(ngModel)]="arama" (ngModelChange)="aramaYap()" placeholder="Ara (ad, envanter no, seri no)..." />
        <select [(ngModel)]="seciliKategori" (ngModelChange)="filtrele()">
          <option value="">Tüm Kategoriler</option>
          @for (k of kategoriler(); track k.id) { <option [value]="k.id">{{ k.ad }}</option> }
        </select>
        <select [(ngModel)]="seciliDurum" (ngModelChange)="filtrele()">
          <option value="">Tüm Durumlar</option>
          @for (d of durumlar(); track d.id) { <option [value]="d.id">{{ d.ad }}</option> }
        </select>
        <select [(ngModel)]="seciliLokasyon" (ngModelChange)="filtrele()">
          <option value="">Tüm Lokasyonlar</option>
          @for (l of lokasyonlar(); track l.id) { <option [value]="l.id">{{ l.ad }}</option> }
        </select>
      </div>

      <div class="table-wrap">
        @if (yukleniyor()) {
          <div class="loading">Yükleniyor...</div>
        } @else {
          <table class="data-table">
            <thead>
              <tr>
                <th>Envanter No</th>
                <th>Ad</th>
                <th>Kategori</th>
                <th>Durum</th>
                <th>Lokasyon</th>
                <th>Departman</th>
                <th>Tarih</th>
                <th>İşlem</th>
              </tr>
            </thead>
            <tbody>
              @for (v of varliklar(); track v.id) {
                <tr>
                  <td><code>{{ v.envanterNo }}</code></td>
                  <td><a [routerLink]="['/varliklar', v.id]" class="link">{{ v.ad }}</a></td>
                  <td><span class="badge badge-blue">{{ v.kategoriAd }}</span></td>
                  <td><span class="badge badge-gray">{{ v.durumAd }}</span></td>
                  <td>{{ v.lokasyonAd ?? '-' }}</td>
                  <td>{{ v.departmanAd ?? '-' }}</td>
                  <td>{{ v.olusturulmaTarihi | date:'dd.MM.yyyy' }}</td>
                  <td class="actions">
                    <a [routerLink]="['/varliklar', v.id]" class="btn-sm btn-ghost">Detay</a>
                    <a [routerLink]="['/varliklar', v.id, 'duzenle']" class="btn-sm btn-outline">Düzenle</a>
                    <button class="btn-sm btn-danger" (click)="sil(v.id, v.ad)">Sil</button>
                  </td>
                </tr>
              } @empty {
                <tr><td colspan="8" class="empty">Kayıt bulunamadı</td></tr>
              }
            </tbody>
          </table>
          <div class="pagination">
            <button [disabled]="sayfa() === 1" (click)="sayfa.set(sayfa()-1); yukle()">‹ Önceki</button>
            <span>Sayfa {{ sayfa() }} / {{ sonSayfa() }}</span>
            <button [disabled]="sayfa() >= sonSayfa()" (click)="sayfa.set(sayfa()+1); yukle()">Sonraki ›</button>
          </div>
        }
      </div>
    </div>
  `,
  styles: [`
    .page { padding: 32px; }
    .page-header { display: flex; justify-content: space-between; align-items: flex-start; margin-bottom: 24px; }
    .page-header h2 { font-size: 28px; font-weight: 700; color: #1e293b; margin: 0; }
    .subtitle { color: #64748b; font-size: 14px; }
    .btn-primary { padding: 10px 20px; background: #3b82f6; color: #fff; border-radius: 8px; text-decoration: none; font-weight: 600; }
    .filter-bar { display: flex; gap: 12px; margin-bottom: 20px; flex-wrap: wrap; }
    .search-input { flex: 1; min-width: 220px; padding: 9px 14px; border: 1px solid #d1d5db; border-radius: 8px; font-size: 14px; outline: none; }
    .search-input:focus { border-color: #3b82f6; }
    select { padding: 9px 14px; border: 1px solid #d1d5db; border-radius: 8px; font-size: 14px; outline: none; cursor: pointer; background: #fff; }
    .table-wrap { background: #fff; border-radius: 12px; box-shadow: 0 1px 3px rgba(0,0,0,.08); overflow: hidden; }
    .loading, .empty { padding: 40px; text-align: center; color: #94a3b8; }
    .data-table { width: 100%; border-collapse: collapse; }
    .data-table th { background: #f8fafc; padding: 12px 16px; text-align: left; font-size: 13px; font-weight: 600; color: #64748b; border-bottom: 1px solid #e2e8f0; }
    .data-table td { padding: 12px 16px; border-bottom: 1px solid #f1f5f9; font-size: 14px; color: #374151; }
    .data-table tr:last-child td { border-bottom: none; }
    .data-table tr:hover td { background: #f8fafc; }
    code { font-family: monospace; font-size: 12px; background: #f1f5f9; padding: 2px 6px; border-radius: 4px; }
    .link { color: #3b82f6; text-decoration: none; font-weight: 500; }
    .badge { padding: 3px 10px; border-radius: 9999px; font-size: 12px; font-weight: 500; }
    .badge-blue { background: #dbeafe; color: #1d4ed8; }
    .badge-gray { background: #f1f5f9; color: #475569; }
    .actions { display: flex; gap: 6px; }
    .btn-sm { padding: 5px 10px; border-radius: 6px; font-size: 12px; cursor: pointer; text-decoration: none; border: none; font-weight: 500; }
    .btn-ghost { background: #f8fafc; color: #374151; border: 1px solid #e2e8f0; }
    .btn-outline { background: transparent; color: #3b82f6; border: 1px solid #3b82f6; }
    .btn-danger { background: #fef2f2; color: #dc2626; border: 1px solid #fecaca; }
    .pagination { display: flex; align-items: center; gap: 16px; padding: 16px; justify-content: center; border-top: 1px solid #f1f5f9; }
    .pagination button { padding: 6px 16px; border: 1px solid #e2e8f0; border-radius: 6px; cursor: pointer; background: #fff; }
    .pagination button:disabled { opacity: .4; cursor: not-allowed; }
    .pagination span { font-size: 14px; color: #64748b; }
  `]
})
export class VarlikListeComponent implements OnInit {
  private api = inject(ApiService);
  varliklar = signal<VarlikListeOgesi[]>([]);
  kategoriler = signal<Kategori[]>([]);
  durumlar = signal<Durum[]>([]);
  lokasyonlar = signal<Lokasyon[]>([]);
  toplam = signal(0);
  sayfa = signal(1);
  sonSayfa = signal(1);
  yukleniyor = signal(true);
  arama = '';
  aramaTimeout: any;
  seciliKategori = '';
  seciliDurum = '';
  seciliLokasyon = '';

  ngOnInit() {
    this.api.kategorilerGetir().subscribe(d => this.kategoriler.set(d));
    this.api.durumlarGetir().subscribe(d => this.durumlar.set(d));
    this.api.lokasyonlarGetir().subscribe(d => this.lokasyonlar.set(d));
    this.yukle();
  }

  yukle() {
    this.yukleniyor.set(true);
    this.api.varliklarListele({
      arama: this.arama,
      kategoriId: this.seciliKategori,
      durumId: this.seciliDurum,
      lokasyonId: this.seciliLokasyon,
      sayfa: this.sayfa(),
      sayfaBoyutu: 20
    }).subscribe(d => {
      this.varliklar.set(d.oge);
      this.toplam.set(d.toplam);
      this.sonSayfa.set(Math.max(1, Math.ceil(d.toplam / d.sayfaBoyutu)));
      this.yukleniyor.set(false);
    });
  }

  aramaYap() {
    clearTimeout(this.aramaTimeout);
    this.aramaTimeout = setTimeout(() => { this.sayfa.set(1); this.yukle(); }, 400);
  }

  filtrele() { this.sayfa.set(1); this.yukle(); }

  sil(id: string, ad: string) {
    if (!confirm(`"${ad}" varlığını silmek istediğinize emin misiniz?`)) return;
    this.api.varlikSil(id).subscribe(() => this.yukle());
  }
}
