import { Routes } from '@angular/router';
import { authGuard } from './core/guards/auth.guard';

export const routes: Routes = [
  { path: 'giris', loadComponent: () => import('./features/giris/giris.component').then(m => m.GirisComponent) },
  {
    path: '',
    loadComponent: () => import('./layout/layout.component').then(m => m.LayoutComponent),
    canActivate: [authGuard],
    children: [
      { path: '', redirectTo: 'panel', pathMatch: 'full' },
      { path: 'panel', loadComponent: () => import('./features/panel/panel.component').then(m => m.PanelComponent) },
      { path: 'varliklar', loadComponent: () => import('./features/varliklar/liste/varlik-liste.component').then(m => m.VarlikListeComponent) },
      { path: 'varliklar/yeni', loadComponent: () => import('./features/varliklar/form/varlik-form.component').then(m => m.VarlikFormComponent) },
      { path: 'varliklar/:id', loadComponent: () => import('./features/varliklar/detay/varlik-detay.component').then(m => m.VarlikDetayComponent) },
      { path: 'varliklar/:id/duzenle', loadComponent: () => import('./features/varliklar/form/varlik-form.component').then(m => m.VarlikFormComponent) },
      { path: 'kategoriler', loadComponent: () => import('./features/tanimlar/kategoriler/kategoriler.component').then(m => m.KategorilerComponent) },
      { path: 'durumlar', loadComponent: () => import('./features/tanimlar/durumlar/durumlar.component').then(m => m.DurumlarComponent) },
      { path: 'tedarikciler', loadComponent: () => import('./features/tanimlar/tedarikciler/tedarikciler.component').then(m => m.TedarikcilerComponent) },
      { path: 'lokasyonlar', loadComponent: () => import('./features/tanimlar/lokasyonlar/lokasyonlar.component').then(m => m.LokasyonlarComponent) },
      { path: 'departmanlar', loadComponent: () => import('./features/tanimlar/departmanlar/departmanlar.component').then(m => m.DepartmanlarComponent) },
      { path: 'lisanslar', loadComponent: () => import('./features/lisanslar/lisanslar.component').then(m => m.LisanslarComponent) },
    ]
  },
  { path: '**', redirectTo: '' }
];
