import { Component, inject, OnInit } from '@angular/core';
import { MovieService } from '../../services/movie.service';
import { Movie } from '../../models/movie';

@Component({
  selector: 'app-movie-list',
  styleUrl: './movie-list.scss',
  templateUrl: './movie-list.html',
})
export class MovieList implements OnInit {
  private movieService = inject(MovieService);

  movies: Movie[] = [];

  ngOnInit(): void {
    this.movieService.getMovies().subscribe({
      next: (movies) => (this.movies = movies),
      error: (error) => console.error(error),
    });
  }
}
