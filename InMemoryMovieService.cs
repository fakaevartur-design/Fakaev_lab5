using System.Collections.ObjectModel;
using VisualProgFakaev_lab5.Models;

namespace VisualProgFakaev_lab5.Services
{
    public class InMemoryMovieService : IMovieService
    {
        private readonly object _lock = new();

        public ObservableCollection<Movie> Movies { get; } = new()
        {
            new Movie { Id = 1, Title = "Начало", Director = "Кристофер Нолан", ReleaseYear = 2010, Rating = 8.8 },
            new Movie { Id = 2, Title = "Побег из Шоушенка", Director = "Фрэнк Дарабонт", ReleaseYear = 1994, Rating = 9.3 },
            new Movie { Id = 3, Title = "Интерстеллар", Director = "Кристофер Нолан", ReleaseYear = 2014, Rating = 8.7 }
        };

        public Movie? GetById(int id)
        {
            lock (_lock)
            {
                return Movies.FirstOrDefault(m => m.Id == id);
            }
        }

        public void Add(Movie movie)
        {
            lock (_lock)
            {
                movie.Id = Movies.Any() ? Movies.Max(m => m.Id) + 1 : 1;
                Movies.Add(movie);
            }
        }

        public void Update(Movie updatedMovie)
        {
            lock (_lock)
            {
                var index = -1;
                for (int i = 0; i < Movies.Count; i++)
                {
                    if (Movies[i].Id == updatedMovie.Id)
                    {
                        index = i;
                        break;
                    }
                }

                if (index != -1)
                {
                    Movies[index] = new Movie
                    {
                        Id = updatedMovie.Id,
                        Title = updatedMovie.Title,
                        Director = updatedMovie.Director,
                        ReleaseYear = updatedMovie.ReleaseYear,
                        Rating = updatedMovie.Rating
                    };
                }
            }
        }

        public void Delete(int id)
        {
            lock (_lock)
            {
                var movie = Movies.FirstOrDefault(m => m.Id == id);
                if (movie != null)
                {
                    Movies.Remove(movie);
                }
            }
        }
    }
}
