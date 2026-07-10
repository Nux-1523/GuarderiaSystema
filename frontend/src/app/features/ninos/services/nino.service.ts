import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { Nino } from '../models/nino.model';
import { environment } from '../../../../environments/environment';

@Injectable({ providedIn: 'root' })
export class NinoService {
  private readonly apiUrl = `${environment.apiUrl}/ninos`;

  constructor(private http: HttpClient) {}

  getAll(): Observable<Nino[]> {
    return this.http.get<Nino[]>(this.apiUrl);
  }

  getById(id: number): Observable<Nino> {
    return this.http.get<Nino>(`${this.apiUrl}/${id}`);
  }

  getByPadre(padreId: number): Observable<Nino[]> {
    return this.http.get<Nino[]>(`${this.apiUrl}/por-padre/${padreId}`);
  }

  getByGrupo(grupo: string): Observable<Nino[]> {
    return this.http.get<Nino[]>(`${this.apiUrl}/por-grupo/${grupo}`);
  }

  create(nino: Nino): Observable<Nino> {
    return this.http.post<Nino>(this.apiUrl, nino);
  }

  update(id: number, nino: Nino): Observable<Nino> {
    return this.http.put<Nino>(`${this.apiUrl}/${id}`, nino);
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`);
  }
}
