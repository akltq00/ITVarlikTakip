import { Component, inject, OnInit, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ApiService } from '../../../core/services/api.service';
import { Departman } from '../../../core/models/models';
import { TanimlarSayfaComponent } from '../../../shared/tanimlar-sayfa.component';

@Component({
  selector: 'app-departmanlar',
  imports: [FormsModule, TanimlarSayfaComponent],
  template: `
    <app-tanimlar-sayfa
      baslik="Departmanlar"
      [sutunlar]="[{key:'ad',label:'Ad'},{key:'kod',label:'Kod'}]"
      [liste]="departmanlar()"
      (ekle)="formuSifirla()"
      (duzenleEvent)="formDoldur($event)"
      (silEvent)="sil($event)"
      (kaydetEvent)="kaydet()"
      (kapatEvent)="formuSifirla()"
    >
      <div class="modal-body">
        <div class="form-group"><label>Ad *</label><input [(ngModel)]="form.ad" name="ad" required /></div>
        <div class="form-group"><label>Kod</label><input [(ngModel)]="form.kod" name="kod" placeholder="IT, HR..." /></div>
        <div class="form-group">
          <label>Üst Departman</label>
          <select [(ngModel)]="form.ustDepartmanId" name="ustDepartman">
            <option value="">Yok</option>
            @for (d of departmanlar(); track d.id) { <option [value]="d.id">{{ d.ad }}</option> }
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
export class DepartmanlarComponent implements OnInit {
  private api = inject(ApiService);
  departmanlar = signal<Departman[]>([]);
  form: any = {};
  editId = '';
  ngOnInit() { this.yukle(); }
  yukle() { this.api.departmanlarGetir().subscribe(d => this.departmanlar.set(d)); }
  formuSifirla() { this.form = {}; this.editId = ''; }
  formDoldur(d: Departman) { this.form = { ad: d.ad, kod: d.kod, ustDepartmanId: d.ustDepartmanId }; this.editId = d.id; }
  sil(d: Departman) { this.api.departmanSil(d.id).subscribe(() => this.yukle()); }
  kaydet() {
    const istek = this.editId ? this.api.departmanGuncelle(this.editId, this.form) : this.api.departmanOlustur(this.form);
    istek.subscribe(() => { this.yukle(); this.formuSifirla(); });
  }
}
