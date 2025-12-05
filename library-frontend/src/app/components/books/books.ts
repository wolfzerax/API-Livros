import { ChangeDetectorRef, Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { BookService, Book } from '../../services/book';
import { MatCardModule } from '@angular/material/card';
import { MatPaginatorModule, PageEvent } from '@angular/material/paginator';
import { MatDialog, MatDialogModule } from '@angular/material/dialog';
import { BookDetailDialog } from './book-detail.dialog';
import { BookDialogComponent } from './book-dialog';
import { ConfirmDialogComponent } from '../authors/comfirm-dialog';

@Component({
  selector: 'app-books',
  standalone: true,
  imports: [CommonModule, MatCardModule, MatPaginatorModule, MatDialogModule],
  templateUrl: './books.html',
  styleUrls: ['./books.css']
})
export class BooksComponent implements OnInit {
  books: Book[] = [];
  totalBooks = 0;
  pageSize = 10;
  currentPage = 1;

  constructor(private bookService: BookService, private dialog: MatDialog, private cdr:ChangeDetectorRef) {}

  ngOnInit(): void {
    this.loadBooks();
  }

  loadBooks() {
  this.bookService.getPaged(this.currentPage, this.pageSize).subscribe(res => {
    this.books = res.items;
    this.totalBooks = res.totalCount;
    this.cdr.markForCheck();
  });
}
   onPageChange(event: PageEvent) {
  this.pageSize = event.pageSize;
  this.currentPage = event.pageIndex + 1;
  this.loadBooks();
}

  showDetails(book: Book): void {
    this.dialog.open(BookDetailDialog, {
      data: book,
      width: '500px'
    });
  }

  openCreateDialog() {
    const dialogRef = this.dialog.open(BookDialogComponent);
    dialogRef.afterClosed().subscribe(result => {
      if (result) {
        this.bookService.create(result).subscribe(() => this.loadBooks());
      }
    });
  }

  openEditDialog(book: Book) {
    const dialogRef = this.dialog.open(BookDialogComponent, { data: book });
    dialogRef.afterClosed().subscribe(result => {
      if (result) {
        const updatedBook: Book = { ...book, ...result };
        this.bookService.update(updatedBook.id, updatedBook).subscribe(() => this.loadBooks());
      }
    });
  }

  deleteBook(id: number) {
    const dialogRef = this.dialog.open(ConfirmDialogComponent, {
      data: 'Tem certeza que deseja excluir este livro?'
    });

    dialogRef.afterClosed().subscribe(result => {
      if (result === true) {
        this.bookService.delete(id).subscribe(() => this.loadBooks());
      }
    });
}
}
