using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VideoLibrary.Models;
using VideoLibrary.Services;

namespace VideoLibrary.ViewModels
{
    public class MainViewModel
    {
        public ObservableCollection<Movie> Movies { get; set; }

       
        private MovieService movieService = new MovieService();

        public MainViewModel()
        {
            List<Movie> loadedMovies = movieService.LoadMovies();

            if (loadedMovies.Count > 0)
            {
                Movies = new ObservableCollection<Movie>(loadedMovies);
            }
            else
            {
                Movies = new ObservableCollection<Movie>();

                Movies.Add(new Movie
                {
                    Id = 1,
                    Title = "The Godfather",
                    Director = "Francis Ford",
                    Genre = "Гангстерська драма",
                    Year = 1972,
                    Country = "США",
                    Duration = 175,
                    Rating = 9.2,
                    Description = "Фільм про впливову сицилійсько-американську мафіозну сім'ю Корлеоне"
                });

                Movies.Add(new Movie
                {
                    Id = 2,
                    Title = "The Grand Budapest Hotel",
                    Director = "Wesley Wales",
                    Genre = "Трагікомедія",
                    Year = 2014,
                    Country = "США,Німеччина",
                    Duration = 100,
                    Rating = 8.1,
                    Description = "Фільм про неймовірні пригоди легендарного консьєржа Густава та його вірного юного портьє Зеро"
                });

                Movies.Add(new Movie
                {
                    Id = 3,
                    Title = "The Dark Knight",
                    Director = "Christopher Nolan",
                    Genre = "Супергеройський фільм",
                    Year = 2008,
                    Country = "США,Велика Британія",
                    Duration = 152,
                    Rating = 9.0,
                    Description = "Фільм про боротьбу Бетмена з Джокером у Готем-сіті"
                });
            }
        }
            public void SaveMovies()
        {
            movieService.SaveMovies(Movies);
        }
    }
}
    
    
