import { Component, inject, OnInit, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ApiService } from '../../../core/services/api.service';
import { Tedarikci } from '../../../core/models/models';
import { TanimlarSayfaComponent } from '../../../shared/tanimlar-sayfa.component';

@Component({
  selector: 'app-tedarikciler',
  imports: [FormsModule, TanimlarSayfaComponent],
  template: `
    <app-tanimlar-sayfa
      baslik="Tedarikçiler"
      [sutunlar]="[{key:'ad',label:'Ad'},{key:'yetkiliKisi',label:'Yetkili'},{key:'eposta',label:'E-posta'},{key:'telefon',label:'Telefon'}]"
      [liste]="tedarikciler()"
      (ekle)="formuSifirla()"
      (duzenleEvent)="formDoldur($event)"
      (silEvent)="sil($event)"
      (kaydetEvent)="kaydet()"
      (kapatEvent)="formuSifirla()"
    >
      <div class="modal-body">
        <div class="form-group"><label>Ad *</label><input [(ngModel)]="form.ad" name="ad" required /></div>
        <div class="form-group"><label>Yetkili Kişi</label><input [(ngModel)]="form.yetkiliKisi" name="yetkiliKisi" /></div>
        <div class="form-group"><label>E-posta</label><input type="email" [(ngModel)]="form.eposta" name="eposta" /></div>
        <div class="form-group"><label>Telefon</label><input [(ngModel)]="form.telefon" name="telefon" /></div>
        <div class="form-group"><label>Adres</label><input [(ngModel)]="form.adres" name="adres" /></div>
        <div class="form-group"><label>Web Sitesi</label><input [(ngModel)]="form.webSitesi" name="webSitesi" /></div>
      </div>
    </app-tanimlar-sayfa>
  `,
  styles: [`.modal-body { padding: 20px 24px; display: flex; flex-direction: column; gap: 14px; }
  .form-group { display: flex; flex-direction: column; gap: 5px; }
  label { font-size: 14px; font-weight: 500; color: #374151; }
  input { padding: 9px 14px; border: 1px solid #d1d5db; border-radius: 8px; font-size: 14px; outline: none; }
  input:focus { border-color: #3b82f6; }`]
})
export class TedarikcilerComponent implements OnInit {
  private api = inject(ApiService);
  tedarikciler = signal<Tedarikci[]>([]);
  form: any = {};
  editId = '';
  ngOnInit() { this.yukle(); }
  yukle() { this.api.tedarikcilerGetir().subscribe(d => this.tedarikciler.set(d)); }
  formuSifirla() { this.form = {}; this.editId = ''; }
  formDoldur(t: Tedarikci) { this.form = { ad: t.ad, yetkiliKisi: t.yetkiliKisi, eposta: t.eposta, telefon: t.telefon, adres: t.adres, webSitesi: t.webSitesi }; this.editId = t.id; }
  sil(t: Tedarikci) { this.api.tedarikciSil(t.id).subscribe(() => this.yukle()); }
  kaydet() {
    const istek = this.editId ? this.api.tedarikciGuncelle(this.editId, this.form) : this.api.tedarikciOlustur(this.form);
    istek.subscribe(() => { this.yukle(); this.formuSifirla(); });
  }
}
