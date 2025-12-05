import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatToolbarModule } from '@angular/material/toolbar';
import { MatButtonModule } from '@angular/material/button';
import { BooksComponent } from '../../books/books';
import { GenresComponent } from '../../genres/genres';
import { AuthorsComponent } from '../../authors/authors';

@Component({
  selector: 'app-home',
  standalone: true,
  imports: [
    CommonModule,
    MatToolbarModule,
    MatButtonModule,
    BooksComponent,
    GenresComponent,
    AuthorsComponent
  ],
  templateUrl: './home.html',
  styleUrls: ['./home.css']
})
export class HomeComponent {
  view: 'books' | 'genres' | 'authors' | null = null;

  show(section: 'books' | 'genres' | 'authors') {
    this.view = section;
  }
}
