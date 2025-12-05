import { ChangeDetectorRef, Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { GenreService, Genre } from '../../services/genre';
import { MatCardModule } from '@angular/material/card';
import { MatDialog } from '@angular/material/dialog';
import { GenreDialogComponent } from './genres-dialog';
import { ConfirmDialogComponent } from '../authors/comfirm-dialog';

@Component({
  selector: 'app-genres',
  standalone: true,
  imports: [CommonModule, MatCardModule],
  templateUrl: './genres.html',
  styleUrls: ['./genres.css'] // opcional
})
export class GenresComponent implements OnInit {
  genres: Genre[] = [];

  constructor(private genreService: GenreService, private cdr: ChangeDetectorRef,  private dialog: MatDialog) {}

  ngOnInit(): void {
    this.loadGenres();
  }

  loadGenres(): void {
    this.genreService.getAll().subscribe({
      next: data => {
        console.log('Livros recebidos:', data);
        this.genres = data;
        this.cdr.markForCheck();
      },
      error: err => console.error('Erro ao carregar livros:', err)
    });
  }

  openCreateDialog() {
    const dialogRef = this.dialog.open(GenreDialogComponent);
    dialogRef.afterClosed().subscribe(result => {
      if (result) {
        this.genreService.create(result).subscribe(() => this.loadGenres());
      }
    });
  }

  openEditDialog(genre: Genre) {
    const dialogRef = this.dialog.open(GenreDialogComponent, { data: genre });
    dialogRef.afterClosed().subscribe(result => {
      if (result) {
        const updatedGenre: Genre = { ...genre, ...result };
        this.genreService.update(updatedGenre.id, updatedGenre).subscribe(() => this.loadGenres());
      }
    });
  }

  deleteGenre(id: number) {
    const dialogRef = this.dialog.open(ConfirmDialogComponent, {
      data: 'Tem certeza que deseja excluir este gênero?'
    });

    dialogRef.afterClosed().subscribe(result => {
      if (result === true) {
        this.genreService.delete(id).subscribe(() => this.loadGenres());
      }
    });
  }
}
