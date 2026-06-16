import { Component, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { AuthService } from '../../core/services/auth.service';

@Component({
  selector: 'app-giris',
  imports: [FormsModule],
  template: `
    <div class="giris-wrap">
      <div class="giris-card">
        <div class="giris-logo">🖥️</div>
        <h1>IT Varlık Takip</h1>
        <p class="subtitle">Sisteme giriş yapın</p>
        @if (hata()) {
          <div class="alert-error">{{ hata() }}</div>
        }
        <form (ngSubmit)="girisYap()">
          <div class="form-group">
            <label>E-posta</label>
            <input type="email" [(ngModel)]="eposta" name="eposta" placeholder="ornek@firma.com" required />
          </div>
          <div class="form-group">
            <label>Şifre</label>
            <input type="password" [(ngModel)]="sifre" name="sifre" placeholder="••••••••" required />
          </div>
          <button type="submit" class="btn-primary" [disabled]="yukleniyor()">
            {{ yukleniyor() ? 'Giriş yapılıyor...' : 'Giriş Yap' }}
          </button>
        </form>
        <p class="hint">Varsayılan: yonetici&#64;itvarlik.local / Yonetici123!</p>
      </div>
    </div>
  `,
  styles: [`
    .giris-wrap { min-height: 100vh; display: flex; align-items: center; justify-content: center; background: linear-gradient(135deg, #1e293b 0%, #0f172a 100%); }
    .giris-card { background: #fff; border-radius: 16px; padding: 48px 40px; width: 100%; max-width: 400px; box-shadow: 0 20px 60px rgba(0,0,0,.3); }
    .giris-logo { font-size: 48px; text-align: center; margin-bottom: 8px; }
    h1 { text-align: center; font-size: 24px; color: #1e293b; margin: 0 0 4px; }
    .subtitle { text-align: center; color: #64748b; margin: 0 0 24px; }
    .alert-error { background: #fef2f2; color: #dc2626; border: 1px solid #fecaca; border-radius: 8px; padding: 10px 14px; margin-bottom: 16px; font-size: 14px; }
    .form-group { margin-bottom: 16px; }
    label { display: block; font-size: 14px; font-weight: 500; color: #374151; margin-bottom: 6px; }
    input { width: 100%; padding: 10px 14px; border: 1px solid #d1d5db; border-radius: 8px; font-size: 14px; box-sizing: border-box; outline: none; transition: border .2s; }
    input:focus { border-color: #3b82f6; box-shadow: 0 0 0 3px rgba(59,130,246,.15); }
    .btn-primary { width: 100%; padding: 12px; background: #3b82f6; color: #fff; border: none; border-radius: 8px; font-size: 15px; font-weight: 600; cursor: pointer; transition: background .2s; margin-top: 8px; }
    .btn-primary:hover:not(:disabled) { background: #2563eb; }
    .btn-primary:disabled { opacity: .6; cursor: not-allowed; }
    .hint { text-align: center; color: #94a3b8; font-size: 12px; margin-top: 16px; }
  `]
})
export class GirisComponent {
  private auth = inject(AuthService);
  private router = inject(Router);
  eposta = '';
  sifre = '';
  yukleniyor = signal(false);
  hata = signal('');

  girisYap() {
    if (!this.eposta || !this.sifre) return;
    this.yukleniyor.set(true);
    this.hata.set('');
    this.auth.girisYap({ eposta: this.eposta, sifre: this.sifre }).subscribe({
      next: () => this.router.navigate(['/']),
      error: () => {
        this.hata.set('E-posta veya şifre hatalı.');
        this.yukleniyor.set(false);
      }
    });
  }
}
