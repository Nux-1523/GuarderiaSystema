import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { Padre } from '../models/padre.model';
import { environment } from '../../../../environments/environment';

@Injectable({ providedIn: 'root' })
export class PadreService {
  private readonly apiUrl = `${environment.apiUrl}/padres`;

  constructor(private http: HttpClient) {}

  getAll(): Observable<Padre[]> {
    return this.http.get<Padre[]>(this.apiUrl);
  }

  getById(id: number): Observable<Padre> {
    return this.http.get<Padre>(`${this.apiUrl}/${id}`);
  }

  create(padre: Padre): Observable<Padre> {
    return this.http.post<Padre>(this.apiUrl, padre);
  }

  update(id: number, padre: Padre): Observable<Padre> {
    return this.http.put<Padre>(`${this.apiUrl}/${id}`, padre);
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`);
  }
}
