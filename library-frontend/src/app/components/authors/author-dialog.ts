import { CommonModule } from "@angular/common";
import { Component, Inject } from "@angular/core";
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from "@angular/forms";
import { MatButtonModule } from "@angular/material/button";
import { MAT_DIALOG_DATA, MatDialogModule, MatDialogRef } from "@angular/material/dialog";
import { Author } from "../../services/author";
import { MatInputModule } from '@angular/material/input';



@Component({
  selector: 'app-author-dialog',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, MatDialogModule, MatButtonModule, MatInputModule],
  template: `
    <h2 mat-dialog-title>{{ data ? 'Editar Autor' : 'Adicionar Autor' }}</h2>
    <form [formGroup]="form" (ngSubmit)="save()">
      <mat-form-field>
        <mat-label>Nome</mat-label>
        <input matInput formControlName="name">
      </mat-form-field>

      <mat-form-field>
        <mat-label>Biografia</mat-label>
        <textarea matInput formControlName="bio"></textarea>
      </mat-form-field>

      <mat-dialog-actions align="end">
        <button mat-button mat-dialog-close>Cancelar</button>
        <button mat-raised-button color="primary" type="submit">Salvar</button>
      </mat-dialog-actions>
    </form>
  `
})
export class AuthorDialogComponent {
  form!: FormGroup;

 constructor(
  private fb: FormBuilder,
  private dialogRef: MatDialogRef<AuthorDialogComponent>,
  @Inject(MAT_DIALOG_DATA) public data: Author | null
) {
  this.form = this.fb.group({
    name: [data?.name || '', Validators.required],
    bio: [data?.bio || '']
  });
}

save() {
  if (this.form.valid) {
    this.dialogRef.close(this.form.value);
  }
}
}

