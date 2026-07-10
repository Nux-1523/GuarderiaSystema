import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Cuidador } from '../../models/cuidador.model';
import { CuidadorService } from '../../services/cuidador.service';

@Component({
  selector: 'app-cuidadores-list',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './cuidadores-list.component.html'
})
export class CuidadoresListComponent implements OnInit {
  cuidadores: Cuidador[] = [];
  cargando = true;
  error: string | null = null;

  constructor(private cuidadorService: CuidadorService) {}

  ngOnInit(): void {
    this.cuidadorService.getAll().subscribe({
      next: (data) => { this.cuidadores = data; this.cargando = false; },
      error: () => { this.error = 'No se pudieron cargar los cuidadores.'; this.cargando = false; }
    });
  }
}
