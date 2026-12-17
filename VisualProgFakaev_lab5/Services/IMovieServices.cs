using System.Collections.ObjectModel;
using VisualProgFakaev_lab5.Models;

namespace VisualProgFakaev_lab5.Services
{
    public interface IMovieService
    {
        ObservableCollection<Movie> Movies { get; }
        Movie? GetById(int id);
        void Add(Movie movie);
        void Update(Movie movie);
        void Delete(int id);
    }
}
