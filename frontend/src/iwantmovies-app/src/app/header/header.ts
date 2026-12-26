import { HttpClient } from '@angular/common/http';
import { Component, ElementRef, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { Subscription } from 'rxjs';
import { Movie } from '../movie';
import { MovieCard } from '../movie-card/movie-card';

type SearchField = 'title' | 'overview';

interface SearchResponse {
  results: { movies: Movie[]; totalCount: number };
}

@Component({
  imports: [MovieCard, RouterLink],
  selector: 'app-header',
  styleUrl: './header.css',
  templateUrl: './header.html',
  host: {
    '(document:click)': 'closeOnOutsideClick($event)',
    '(keydown.escape)': 'open.set(false)',
  },
})
export class Header {
  private readonly http = inject(HttpClient);
  private readonly element = inject<ElementRef<HTMLElement>>(ElementRef);
  private request?: Subscription;
  protected readonly maxItems = 10;

  protected readonly fields: SearchField[] = ['title', 'overview'];
  protected readonly field = signal<SearchField>('title');
  protected readonly movies = signal<Movie[]>([]);
  protected readonly failed = signal(false);
  protected readonly open = signal(false);

  protected selectField(field: SearchField, query: string): void {
    this.field.set(field);
    if (this.open()) {
      this.search(query);
    }
  }

  protected search(query: string): void {
    // Drop any search still in flight so a slow, older response cannot replace a newer one.
    this.request?.unsubscribe();

    const text = query.trim();
    if (!text) {
      this.open.set(false);
      return;
    }

    const field = this.field();
    this.request = this.http
      .get<SearchResponse>(`http://localhost:7176/movies/search/${field}`, {
        params: { [field]: text, pageNumber: 1, pageSize: this.maxItems },
      })
      .subscribe({
        next: ({ results }) => this.show(results.movies, false),
        error: () => this.show([], true),
      });
  }

  protected closeOnOutsideClick(event: Event): void {
    if (!this.element.nativeElement.contains(event.target as Node)) {
      this.open.set(false);
    }
  }

  private show(movies: Movie[], failed: boolean): void {
    this.movies.set(movies);
    this.failed.set(failed);
    this.open.set(true);
  }
}
