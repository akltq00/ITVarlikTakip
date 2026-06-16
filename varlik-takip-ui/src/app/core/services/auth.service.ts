import { Injectable, inject, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Router } from '@angular/router';
import { tap } from 'rxjs/operators';
import { environment } from '../../../environments/environment';
import { GirisIstegi, GirisYaniti } from '../models/models';

const TOKEN_KEY = 'it_varlik_token';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private http = inject(HttpClient);
  private router = inject(Router);
  readonly girisYapildi = signal(this.tokenMevcut());

  girisYap(istek: GirisIstegi) {
    return this.http.post<GirisYaniti>(`${environment.apiUrl}/kimlik/giris`, istek).pipe(
      tap(r => {
        localStorage.setItem(TOKEN_KEY, r.erisimJetonu);
        this.girisYapildi.set(true);
      })
    );
  }

  cikisYap() {
    localStorage.removeItem(TOKEN_KEY);
    this.girisYapildi.set(false);
    this.router.navigate(['/giris']);
  }

  token(): string | null {
    return localStorage.getItem(TOKEN_KEY);
  }

  tokenMevcut(): boolean {
    const t = this.token();
    if (!t) return false;
    try {
      const payload = JSON.parse(atob(t.split('.')[1]));
      return payload.exp * 1000 > Date.now();
    } catch {
      return false;
    }
  }
}
