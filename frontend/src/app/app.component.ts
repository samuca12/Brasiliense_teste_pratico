import { Component } from '@angular/core';
import { RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { ToastModule } from 'primeng/toast';

@Component({
  selector: 'app-root',
  imports: [RouterLink, RouterLinkActive, RouterOutlet, ToastModule],
  template: `
    <p-toast position="top-right" />
    <div class="app-shell">
      <aside class="sidebar" aria-label="Menu principal">
        <div class="sidebar-header">
          <a class="brand" routerLink="/edificios" aria-label="Brasiliense, início">
            <span class="brand-mark"><i class="pi pi-building"></i></span>
            <span class="brand-copy"><strong>Brasiliense</strong><small>GESTÃO PREDIAL</small></span>
          </a>
        </div>
        <div class="nav-caption">CADASTROS</div>
        <nav class="primary-nav" aria-label="Navegação principal">
          <a routerLink="/cidades" routerLinkActive="active" title="Cidades"><i class="pi pi-map-marker"></i><span>Cidades</span></a>
          <a routerLink="/edificios" routerLinkActive="active" title="Edifícios"><i class="pi pi-building"></i><span>Edifícios</span></a>
        </nav>
        <div class="nav-caption insights-caption">ANÁLISE</div>
        <nav class="primary-nav" aria-label="Análise">
          <a routerLink="/ranking" routerLinkActive="active" title="Ranking"><i class="pi pi-chart-bar"></i><span>Ranking</span></a>
        </nav>
      </aside>
      <main class="main-area">
        <header class="topbar">
          <div class="breadcrumb"><span>OPERAÇÕES</span><i class="pi pi-angle-right"></i><strong>Brasiliense</strong></div>
        </header>
        <section class="content-area"><router-outlet /></section>
      </main>
    </div>
  `,
  styleUrl: './app.component.scss'
})
export class AppComponent {
}
