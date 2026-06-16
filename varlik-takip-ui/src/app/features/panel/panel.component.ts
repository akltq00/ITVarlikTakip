import { Component, inject, OnInit, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { ApiService } from '../../core/services/api.service';
import { OzetPanel } from '../../core/models/models';

@Component({
  selector: 'app-panel',
  imports: [RouterLink],
  template: `
    <div class="page">
      <div class="page-header">
        <h2>Özet Panel</h2>
        <span class="subtitle">IT varlık durumu</span>
      </div>
      @if (yukleniyor()) {
        <div class="loading">Yükleniyor...</div>
      } @else if (panel()) {
        <div class="stat-grid">
          <div class="stat-card blue">
            <div class="stat-icon">💻</div>
            <div class="stat-body">
              <div class="stat-value">{{ panel()!.toplamVarlik }}</div>
              <div class="stat-label">Toplam Varlık</div>
            </div>
          </div>
          <div class="stat-card green">
            <div class="stat-icon">👤</div>
            <div class="stat-body">
              <div class="stat-value">{{ panel()!.aktifAtama }}</div>
              <div class="stat-label">Aktif Atama</div>
            </div>
          </div>
          <div class="stat-card yellow">
            <div class="stat-icon">⚠️</div>
            <div class="stat-body">
              <div class="stat-value">{{ panel()!.yaklasanGaranti30Gun }}</div>
              <div class="stat-label">Garanti Bitiyor (30 gün)</div>
            </div>
          </div>
          <div class="stat-card red">
            <div class="stat-icon">🔑</div>
            <div class="stat-body">
              <div class="stat-value">{{ panel()!.yaklasanLisans30Gun }}</div>
              <div class="stat-label">Lisans Bitiyor (30 gün)</div>
            </div>
          </div>
        </div>
        <div class="chart-row">
          <div class="chart-card">
            <h3>Kategori Dağılımı</h3>
            @for (item of panel()!.kategoriBazinda; track item.ad) {
              <div class="bar-item">
                <span class="bar-label">{{ item.ad }}</span>
                <div class="bar-track">
                  <div class="bar-fill" [style.width.%]="yuzde(item.adet, panel()!.toplamVarlik)"></div>
                </div>
                <span class="bar-count">{{ item.adet }}</span>
              </div>
            }
          </div>
          <div class="chart-card">
            <h3>Durum Dağılımı</h3>
            @for (item of panel()!.durumBazinda; track item.ad) {
              <div class="bar-item">
                <span class="bar-label">{{ item.ad }}</span>
                <div class="bar-track">
                  <div class="bar-fill" [style.width.%]="yuzde(item.adet, panel()!.toplamVarlik)"></div>
                </div>
                <span class="bar-count">{{ item.adet }}</span>
              </div>
            }
          </div>
        </div>
        <div class="quick-links">
          <a routerLink="/varliklar/yeni" class="btn-primary">+ Yeni Varlık Ekle</a>
          <a routerLink="/varliklar" class="btn-outline">Tüm Varlıkları Gör</a>
        </div>
      }
    </div>
  `,
  styles: [`
    .page { padding: 32px; }
    .page-header { margin-bottom: 28px; }
    .page-header h2 { font-size: 28px; font-weight: 700; color: #1e293b; margin: 0; }
    .subtitle { color: #64748b; }
    .loading { color: #64748b; padding: 40px; text-align: center; }
    .stat-grid { display: grid; grid-template-columns: repeat(auto-fit, minmax(200px, 1fr)); gap: 20px; margin-bottom: 32px; }
    .stat-card { display: flex; align-items: center; gap: 16px; padding: 24px; border-radius: 12px; background: #fff; box-shadow: 0 1px 3px rgba(0,0,0,.08); }
    .stat-icon { font-size: 32px; }
    .stat-value { font-size: 32px; font-weight: 700; line-height: 1; }
    .stat-label { font-size: 13px; color: #64748b; margin-top: 4px; }
    .stat-card.blue .stat-value { color: #3b82f6; }
    .stat-card.green .stat-value { color: #22c55e; }
    .stat-card.yellow .stat-value { color: #eab308; }
    .stat-card.red .stat-value { color: #ef4444; }
    .chart-row { display: grid; grid-template-columns: 1fr 1fr; gap: 24px; margin-bottom: 32px; }
    .chart-card { background: #fff; border-radius: 12px; padding: 24px; box-shadow: 0 1px 3px rgba(0,0,0,.08); }
    .chart-card h3 { margin: 0 0 20px; font-size: 16px; color: #1e293b; }
    .bar-item { display: flex; align-items: center; gap: 10px; margin-bottom: 12px; }
    .bar-label { width: 160px; font-size: 13px; color: #475569; white-space: nowrap; overflow: hidden; text-overflow: ellipsis; }
    .bar-track { flex: 1; background: #f1f5f9; border-radius: 9999px; height: 8px; }
    .bar-fill { background: #3b82f6; border-radius: 9999px; height: 100%; transition: width .4s; min-width: 4px; }
    .bar-count { font-size: 13px; font-weight: 600; color: #1e293b; min-width: 24px; text-align: right; }
    .quick-links { display: flex; gap: 12px; }
    .btn-primary { padding: 10px 20px; background: #3b82f6; color: #fff; border-radius: 8px; text-decoration: none; font-weight: 600; }
    .btn-outline { padding: 10px 20px; border: 1px solid #3b82f6; color: #3b82f6; border-radius: 8px; text-decoration: none; font-weight: 600; }
    @media (max-width: 768px) { .chart-row { grid-template-columns: 1fr; } }
  `]
})
export class PanelComponent implements OnInit {
  private api = inject(ApiService);
  panel = signal<OzetPanel | null>(null);
  yukleniyor = signal(true);

  ngOnInit() {
    this.api.ozetPanel().subscribe({
      next: d => { this.panel.set(d); this.yukleniyor.set(false); },
      error: () => this.yukleniyor.set(false)
    });
  }

  yuzde(sayi: number, toplam: number): number {
    if (!toplam) return 0;
    return Math.round((sayi / toplam) * 100);
  }
}
