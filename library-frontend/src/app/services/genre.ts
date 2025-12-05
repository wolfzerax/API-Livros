import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

export interface Genre {
  id: number;
  name: string;
  description: string | null;
  createdAt: string;
  books: any[]; // ou defina um tipo Book se quiser detalhar
}


@Injectable({
  providedIn: 'root'
})
export class GenreService {
  private apiUrl = 'http://localhost:5154/api/v1/Genres'; // ajuste conforme sua API

  constructor(private http: HttpClient) {}

  getAll(): Observable<Genre[]> {
    return this.http.get<Genre[]>(this.apiUrl);
  }

  create(genre: Partial<Genre>): Observable<Genre> {
    return this.http.post<Genre>(this.apiUrl, genre);
  }

  update(id: number, genre: Partial<Genre>): Observable<Genre> {
    return this.http.put<Genre>(`${this.apiUrl}/${id}`, genre);
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`);
  }
}
