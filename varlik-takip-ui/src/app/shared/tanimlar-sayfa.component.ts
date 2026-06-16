import { Component, Input, Output, EventEmitter, signal, computed, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';

export interface TaninSutun { key: string; label: string; }

@Component({
  selector: 'app-tanimlar-sayfa',
  imports: [FormsModule],
  template: `
    <div class="page">
      <div class="page-header">
        <h2>{{ baslik }}</h2>
        <button class="btn-primary" (click)="yeniAc()">+ Yeni Ekle</button>
      </div>
      <div class="table-wrap">
        <table class="data-table">
          <thead>
            <tr>
              @for (s of sutunlar; track s.key) { <th>{{ s.label }}</th> }
              <th>İşlem</th>
            </tr>
          </thead>
          <tbody>
            @for (item of liste; track item['id']) {
              <tr>
                @for (s of sutunlar; track s.key) { <td>{{ item[s.key] ?? '-' }}</td> }
                <td class="actions">
                  <button class="btn-sm btn-outline" (click)="duzenle(item)">Düzenle</button>
                  <button class="btn-sm btn-danger" (click)="sil(item)">Sil</button>
                </td>
              </tr>
            } @empty {
              <tr><td [attr.colspan]="sutunlar.length + 1" class="empty">Kayıt bulunamadı</td></tr>
            }
          </tbody>
        </table>
      </div>

      @if (modalAcik()) {
        <div class="modal-overlay" (click)="kapat()">
          <div class="modal" (click)="$event.stopPropagation()">
            <div class="modal-header">
              <h3>{{ duzenlemeId() ? 'Düzenle' : 'Yeni Ekle' }}</h3>
              <button class="close-btn" (click)="kapat()">✕</button>
            </div>
            <ng-content />
            <div class="modal-footer">
              <button class="btn-ghost" (click)="kapat()">İptal</button>
              <button class="btn-primary" (click)="kaydet()">Kaydet</button>
            </div>
          </div>
        </div>
      }
    </div>
  `,
  styles: [`
    .page { padding: 32px; }
    .page-header { display: flex; justify-content: space-between; align-items: center; margin-bottom: 24px; }
    .page-header h2 { font-size: 28px; font-weight: 700; color: #1e293b; margin: 0; }
    .btn-primary { padding: 10px 20px; background: #3b82f6; color: #fff; border: none; border-radius: 8px; font-weight: 600; cursor: pointer; }
    .table-wrap { background: #fff; border-radius: 12px; box-shadow: 0 1px 3px rgba(0,0,0,.08); overflow: hidden; }
    .data-table { width: 100%; border-collapse: collapse; }
    .data-table th { background: #f8fafc; padding: 12px 16px; text-align: left; font-size: 13px; font-weight: 600; color: #64748b; border-bottom: 1px solid #e2e8f0; }
    .data-table td { padding: 12px 16px; border-bottom: 1px solid #f1f5f9; font-size: 14px; color: #374151; }
    .data-table tr:last-child td { border-bottom: none; }
    .data-table tr:hover td { background: #f8fafc; }
    .empty { padding: 40px; text-align: center; color: #94a3b8; }
    .actions { display: flex; gap: 6px; }
    .btn-sm { padding: 5px 10px; border-radius: 6px; font-size: 12px; cursor: pointer; border: none; font-weight: 500; }
    .btn-outline { background: transparent; color: #3b82f6; border: 1px solid #3b82f6; }
    .btn-danger { background: #fef2f2; color: #dc2626; border: 1px solid #fecaca; }
    .modal-overlay { position: fixed; inset: 0; background: rgba(0,0,0,.4); display: flex; align-items: center; justify-content: center; z-index: 50; }
    .modal { background: #fff; border-radius: 12px; padding: 0; width: 480px; max-width: 95vw; box-shadow: 0 20px 60px rgba(0,0,0,.2); }
    .modal-header { display: flex; justify-content: space-between; align-items: center; padding: 20px 24px; border-bottom: 1px solid #f1f5f9; }
    .modal-header h3 { margin: 0; font-size: 18px; color: #1e293b; }
    .close-btn { background: none; border: none; font-size: 18px; cursor: pointer; color: #94a3b8; }
    .modal-footer { display: flex; gap: 10px; justify-content: flex-end; padding: 16px 24px; border-top: 1px solid #f1f5f9; }
    .btn-ghost { padding: 9px 18px; background: #f8fafc; border: 1px solid #e2e8f0; border-radius: 8px; cursor: pointer; }
  `]
})
export class TanimlarSayfaComponent {
  @Input() baslik = '';
  @Input() sutunlar: TaninSutun[] = [];
  @Input() liste: any[] = [];
  @Output() ekle = new EventEmitter<void>();
  @Output() duzenleEvent = new EventEmitter<any>();
  @Output() silEvent = new EventEmitter<any>();
  @Output() kaydetEvent = new EventEmitter<void>();
  @Output() kapatEvent = new EventEmitter<void>();

  modalAcik = signal(false);
  duzenlemeId = signal<string | null>(null);

  yeniAc() { this.duzenlemeId.set(null); this.modalAcik.set(true); this.ekle.emit(); }
  duzenle(item: any) { this.duzenlemeId.set(item.id); this.modalAcik.set(true); this.duzenleEvent.emit(item); }
  sil(item: any) { if (confirm(`"${item.ad}" kaydını silmek istediğinize emin misiniz?`)) this.silEvent.emit(item); }
  kaydet() { this.kaydetEvent.emit(); }
  kapat() { this.modalAcik.set(false); this.kapatEvent.emit(); }
}
