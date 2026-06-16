import { Component, inject, OnInit, signal, viewChild } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ApiService } from '../../../core/services/api.service';
import { Kategori } from '../../../core/models/models';
import { TanimlarSayfaComponent } from '../../../shared/tanimlar-sayfa.component';

@Component({
  selector: 'app-kategoriler',
  imports: [FormsModule, TanimlarSayfaComponent],
  template: `
    <app-tanimlar-sayfa
      baslik="Kategoriler"
      [sutunlar]="[{key:'ad',label:'Ad'},{key:'tip',label:'Tip'}]"
      [liste]="kategoriler()"
      (ekle)="formuSifirla()"
      (duzenleEvent)="formDoldur($event)"
      (silEvent)="sil($event)"
      (kaydetEvent)="kaydet()"
      (kapatEvent)="formuSifirla()"
    >
      <div class="modal-body">
        <div class="form-group">
          <label>Ad *</label>
          <input [(ngModel)]="form.ad" name="ad" placeholder="Kategori adı" required />
        </div>
        <div class="form-group">
          <label>Tip</label>
          <select [(ngModel)]="form.tip" name="tip">
            <option [value]="1">Varlık</option>
            <option [value]="2">Lisans</option>
            <option [value]="3">Aksesuar</option>
            <option [value]="4">Bileşen</option>
            <option [value]="5">Sarf Malzeme</option>
          </select>
        </div>
      </div>
    </app-tanimlar-sayfa>
  `,
  styles: [`.modal-body { padding: 20px 24px; display: flex; flex-direction: column; gap: 16px; }
  .form-group { display: flex; flex-direction: column; gap: 6px; }
  label { font-size: 14px; font-weight: 500; color: #374151; }
  input, select { padding: 9px 14px; border: 1px solid #d1d5db; border-radius: 8px; font-size: 14px; outline: none; }
  input:focus, select:focus { border-color: #3b82f6; }`]
})
export class KategorilerComponent implements OnInit {
  private api = inject(ApiService);
  kategoriler = signal<Kategori[]>([]);
  form: any = { ad: '', tip: 1 };
  editId = '';

  ngOnInit() { this.yukle(); }
  yukle() { this.api.kategorilerGetir().subscribe(d => this.kategoriler.set(d)); }
  formuSifirla() { this.form = { ad: '', tip: 1 }; this.editId = ''; }
  formDoldur(k: Kategori) { this.form = { ad: k.ad, tip: k.tip }; this.editId = k.id; }
  sil(k: Kategori) { this.api.kategoriSil(k.id).subscribe(() => this.yukle()); }
  kaydet() {
    const istek = this.editId ? this.api.kategoriGuncelle(this.editId, this.form) : this.api.kategoriOlustur(this.form);
    istek.subscribe(() => { this.yukle(); this.formuSifirla(); });
  }
}
