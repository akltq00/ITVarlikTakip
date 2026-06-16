import { Component, inject, OnInit, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ApiService } from '../../../core/services/api.service';
import { Lokasyon } from '../../../core/models/models';
import { TanimlarSayfaComponent } from '../../../shared/tanimlar-sayfa.component';

@Component({
  selector: 'app-lokasyonlar',
  imports: [FormsModule, TanimlarSayfaComponent],
  template: `
    <app-tanimlar-sayfa
      baslik="Lokasyonlar"
      [sutunlar]="[{key:'ad',label:'Ad'},{key:'sehir',label:'Şehir'},{key:'ulke',label:'Ülke'}]"
      [liste]="lokasyonlar()"
      (ekle)="formuSifirla()"
      (duzenleEvent)="formDoldur($event)"
      (silEvent)="sil($event)"
      (kaydetEvent)="kaydet()"
      (kapatEvent)="formuSifirla()"
    >
      <div class="modal-body">
        <div class="form-group"><label>Ad *</label><input [(ngModel)]="form.ad" name="ad" required /></div>
        <div class="form-group"><label>Adres</label><input [(ngModel)]="form.adres" name="adres" /></div>
        <div class="form-group"><label>Şehir</label><input [(ngModel)]="form.sehir" name="sehir" /></div>
        <div class="form-group"><label>Ülke</label><input [(ngModel)]="form.ulke" name="ulke" /></div>
        <div class="form-group">
          <label>Üst Lokasyon</label>
          <select [(ngModel)]="form.ustLokasyonId" name="ustLokasyon">
            <option value="">Yok</option>
            @for (l of lokasyonlar(); track l.id) { <option [value]="l.id">{{ l.ad }}</option> }
          </select>
        </div>
      </div>
    </app-tanimlar-sayfa>
  `,
  styles: [`.modal-body { padding: 20px 24px; display: flex; flex-direction: column; gap: 14px; }
  .form-group { display: flex; flex-direction: column; gap: 5px; }
  label { font-size: 14px; font-weight: 500; color: #374151; }
  input, select { padding: 9px 14px; border: 1px solid #d1d5db; border-radius: 8px; font-size: 14px; outline: none; }
  input:focus, select:focus { border-color: #3b82f6; }`]
})
export class LokasyonlarComponent implements OnInit {
  private api = inject(ApiService);
  lokasyonlar = signal<Lokasyon[]>([]);
  form: any = {};
  editId = '';
  ngOnInit() { this.yukle(); }
  yukle() { this.api.lokasyonlarGetir().subscribe(d => this.lokasyonlar.set(d)); }
  formuSifirla() { this.form = {}; this.editId = ''; }
  formDoldur(l: Lokasyon) { this.form = { ad: l.ad, adres: l.adres, sehir: l.sehir, ulke: l.ulke, ustLokasyonId: l.ustLokasyonId }; this.editId = l.id; }
  sil(l: Lokasyon) { this.api.lokasyonSil(l.id).subscribe(() => this.yukle()); }
  kaydet() {
    const istek = this.editId ? this.api.lokasyonGuncelle(this.editId, this.form) : this.api.lokasyonOlustur(this.form);
    istek.subscribe(() => { this.yukle(); this.formuSifirla(); });
  }
}
