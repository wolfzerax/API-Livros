import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

export interface Author {
  id: number;
  name: string;
  bio?: string | null;
  createdAt: string;
  books?: (Book | null)[]; 
}

export interface Genre {
  id: number;
  name: string;
  description?: string | null;
  createdAt: string;
  books?: (Book | null)[];
}

export interface Book {
  id: number;
  title: string;
  synopsis?: string | null;
  publishDate?: string | null;
  authorId: number;
  genreId: number;
  createdAt: string;
  author?: Author;
  genre?: Genre;
}


@Injectable({ providedIn: 'root' })
export class BookService {
  private apiUrl = 'http://localhost:5154/api/v1/Books'; // ajuste conforme sua API

  constructor(private http: HttpClient) {}

  getAll(): Observable<Book[]> {
    return this.http.get<Book[]>(this.apiUrl);
  }

  getById(id: number): Observable<Book> {
    return this.http.get<Book>(`${this.apiUrl}/${id}`);
  }

  create(book: Partial<Book>): Observable<Book> {
    return this.http.post<Book>(this.apiUrl, book);
  }

  update(id: number, book: Partial<Book>): Observable<Book> {
    return this.http.put<Book>(`${this.apiUrl}/${id}`, book);
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`);
  }
  
  getPaged(page: number, pageSize: number): Observable<{ items: Book[]; totalCount: number }> {
    return this.http.get<{ items: Book[]; totalCount: number }>(
      `${this.apiUrl}/paged?page=${page}&pageSize=${pageSize}`
    );
  }

}
