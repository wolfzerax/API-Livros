import { Routes } from '@angular/router';
import { GenresComponent } from './components/genres/genres';
import { AuthorsComponent } from './components/authors/authors';
import { BooksComponent } from './components/books/books';
import { HomeComponent } from './components/home/home/home';


export const routes: Routes = [
  { path: '', component: HomeComponent },
  { path: 'genres', component: GenresComponent },
  { path: 'authors', component: AuthorsComponent },
  { path: 'books', component: BooksComponent }
];
