import { Component, inject, OnInit, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { ApiService } from '../../../core/services/api.service';
import { Kategori, Departman, Durum, Lokasyon, Tedarikci, VarlikForm } from '../../../core/models/models';

@Component({
  selector: 'app-varlik-form',
  imports: [FormsModule, RouterLink],
  template: `
    <div class="page">
      <div class="page-header">
        <div>
          <h2>{{ duzenleme() ? 'Varlığı Düzenle' : 'Yeni Varlık Ekle' }}</h2>
        </div>
        <a routerLink="/varliklar" class="btn-outline">← Geri</a>
      </div>
      <div class="form-card">
        <form (ngSubmit)="kaydet()">
          <div class="form-grid">
            <div class="form-group">
              <label>Ad *</label>
              <input [(ngModel)]="form.ad" name="ad" required placeholder="Varlık adı" />
            </div>
            <div class="form-group">
              <label>Envanter No *</label>
              <input [(ngModel)]="form.envanterNo" name="envanterNo" required placeholder="INV-0001" />
            </div>
            <div class="form-group">
              <label>Seri Numarası</label>
              <input [(ngModel)]="form.seriNumarasi" name="seriNumarasi" placeholder="SN-XXXX" />
            </div>
            <div class="form-group">
              <label>Model</label>
              <input [(ngModel)]="form.model" name="model" placeholder="Model adı" />
            </div>
            <div class="form-group">
              <label>Üretici</label>
              <input [(ngModel)]="form.uretici" name="uretici" placeholder="Dell, HP, Apple..." />
            </div>
            <div class="form-group">
              <label>Barkod</label>
              <input [(ngModel)]="form.barkod" name="barkod" placeholder="Barkod" />
            </div>
            <div class="form-group">
              <label>Kategori *</label>
              <select [(ngModel)]="form.kategoriId" name="kategoriId" required>
                <option value="">Seçiniz</option>
                @for (k of kategoriler(); track k.id) { <option [value]="k.id">{{ k.ad }}</option> }
              </select>
            </div>
            <div class="form-group">
              <label>Durum *</label>
              <select [(ngModel)]="form.durumId" name="durumId" required>
                <option value="">Seçiniz</option>
                @for (d of durumlar(); track d.id) { <option [value]="d.id">{{ d.ad }}</option> }
              </select>
            </div>
            <div class="form-group">
              <label>Lokasyon</label>
              <select [(ngModel)]="form.lokasyonId" name="lokasyonId">
                <option value="">Seçiniz</option>
                @for (l of lokasyonlar(); track l.id) { <option [value]="l.id">{{ l.ad }}</option> }
              </select>
            </div>
            <div class="form-group">
              <label>Departman</label>
              <select [(ngModel)]="form.departmanId" name="departmanId">
                <option value="">Seçiniz</option>
                @for (d of departmanlar(); track d.id) { <option [value]="d.id">{{ d.ad }}</option> }
              </select>
            </div>
            <div class="form-group">
              <label>Tedarikçi</label>
              <select [(ngModel)]="form.tedarikciId" name="tedarikciId">
                <option value="">Seçiniz</option>
                @for (t of tedarikciler(); track t.id) { <option [value]="t.id">{{ t.ad }}</option> }
              </select>
            </div>
            <div class="form-group">
              <label>Satın Alma Tarihi</label>
              <input type="date" [(ngModel)]="form.satinAlmaTarihi" name="satinAlmaTarihi" />
            </div>
            <div class="form-group">
              <label>Satın Alma Maliyeti</label>
              <input type="number" [(ngModel)]="form.satinAlmaMaliyeti" name="satinAlmaMaliyeti" placeholder="0.00" />
            </div>
            <div class="form-group">
              <label>Garanti Bitiş</label>
              <input type="date" [(ngModel)]="form.garantiBitis" name="garantiBitis" />
            </div>
            <div class="form-group full">
              <label>Açıklama</label>
              <textarea [(ngModel)]="form.aciklama" name="aciklama" rows="3" placeholder="Notlar..."></textarea>
            </div>
          </div>
          @if (hata()) {
            <div class="alert-error">{{ hata() }}</div>
          }
          <div class="form-actions">
            <a routerLink="/varliklar" class="btn-ghost">İptal</a>
            <button type="submit" class="btn-primary" [disabled]="yukleniyor()">
              {{ yukleniyor() ? 'Kaydediliyor...' : (duzenleme() ? 'Güncelle' : 'Kaydet') }}
            </button>
          </div>
        </form>
      </div>
    </div>
  `,
  styles: [`
    .page { padding: 32px; }
    .page-header { display: flex; justify-content: space-between; align-items: flex-start; margin-bottom: 24px; }
    .page-header h2 { font-size: 28px; font-weight: 700; color: #1e293b; margin: 0; }
    .btn-outline { padding: 9px 18px; border: 1px solid #d1d5db; border-radius: 8px; text-decoration: none; color: #374151; font-weight: 500; }
    .form-card { background: #fff; border-radius: 12px; padding: 32px; box-shadow: 0 1px 3px rgba(0,0,0,.08); }
    .form-grid { display: grid; grid-template-columns: 1fr 1fr; gap: 20px; }
    .form-group { display: flex; flex-direction: column; gap: 6px; }
    .form-group.full { grid-column: 1 / -1; }
    label { font-size: 14px; font-weight: 500; color: #374151; }
    input, select, textarea { padding: 9px 14px; border: 1px solid #d1d5db; border-radius: 8px; font-size: 14px; outline: none; transition: border .2s; }
    input:focus, select:focus, textarea:focus { border-color: #3b82f6; }
    textarea { resize: vertical; }
    .alert-error { background: #fef2f2; color: #dc2626; border: 1px solid #fecaca; border-radius: 8px; padding: 10px 14px; margin-top: 16px; font-size: 14px; }
    .form-actions { display: flex; gap: 12px; justify-content: flex-end; margin-top: 24px; }
    .btn-ghost { padding: 10px 20px; background: #f8fafc; border: 1px solid #e2e8f0; border-radius: 8px; color: #374151; text-decoration: none; font-weight: 500; cursor: pointer; }
    .btn-primary { padding: 10px 24px; background: #3b82f6; color: #fff; border: none; border-radius: 8px; font-weight: 600; cursor: pointer; }
    .btn-primary:disabled { opacity: .6; cursor: not-allowed; }
    @media (max-width: 640px) { .form-grid { grid-template-columns: 1fr; } }
  `]
})
export class VarlikFormComponent implements OnInit {
  private api = inject(ApiService);
  private router = inject(Router);
  private route = inject(ActivatedRoute);
  duzenleme = signal(false);
  varlikId = '';
  form: VarlikForm = { ad: '', envanterNo: '', kategoriId: '', durumId: '' };
  kategoriler = signal<Kategori[]>([]);
  durumlar = signal<Durum[]>([]);
  lokasyonlar = signal<Lokasyon[]>([]);
  departmanlar = signal<Departman[]>([]);
  tedarikciler = signal<Tedarikci[]>([]);
  yukleniyor = signal(false);
  hata = signal('');

  ngOnInit() {
    this.api.kategorilerGetir().subscribe(d => this.kategoriler.set(d));
    this.api.durumlarGetir().subscribe(d => this.durumlar.set(d));
    this.api.lokasyonlarGetir().subscribe(d => this.lokasyonlar.set(d));
    this.api.departmanlarGetir().subscribe(d => this.departmanlar.set(d));
    this.api.tedarikcilerGetir().subscribe(d => this.tedarikciler.set(d));

    const id = this.route.snapshot.paramMap.get('id');
    if (id && this.route.snapshot.url.some(s => s.path === 'duzenle')) {
      this.duzenleme.set(true);
      this.varlikId = id;
      this.api.varlikGetir(id).subscribe(v => {
        this.form = {
          ad: v.ad, envanterNo: v.envanterNo, seriNumarasi: v.seriNumarasi,
          model: v.model, uretici: v.uretici, barkod: v.barkod, aciklama: v.aciklama,
          satinAlmaTarihi: v.satinAlmaTarihi?.slice(0, 10),
          satinAlmaMaliyeti: v.satinAlmaMaliyeti,
          garantiBitis: v.garantiBitis?.slice(0, 10),
          kategoriId: v.kategoriId, durumId: v.durumId,
          lokasyonId: v.lokasyonId, departmanId: v.departmanId, tedarikciId: v.tedarikciId
        };
      });
    }
  }

  kaydet() {
    if (!this.form.ad || !this.form.envanterNo || !this.form.kategoriId || !this.form.durumId) {
      this.hata.set('Zorunlu alanları doldurunuz.'); return;
    }
    this.yukleniyor.set(true);
    this.hata.set('');
    const istek = this.duzenleme()
      ? this.api.varlikGuncelle(this.varlikId, this.form)
      : this.api.varlikOlustur(this.form);
    istek.subscribe({
      next: v => this.router.navigate(['/varliklar', v.id]),
      error: () => { this.hata.set('Kayıt sırasında hata oluştu.'); this.yukleniyor.set(false); }
    });
  }
}
