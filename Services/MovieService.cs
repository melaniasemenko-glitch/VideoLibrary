using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using VideoLibrary.Models;

namespace VideoLibrary.Services
{
    public class MovieService
    {
        private readonly string filePath = "movies.json";


        public void SaveMovies(IEnumerable<Movie> movies)
        {
            try
            {
                string json = JsonSerializer.Serialize(
                    movies,
                    new JsonSerializerOptions
                    {
                        WriteIndented = true
                    });

                File.WriteAllText(filePath, json);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Не вдалося зберегти фільми!\n" + ex.Message,
                    "Помилка збереження",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }


        public List<Movie> LoadMovies()
        {
            try
            {
                if (!File.Exists(filePath))
                {
                    return new List<Movie>();
                }

                string json = File.ReadAllText(filePath);

                return JsonSerializer.Deserialize<List<Movie>>(json)
                       ?? new List<Movie>();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Не вдалося завантажити фільми!\n" + ex.Message,
                    "Помилка!",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return new List<Movie>();
            }
        }
    }
}
