import { Routes } from '@angular/router';
import { cidadeFeature } from './features/cidades/cidade.feature';
import { rankingFeature } from './features/ranking/ranking.feature';

const featurePage = () => import('./shared/feature-page/feature-page.component').then(module => module.FeaturePageComponent);
const edificioWorkspace = () => import('./features/edificios/edificio-workspace.component').then(module => module.EdificioWorkspaceComponent);

export const routes: Routes = [
	{ path: '', pathMatch: 'full', redirectTo: 'edificios' },
	{ path: 'cidades', loadComponent: featurePage, data: { feature: cidadeFeature } },
	{ path: 'edificios', loadComponent: edificioWorkspace },
	{ path: 'ranking', loadComponent: featurePage, data: { feature: rankingFeature } },
	{ path: '**', redirectTo: 'edificios' }
];
