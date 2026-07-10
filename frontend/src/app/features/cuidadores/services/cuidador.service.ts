import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { Cuidador } from '../models/cuidador.model';
import { environment } from '../../../../environments/environment';

@Injectable({ providedIn: 'root' })
export class CuidadorService {
  private readonly apiUrl = `${environment.apiUrl}/cuidadores`;

  constructor(private http: HttpClient) {}

  getAll(): Observable<Cuidador[]> {
    return this.http.get<Cuidador[]>(this.apiUrl);
  }

  getById(id: number): Observable<Cuidador> {
    return this.http.get<Cuidador>(`${this.apiUrl}/${id}`);
  }

  create(cuidador: Cuidador): Observable<Cuidador> {
    return this.http.post<Cuidador>(this.apiUrl, cuidador);
  }

  update(id: number, cuidador: Cuidador): Observable<Cuidador> {
    return this.http.put<Cuidador>(`${this.apiUrl}/${id}`, cuidador);
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`);
  }
}
