import { Component, inject, OnInit, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ApiService } from '../../core/services/api.service';
import { Lisans, VarlikListeOgesi } from '../../core/models/models';
import { TanimlarSayfaComponent } from '../../shared/tanimlar-sayfa.component';

@Component({
  selector: 'app-lisanslar',
  imports: [FormsModule, TanimlarSayfaComponent],
  template: `
    <app-tanimlar-sayfa
      baslik="Lisanslar"
      [sutunlar]="[{key:'ad',label:'Ad'},{key:'uretici',label:'Üretici'},{key:'koltukSayisi',label:'Koltuk'}]"
      [liste]="lisanslar()"
      (ekle)="formuSifirla()"
      (duzenleEvent)="formDoldur($event)"
      (silEvent)="sil($event)"
      (kaydetEvent)="kaydet()"
      (kapatEvent)="formuSifirla()"
    >
      <div class="modal-body">
        <div class="form-group"><label>Ad *</label><input [(ngModel)]="form.ad" name="ad" required /></div>
        <div class="form-group"><label>Lisans Anahtarı</label><input [(ngModel)]="form.lisansAnahtari" name="lisansAnahtari" /></div>
        <div class="form-group"><label>Üretici</label><input [(ngModel)]="form.uretici" name="uretici" /></div>
        <div class="form-group"><label>Koltuk Sayısı</label><input type="number" [(ngModel)]="form.koltukSayisi" name="koltukSayisi" /></div>
        <div class="form-group"><label>Başlangıç</label><input type="date" [(ngModel)]="form.baslangic" name="baslangic" /></div>
        <div class="form-group"><label>Bitiş</label><input type="date" [(ngModel)]="form.bitis" name="bitis" /></div>
      </div>
    </app-tanimlar-sayfa>
  `,
  styles: [`.modal-body { padding: 20px 24px; display: flex; flex-direction: column; gap: 14px; }
  .form-group { display: flex; flex-direction: column; gap: 5px; }
  label { font-size: 14px; font-weight: 500; color: #374151; }
  input { padding: 9px 14px; border: 1px solid #d1d5db; border-radius: 8px; font-size: 14px; outline: none; }
  input:focus { border-color: #3b82f6; }`]
})
export class LisanslarComponent implements OnInit {
  private api = inject(ApiService);
  lisanslar = signal<Lisans[]>([]);
  form: any = {};
  editId = '';
  ngOnInit() { this.yukle(); }
  yukle() { this.api.lisanslarGetir().subscribe(d => this.lisanslar.set(d)); }
  formuSifirla() { this.form = {}; this.editId = ''; }
  formDoldur(l: Lisans) { this.form = { ad: l.ad, lisansAnahtari: l.lisansAnahtari, uretici: l.uretici, koltukSayisi: l.koltukSayisi, baslangic: l.baslangic?.slice(0, 10), bitis: l.bitis?.slice(0, 10) }; this.editId = l.id; }
  sil(l: Lisans) { this.api.lisansSil(l.id).subscribe(() => this.yukle()); }
  kaydet() {
    const istek = this.editId ? this.api.lisansGuncelle(this.editId, this.form) : this.api.lisansOlustur(this.form);
    istek.subscribe(() => { this.yukle(); this.formuSifirla(); });
  }
}
