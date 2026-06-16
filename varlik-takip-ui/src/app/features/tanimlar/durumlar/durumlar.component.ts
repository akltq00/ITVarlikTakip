import { Component, inject, OnInit, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ApiService } from '../../../core/services/api.service';
import { Durum } from '../../../core/models/models';
import { TanimlarSayfaComponent } from '../../../shared/tanimlar-sayfa.component';

@Component({
  selector: 'app-durumlar',
  imports: [FormsModule, TanimlarSayfaComponent],
  template: `
    <app-tanimlar-sayfa
      baslik="Durumlar"
      [sutunlar]="[{key:'ad',label:'Ad'},{key:'renk',label:'Renk'},{key:'notlar',label:'Notlar'}]"
      [liste]="durumlar()"
      (ekle)="formuSifirla()"
      (duzenleEvent)="formDoldur($event)"
      (silEvent)="sil($event)"
      (kaydetEvent)="kaydet()"
      (kapatEvent)="formuSifirla()"
    >
      <div class="modal-body">
        <div class="form-group">
          <label>Ad *</label>
          <input [(ngModel)]="form.ad" name="ad" placeholder="Durum adı" required />
        </div>
        <div class="form-group">
          <label>Tip</label>
          <select [(ngModel)]="form.tip" name="tip">
            <option [value]="1">Kullanımda</option>
            <option [value]="2">Beklemede</option>
            <option [value]="3">Arşivlendi</option>
            <option [value]="4">Arızalı</option>
            <option [value]="5">Tamirde</option>
          </select>
        </div>
        <div class="form-group">
          <label>Renk</label>
          <input type="color" [(ngModel)]="form.renk" name="renk" />
        </div>
        <div class="form-group">
          <label>Notlar</label>
          <input [(ngModel)]="form.notlar" name="notlar" placeholder="Açıklama..." />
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
export class DurumlarComponent implements OnInit {
  private api = inject(ApiService);
  durumlar = signal<Durum[]>([]);
  form: any = { ad: '', tip: 1, renk: '#22c55e' };
  editId = '';

  ngOnInit() { this.yukle(); }
  yukle() { this.api.durumlarGetir().subscribe(d => this.durumlar.set(d)); }
  formuSifirla() { this.form = { ad: '', tip: 1, renk: '#22c55e' }; this.editId = ''; }
  formDoldur(d: Durum) { this.form = { ad: d.ad, tip: d.tip, renk: d.renk, notlar: d.notlar }; this.editId = d.id; }
  sil(d: Durum) { this.api.durumSil(d.id).subscribe(() => this.yukle()); }
  kaydet() {
    const istek = this.editId ? this.api.durumGuncelle(this.editId, this.form) : this.api.durumOlustur(this.form);
    istek.subscribe(() => { this.yukle(); this.formuSifirla(); });
  }
}
