import { CommonModule } from "@angular/common";
import { Component, Inject, OnInit } from "@angular/core";
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from "@angular/forms";
import { MatButtonModule } from "@angular/material/button";
import { MAT_DIALOG_DATA, MatDialogModule, MatDialogRef } from "@angular/material/dialog";
import { MatInputModule } from "@angular/material/input";
import { MatSelectModule } from "@angular/material/select";
import { Author, AuthorService } from "../../services/author";
import { Genre, GenreService } from "../../services/genre";
import { Book } from "../../services/book";

@Component({
  selector: 'app-book-dialog',
  styleUrls: ['./books.css'],
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    MatDialogModule,
    MatButtonModule,
    MatInputModule,
    MatSelectModule
  ],
  template: `
    <div class="book-dialog-wrapper">
  <h2 class="dialog-title">{{ data ? 'Editar Livro' : 'Adicionar Livro' }}</h2>

  <form [formGroup]="form" (ngSubmit)="save()" class="book-dialog-form">
    <mat-form-field appearance="fill">
      <mat-label>Título</mat-label>
      <input matInput formControlName="title">
    </mat-form-field>

    <mat-form-field appearance="fill">
      <mat-label>Autor</mat-label>
      <mat-select formControlName="authorId">
        <mat-option *ngFor="let a of authors" [value]="a.id">{{ a.name }}</mat-option>
      </mat-select>
    </mat-form-field>

    <mat-form-field appearance="fill">
      <mat-label>Gênero</mat-label>
      <mat-select formControlName="genreId">
        <mat-option *ngFor="let g of genres" [value]="g.id">{{ g.name }}</mat-option>
      </mat-select>
    </mat-form-field>

    <mat-form-field appearance="fill">
      <mat-label>Sinopse</mat-label>
      <textarea matInput formControlName="synopsis" rows="5"></textarea>
    </mat-form-field>

    <div class="dialog-actions">
      <button mat-button mat-dialog-close>Cancelar</button>
      <button mat-raised-button color="primary" type="submit">Salvar</button>
    </div>
  </form>
</div>


  `
})
export class BookDialogComponent implements OnInit {
  form!: FormGroup;
  authors: Author[] = [];
  genres: Genre[] = [];

  constructor(
    private fb: FormBuilder,
    private dialogRef: MatDialogRef<BookDialogComponent>,
    @Inject(MAT_DIALOG_DATA) public data: Book | null,
    private authorService: AuthorService,
    private genreService: GenreService
  ) {}

  ngOnInit(): void {
    this.form = this.fb.group({
      title: [this.data?.title || '', Validators.required],
      authorId: [this.data?.authorId || null, Validators.required],
      genreId: [this.data?.genreId || null, Validators.required],
      synopsis: [this.data?.synopsis || '']
    });

    this.authorService.getAll().subscribe(a => this.authors = a);
    this.genreService.getAll().subscribe(g => this.genres = g);
  }

  save() {
    if (this.form.valid) {
      this.dialogRef.close(this.form.value);
    }
  }
}
