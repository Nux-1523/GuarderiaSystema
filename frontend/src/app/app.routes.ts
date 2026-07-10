import { Routes } from '@angular/router';
import { PadresListComponent } from './features/padres/pages/padres-list/padres-list.component';
import { NinosListComponent } from './features/ninos/pages/ninos-list/ninos-list.component';
import { CuidadoresListComponent } from './features/cuidadores/pages/cuidadores-list/cuidadores-list.component';
import { ActividadesListComponent } from './features/actividades/pages/actividades-list/actividades-list.component';

export const routes: Routes = [
  { path: '', redirectTo: 'padres', pathMatch: 'full' },
  { path: 'padres', component: PadresListComponent },
  { path: 'ninos', component: NinosListComponent },
  { path: 'cuidadores', component: CuidadoresListComponent },
  { path: 'actividades', component: ActividadesListComponent }
];
