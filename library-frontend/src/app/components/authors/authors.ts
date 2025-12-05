import { ChangeDetectorRef, Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { AuthorService, Author } from '../../services/author';
import { MatCardModule } from '@angular/material/card';
import { MatDialog } from '@angular/material/dialog';
import { AuthorDialogComponent } from './author-dialog';
import { ConfirmDialogComponent } from './comfirm-dialog';

@Component({
  selector: 'app-authors',
  standalone: true,
  imports: [CommonModule, MatCardModule],
  templateUrl: './authors.html',
  styleUrls: ['./authors.css']
})
export class AuthorsComponent implements OnInit {
  authors: Author[] = [];

  constructor(private authorService: AuthorService, private dialog: MatDialog, private cdr :ChangeDetectorRef) {}

  ngOnInit(): void {
    this.loadAuthors();
  }

  loadAuthors() {
    this.authorService.getAll().subscribe({
      next: data => {
        console.log('Livros recebidos:', data);
        this.authors = data;
        this.cdr.markForCheck();
      },
      error: err => console.error('Erro ao carregar livros:', err)
    });;
  }

  openCreateDialog() {
    const dialogRef = this.dialog.open(AuthorDialogComponent);
    dialogRef.afterClosed().subscribe(result => {
      if (result) {
        this.authorService.create(result).subscribe(() => this.loadAuthors());
      }
    });
  }

  openEditDialog(author: Author) {
  const dialogRef = this.dialog.open(AuthorDialogComponent, { data: author });

  dialogRef.afterClosed().subscribe(result => {
    console.log('Resultado do dialog:', result);
    if (result) {
      const updatedAuthor: Author = { ...author, ...result };
      this.authorService.update(updatedAuthor.id, updatedAuthor).subscribe({
        next: () => this.loadAuthors(),
        error: err => console.error('Erro ao atualizar autor:', err)
      });
    }
  });
}

  deleteAuthor(id: number) {
  const dialogRef = this.dialog.open(ConfirmDialogComponent, {
    data: 'Tem certeza que deseja excluir este autor?'
  });

  dialogRef.afterClosed().subscribe(result => {
    if (result) {
      this.authorService.delete(id).subscribe(() => this.loadAuthors());
    }
  });
}

}



