import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Nino } from '../../models/nino.model';
import { NinoService } from '../../services/nino.service';

@Component({
  selector: 'app-ninos-list',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './ninos-list.component.html'
})
export class NinosListComponent implements OnInit {
  ninos: Nino[] = [];
  cargando = true;
  error: string | null = null;

  constructor(private ninoService: NinoService) {}

  ngOnInit(): void {
    this.ninoService.getAll().subscribe({
      next: (data) => { this.ninos = data; this.cargando = false; },
      error: () => { this.error = 'No se pudieron cargar los niños.'; this.cargando = false; }
    });
  }
}
