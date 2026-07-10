import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Actividad } from '../../models/actividad.model';
import { ActividadService } from '../../services/actividad.service';

@Component({
  selector: 'app-actividades-list',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './actividades-list.component.html'
})
export class ActividadesListComponent implements OnInit {
  actividades: Actividad[] = [];
  cargando = true;
  error: string | null = null;

  constructor(private actividadService: ActividadService) {}

  ngOnInit(): void {
    this.actividadService.getAll().subscribe({
      next: (data) => { this.actividades = data; this.cargando = false; },
      error: () => { this.error = 'No se pudieron cargar las actividades.'; this.cargando = false; }
    });
  }
}
