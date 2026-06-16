import { Component, inject, OnInit, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { DatePipe, DecimalPipe } from '@angular/common';
import { ApiService } from '../../../core/services/api.service';
import { VarlikDetay, VarlikNot, BakimKaydi, VarlikAtama, AgKaydi } from '../../../core/models/models';

@Component({
  selector: 'app-varlik-detay',
  imports: [RouterLink, FormsModule, DatePipe, DecimalPipe],
  template: `
    <div class="page">
      @if (yukleniyor()) {
        <div class="loading">Yükleniyor...</div>
      } @else if (varlik()) {
        <div class="page-header">
          <div>
            <h2>{{ varlik()!.ad }}</h2>
            <code>{{ varlik()!.envanterNo }}</code>
          </div>
          <div class="header-actions">
            <a [routerLink]="['/varliklar', varlik()!.id, 'duzenle']" class="btn-outline">Düzenle</a>
            <a routerLink="/varliklar" class="btn-ghost">← Geri</a>
          </div>
        </div>

        <div class="detail-grid">
          <div class="info-card">
            <h3>Genel Bilgiler</h3>
            <div class="info-row"><span>Ad</span><span>{{ varlik()!.ad }}</span></div>
            <div class="info-row"><span>Envanter No</span><code>{{ varlik()!.envanterNo }}</code></div>
            <div class="info-row"><span>Seri No</span><span>{{ varlik()!.seriNumarasi ?? '-' }}</span></div>
            <div class="info-row"><span>Model</span><span>{{ varlik()!.model ?? '-' }}</span></div>
            <div class="info-row"><span>Üretici</span><span>{{ varlik()!.uretici ?? '-' }}</span></div>
            <div class="info-row"><span>Barkod</span><span>{{ varlik()!.barkod ?? '-' }}</span></div>
          </div>
          <div class="info-card">
            <h3>Sınıflandırma</h3>
            <div class="info-row"><span>Kategori</span><span class="badge badge-blue">{{ varlik()!.kategoriAd }}</span></div>
            <div class="info-row"><span>Durum</span><span class="badge badge-gray">{{ varlik()!.durumAd }}</span></div>
            <div class="info-row"><span>Lokasyon</span><span>{{ varlik()!.lokasyonAd ?? '-' }}</span></div>
            <div class="info-row"><span>Departman</span><span>{{ varlik()!.departmanAd ?? '-' }}</span></div>
            <div class="info-row"><span>Tedarikçi</span><span>{{ varlik()!.tedarikciAd ?? '-' }}</span></div>
          </div>
          <div class="info-card">
            <h3>Finansal & Garanti</h3>
            <div class="info-row"><span>Satın Alma</span><span>{{ varlik()!.satinAlmaTarihi ? (varlik()!.satinAlmaTarihi | date:'dd.MM.yyyy') : '-' }}</span></div>
            <div class="info-row"><span>Maliyet</span><span>{{ varlik()!.satinAlmaMaliyeti != null ? (varlik()!.satinAlmaMaliyeti | number:'1.2-2') + ' ₺' : '-' }}</span></div>
            <div class="info-row"><span>Garanti Bitiş</span><span>{{ varlik()!.garantiBitis ? (varlik()!.garantiBitis | date:'dd.MM.yyyy') : '-' }}</span></div>
            <div class="info-row"><span>Eklenme</span><span>{{ varlik()!.olusturulmaTarihi | date:'dd.MM.yyyy HH:mm' }}</span></div>
          </div>
        </div>

        @if (varlik()!.aciklama) {
          <div class="info-card full-width">
            <h3>Açıklama</h3>
            <p>{{ varlik()!.aciklama }}</p>
          </div>
        }

        <!-- Sekmeler -->
        <div class="tabs">
          @for (tab of sekmeler; track tab.key) {
            <button class="tab" [class.active]="aktifSekme() === tab.key" (click)="aktifSekme.set(tab.key)">
              {{ tab.label }}
            </button>
          }
        </div>

        <!-- Notlar -->
        @if (aktifSekme() === 'notlar') {
          <div class="tab-content">
            <div class="sub-header">
              <h3>Notlar</h3>
            </div>
            <form class="inline-form" (ngSubmit)="notEkle()">
              <input [(ngModel)]="yeniNot.baslik" name="notBaslik" placeholder="Başlık" required />
              <input [(ngModel)]="yeniNot.icerik" name="notIcerik" placeholder="İçerik" required />
              <label><input type="checkbox" [(ngModel)]="yeniNot.onemli" name="notOnemli" /> Önemli</label>
              <button type="submit" class="btn-primary-sm">Ekle</button>
            </form>
            @for (n of notlar(); track n.id) {
              <div class="list-item" [class.important]="n.onemli">
                <div class="item-main">
                  <strong>{{ n.baslik }}</strong>
                  @if (n.onemli) { <span class="badge badge-red">Önemli</span> }
                  <p>{{ n.icerik }}</p>
                  <small>{{ n.olusturulmaTarihi | date:'dd.MM.yyyy HH:mm' }}</small>
                </div>
                <button class="btn-sm btn-danger" (click)="notSil(n.id)">Sil</button>
              </div>
            } @empty {
              <p class="empty-text">Not yok</p>
            }
          </div>
        }

        <!-- Bakım Kayıtları -->
        @if (aktifSekme() === 'bakim') {
          <div class="tab-content">
            <div class="sub-header"><h3>Bakım Kayıtları</h3></div>
            <form class="inline-form" (ngSubmit)="bakimEkle()">
              <input [(ngModel)]="yeniBakim.baslik" name="bakimBaslik" placeholder="Başlık" required />
              <input type="date" [(ngModel)]="yeniBakim.tarih" name="bakimTarih" required />
              <input type="number" [(ngModel)]="yeniBakim.maliyet" name="bakimMaliyet" placeholder="Maliyet ₺" />
              <input [(ngModel)]="yeniBakim.yapanKurum" name="bakimKurum" placeholder="Yapan kurum" />
              <button type="submit" class="btn-primary-sm">Ekle</button>
            </form>
            @for (b of bakimlar(); track b.id) {
              <div class="list-item">
                <div class="item-main">
                  <strong>{{ b.baslik }}</strong>
                  <span>{{ b.tarih | date:'dd.MM.yyyy' }}</span>
                  @if (b.maliyet) { <span class="badge badge-blue">{{ b.maliyet }} ₺</span> }
                  @if (b.yapanKurum) { <span>{{ b.yapanKurum }}</span> }
                </div>
                <button class="btn-sm btn-danger" (click)="bakimSil(b.id)">Sil</button>
              </div>
            } @empty {
              <p class="empty-text">Bakım kaydı yok</p>
            }
          </div>
        }

        <!-- Atamalar -->
        @if (aktifSekme() === 'atama') {
          <div class="tab-content">
            <div class="sub-header"><h3>Atamalar</h3></div>
            <form class="inline-form" (ngSubmit)="atamaEkle()">
              <input [(ngModel)]="yeniAtama.personelAdi" name="atamaPersonel" placeholder="Personel adı" required />
              <input [(ngModel)]="yeniAtama.eposta" name="atamaEposta" placeholder="E-posta" />
              <input type="date" [(ngModel)]="yeniAtama.atamaTarihi" name="atamaTarih" required />
              <button type="submit" class="btn-primary-sm">Ata</button>
            </form>
            @for (a of atamalar(); track a.id) {
              <div class="list-item">
                <div class="item-main">
                  <strong>{{ a.personelAdi }}</strong>
                  @if (a.eposta) { <span>{{ a.eposta }}</span> }
                  <span>{{ a.atamaTarihi | date:'dd.MM.yyyy' }}</span>
                  @if (!a.iadeTarihi) { <span class="badge badge-green">Aktif</span> }
                  @else { <span>İade: {{ a.iadeTarihi | date:'dd.MM.yyyy' }}</span> }
                </div>
                <button class="btn-sm btn-danger" (click)="atamaSil(a.id)">Sil</button>
              </div>
            } @empty {
              <p class="empty-text">Atama yok</p>
            }
          </div>
        }

        <!-- Ağ Bilgileri -->
        @if (aktifSekme() === 'ag') {
          <div class="tab-content">
            <div class="sub-header"><h3>Ağ Bilgileri</h3></div>
            <form class="inline-form" (ngSubmit)="agEkle()">
              <input [(ngModel)]="yeniAg.ipAdresi" name="agIp" placeholder="IP Adresi" />
              <input [(ngModel)]="yeniAg.macAdresi" name="agMac" placeholder="MAC Adresi" />
              <input [(ngModel)]="yeniAg.hostname" name="agHostname" placeholder="Hostname" />
              <button type="submit" class="btn-primary-sm">Ekle</button>
            </form>
            @for (ag of agKayitlari(); track ag.id) {
              <div class="list-item">
                <div class="item-main">
                  @if (ag.ipAdresi) { <span><b>IP:</b> {{ ag.ipAdresi }}</span> }
                  @if (ag.macAdresi) { <span><b>MAC:</b> {{ ag.macAdresi }}</span> }
                  @if (ag.hostname) { <span><b>Host:</b> {{ ag.hostname }}</span> }
                </div>
                <button class="btn-sm btn-danger" (click)="agSil(ag.id)">Sil</button>
              </div>
            } @empty {
              <p class="empty-text">Ağ kaydı yok</p>
            }
          </div>
        }
      }
    </div>
  `,
  styles: [`
    .page { padding: 32px; }
    .loading { text-align: center; color: #94a3b8; padding: 60px; }
    .page-header { display: flex; justify-content: space-between; align-items: flex-start; margin-bottom: 24px; }
    .page-header h2 { font-size: 28px; font-weight: 700; color: #1e293b; margin: 0 0 4px; }
    .header-actions { display: flex; gap: 10px; }
    .btn-outline { padding: 9px 18px; border: 1px solid #3b82f6; color: #3b82f6; border-radius: 8px; text-decoration: none; font-weight: 500; }
    .btn-ghost { padding: 9px 18px; border: 1px solid #d1d5db; color: #374151; border-radius: 8px; text-decoration: none; font-weight: 500; }
    code { font-size: 13px; background: #f1f5f9; padding: 2px 8px; border-radius: 4px; }
    .detail-grid { display: grid; grid-template-columns: repeat(auto-fit, minmax(280px, 1fr)); gap: 20px; margin-bottom: 20px; }
    .info-card { background: #fff; border-radius: 12px; padding: 24px; box-shadow: 0 1px 3px rgba(0,0,0,.08); }
    .info-card.full-width { margin-bottom: 20px; }
    .info-card h3 { font-size: 15px; font-weight: 600; color: #1e293b; margin: 0 0 16px; border-bottom: 1px solid #f1f5f9; padding-bottom: 8px; }
    .info-row { display: flex; justify-content: space-between; align-items: center; padding: 6px 0; border-bottom: 1px solid #f8fafc; font-size: 14px; }
    .info-row span:first-child { color: #64748b; }
    .info-row span:last-child { color: #1e293b; font-weight: 500; text-align: right; }
    .badge { padding: 3px 10px; border-radius: 9999px; font-size: 12px; font-weight: 500; }
    .badge-blue { background: #dbeafe; color: #1d4ed8; }
    .badge-gray { background: #f1f5f9; color: #475569; }
    .badge-red { background: #fef2f2; color: #dc2626; }
    .badge-green { background: #f0fdf4; color: #16a34a; }
    .tabs { display: flex; gap: 4px; margin: 28px 0 0; border-bottom: 1px solid #e2e8f0; }
    .tab { padding: 10px 20px; background: none; border: none; border-bottom: 2px solid transparent; cursor: pointer; font-size: 14px; font-weight: 500; color: #64748b; transition: all .15s; margin-bottom: -1px; }
    .tab.active { border-bottom-color: #3b82f6; color: #3b82f6; }
    .tab:hover { color: #1e293b; }
    .tab-content { background: #fff; border-radius: 0 0 12px 12px; padding: 24px; box-shadow: 0 1px 3px rgba(0,0,0,.08); }
    .sub-header { margin-bottom: 16px; }
    .sub-header h3 { font-size: 16px; font-weight: 600; color: #1e293b; margin: 0; }
    .inline-form { display: flex; gap: 10px; margin-bottom: 20px; flex-wrap: wrap; align-items: center; }
    .inline-form input { padding: 8px 12px; border: 1px solid #d1d5db; border-radius: 8px; font-size: 14px; outline: none; }
    .inline-form input:focus { border-color: #3b82f6; }
    .btn-primary-sm { padding: 8px 16px; background: #3b82f6; color: #fff; border: none; border-radius: 8px; cursor: pointer; font-weight: 600; white-space: nowrap; }
    .list-item { display: flex; justify-content: space-between; align-items: center; padding: 12px 0; border-bottom: 1px solid #f1f5f9; gap: 12px; }
    .list-item.important { border-left: 3px solid #ef4444; padding-left: 10px; }
    .item-main { display: flex; flex-wrap: wrap; gap: 8px; align-items: center; flex: 1; font-size: 14px; }
    .item-main strong { font-weight: 600; color: #1e293b; }
    .item-main p { width: 100%; margin: 2px 0 0; color: #475569; }
    .item-main small { color: #94a3b8; font-size: 12px; }
    .btn-sm { padding: 5px 10px; border-radius: 6px; font-size: 12px; cursor: pointer; border: none; font-weight: 500; }
    .btn-danger { background: #fef2f2; color: #dc2626; border: 1px solid #fecaca; }
    .empty-text { color: #94a3b8; font-size: 14px; text-align: center; padding: 24px; }
  `]
})
export class VarlikDetayComponent implements OnInit {
  private api = inject(ApiService);
  private route = inject(ActivatedRoute);
  varlik = signal<VarlikDetay | null>(null);
  notlar = signal<VarlikNot[]>([]);
  bakimlar = signal<BakimKaydi[]>([]);
  atamalar = signal<VarlikAtama[]>([]);
  agKayitlari = signal<AgKaydi[]>([]);
  yukleniyor = signal(true);
  aktifSekme = signal('notlar');
  sekmeler = [
    { key: 'notlar', label: '📝 Notlar' },
    { key: 'bakim', label: '🔧 Bakım' },
    { key: 'atama', label: '👤 Atama' },
    { key: 'ag', label: '🌐 Ağ' }
  ];
  yeniNot = { baslik: '', icerik: '', onemli: false };
  yeniBakim: any = { baslik: '', tarih: new Date().toISOString().slice(0, 10) };
  yeniAtama: any = { personelAdi: '', atamaTarihi: new Date().toISOString().slice(0, 10) };
  yeniAg: any = {};

  ngOnInit() {
    const id = this.route.snapshot.paramMap.get('id')!;
    this.api.varlikGetir(id).subscribe(v => { this.varlik.set(v); this.yukleniyor.set(false); });
    this.api.varlikNotlarGetir(id).subscribe(d => this.notlar.set(d));
    this.api.bakimKayitlariGetir(id).subscribe(d => this.bakimlar.set(d));
    this.api.atamalariGetir(id).subscribe(d => this.atamalar.set(d));
    this.api.agKayitlariGetir(id).subscribe(d => this.agKayitlari.set(d));
  }

  notEkle() {
    const id = this.varlik()!.id;
    this.api.varlikNotOlustur(id, this.yeniNot).subscribe(n => {
      this.notlar.update(l => [n, ...l]);
      this.yeniNot = { baslik: '', icerik: '', onemli: false };
    });
  }
  notSil(notId: string) { this.api.varlikNotSil(this.varlik()!.id, notId).subscribe(() => this.notlar.update(l => l.filter(n => n.id !== notId))); }

  bakimEkle() {
    const id = this.varlik()!.id;
    this.api.bakimKaydiOlustur(id, this.yeniBakim).subscribe(b => {
      this.bakimlar.update(l => [b, ...l]);
      this.yeniBakim = { baslik: '', tarih: new Date().toISOString().slice(0, 10) };
    });
  }
  bakimSil(bakimId: string) { this.api.bakimKaydiSil(this.varlik()!.id, bakimId).subscribe(() => this.bakimlar.update(l => l.filter(b => b.id !== bakimId))); }

  atamaEkle() {
    const id = this.varlik()!.id;
    this.api.atamaOlustur(id, this.yeniAtama).subscribe(a => {
      this.atamalar.update(l => [a, ...l]);
      this.yeniAtama = { personelAdi: '', atamaTarihi: new Date().toISOString().slice(0, 10) };
    });
  }
  atamaSil(atamaId: string) { this.api.atamaSil(this.varlik()!.id, atamaId).subscribe(() => this.atamalar.update(l => l.filter(a => a.id !== atamaId))); }

  agEkle() {
    const id = this.varlik()!.id;
    this.api.agKaydiOlustur(id, this.yeniAg).subscribe(a => {
      this.agKayitlari.update(l => [...l, a]);
      this.yeniAg = {};
    });
  }
  agSil(agId: string) { this.api.agKaydiSil(this.varlik()!.id, agId).subscribe(() => this.agKayitlari.update(l => l.filter(a => a.id !== agId))); }
}
