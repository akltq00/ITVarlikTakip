import { Component, inject, signal } from '@angular/core';
import { RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { AuthService } from '../core/services/auth.service';

@Component({
  selector: 'app-layout',
  imports: [RouterOutlet, RouterLink, RouterLinkActive],
  template: `
    <div class="app-shell">
      <aside class="sidebar" [class.collapsed]="collapsed()">
        <div class="sidebar-header">
          <span class="logo-icon">🖥️</span>
          <span class="logo-text">IT Varlık</span>
          <button class="collapse-btn" (click)="collapsed.set(!collapsed())">☰</button>
        </div>
        <nav class="sidebar-nav">
          <a routerLink="/panel" routerLinkActive="active"><span class="icon">📊</span><span class="label">Panel</span></a>
          <a routerLink="/varliklar" routerLinkActive="active"><span class="icon">💻</span><span class="label">Varlıklar</span></a>
          <a routerLink="/lisanslar" routerLinkActive="active"><span class="icon">🔑</span><span class="label">Lisanslar</span></a>
          <div class="nav-group-title"><span class="label">Tanımlar</span></div>
          <a routerLink="/kategoriler" routerLinkActive="active"><span class="icon">📁</span><span class="label">Kategoriler</span></a>
          <a routerLink="/durumlar" routerLinkActive="active"><span class="icon">🏷️</span><span class="label">Durumlar</span></a>
          <a routerLink="/lokasyonlar" routerLinkActive="active"><span class="icon">📍</span><span class="label">Lokasyonlar</span></a>
          <a routerLink="/departmanlar" routerLinkActive="active"><span class="icon">🏢</span><span class="label">Departmanlar</span></a>
          <a routerLink="/tedarikciler" routerLinkActive="active"><span class="icon">🤝</span><span class="label">Tedarikçiler</span></a>
        </nav>
        <div class="sidebar-footer">
          <button class="logout-btn" (click)="auth.cikisYap()"><span class="icon">🚪</span><span class="label">Çıkış</span></button>
        </div>
      </aside>
      <main class="main-content">
        <router-outlet />
      </main>
    </div>
  `,
  styles: [`
    .app-shell { display: flex; height: 100vh; overflow: hidden; }
    .sidebar { width: 240px; background: #1e293b; color: #e2e8f0; display: flex; flex-direction: column; transition: width .2s; flex-shrink: 0; }
    .sidebar.collapsed { width: 60px; }
    .sidebar.collapsed .label, .sidebar.collapsed .logo-text, .sidebar.collapsed .nav-group-title { display: none; }
    .sidebar-header { display: flex; align-items: center; gap: 10px; padding: 16px; border-bottom: 1px solid #334155; }
    .logo-icon { font-size: 24px; }
    .logo-text { font-weight: 700; font-size: 16px; flex: 1; }
    .collapse-btn { background: none; border: none; color: #94a3b8; cursor: pointer; font-size: 18px; margin-left: auto; }
    .sidebar-nav { flex: 1; padding: 8px 0; overflow-y: auto; }
    .sidebar-nav a { display: flex; align-items: center; gap: 12px; padding: 10px 16px; color: #94a3b8; text-decoration: none; transition: all .15s; }
    .sidebar-nav a:hover { background: #334155; color: #f1f5f9; }
    .sidebar-nav a.active { background: #3b82f6; color: #fff; }
    .nav-group-title { padding: 12px 16px 4px; font-size: 11px; text-transform: uppercase; letter-spacing: 1px; color: #475569; }
    .icon { font-size: 16px; flex-shrink: 0; }
    .sidebar-footer { padding: 12px; border-top: 1px solid #334155; }
    .logout-btn { display: flex; align-items: center; gap: 12px; padding: 10px; background: none; border: none; color: #94a3b8; cursor: pointer; width: 100%; }
    .logout-btn:hover { color: #ef4444; }
    .main-content { flex: 1; overflow-y: auto; background: #f8fafc; }
  `]
})
export class LayoutComponent {
  auth = inject(AuthService);
  collapsed = signal(false);
}
