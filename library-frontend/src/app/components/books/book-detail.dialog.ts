import { Component, Inject } from '@angular/core';
import { MAT_DIALOG_DATA, MatDialogModule } from '@angular/material/dialog';
import { Book } from '../../services/book';
import { CommonModule } from '@angular/common';
import { MatButtonModule } from '@angular/material/button';

@Component({
  selector: 'book-detail-dialog',
  standalone: true,
  imports: [CommonModule, MatDialogModule, MatButtonModule],
  template: `
    <h2 mat-dialog-title>{{ data.title }}</h2>
    <mat-dialog-content>
      <p><strong>Autor:</strong> {{ data.author?.name }}</p>
      <p><strong>Gênero:</strong> {{ data.genre?.name }}</p>
      <p><strong>Sinopse:</strong> {{ data.synopsis || 'Sem sinopse' }}</p>
      <p><strong>Publicado em:</strong> {{ data.publishDate || 'Data não informada' }}</p>
      <p><strong>Criado em:</strong> {{ data.createdAt | date:'short' }}</p>
    </mat-dialog-content>
    <mat-dialog-actions align="end">
      <button mat-button mat-dialog-close>Fechar</button>
    </mat-dialog-actions>
  `
})
export class BookDetailDialog {
  constructor(@Inject(MAT_DIALOG_DATA) public data: Book) {}
}
