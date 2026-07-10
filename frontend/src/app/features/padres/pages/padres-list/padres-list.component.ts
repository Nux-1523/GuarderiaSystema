import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Padre } from '../../models/padre.model';
import { PadreService } from '../../services/padre.service';

@Component({
  selector: 'app-padres-list',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './padres-list.component.html'
})
export class PadresListComponent implements OnInit {
  padres: Padre[] = [];
  cargando = true;
  error: string | null = null;

  constructor(private padreService: PadreService) {}

  ngOnInit(): void {
    this.padreService.getAll().subscribe({
      next: (data) => { this.padres = data; this.cargando = false; },
      error: () => { this.error = 'No se pudieron cargar los padres.'; this.cargando = false; }
    });
  }
}
