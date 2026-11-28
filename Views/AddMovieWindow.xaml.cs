using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using VideoLibrary.Models;

namespace VideoLibrary.Views
{
   
    public partial class AddMovieWindow : Window
    {
        public Movie NewMovie { get; private set; }

        private Movie editingMovie;
        public AddMovieWindow()
        {
            InitializeComponent();

            
        }
        public AddMovieWindow(Movie movie)
        {
            InitializeComponent();

            editingMovie = movie;

            txtTitle.Text = movie.Title;
            txtDirector.Text = movie.Director;
            txtGenre.Text = movie.Genre;
            txtYear.Text = movie.Year.ToString();
            txtCountry.Text = movie.Country;
            txtDuration.Text = movie.Duration.ToString();

            txtRating.Text = movie.Rating.ToString(
                System.Globalization.CultureInfo.InvariantCulture);

            txtDescription.Text = movie.Description;

            Title = "Редагувати фільм";
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            
            if (string.IsNullOrWhiteSpace(txtTitle.Text) ||
                string.IsNullOrWhiteSpace(txtDirector.Text) ||
                string.IsNullOrWhiteSpace(txtGenre.Text) ||
                string.IsNullOrWhiteSpace(txtYear.Text) ||
                string.IsNullOrWhiteSpace(txtCountry.Text) ||
                string.IsNullOrWhiteSpace(txtDuration.Text) ||
                string.IsNullOrWhiteSpace(txtRating.Text))
            {
                MessageBox.Show("Заповніть усі обов'язкові поля!",
                                "Помилка",
                                MessageBoxButton.OK,
                                MessageBoxImage.Warning);
                return;
            }

            
            string ratingText = txtRating.Text.Trim().Replace(',', '.');

            if (!int.TryParse(txtYear.Text, out int year) ||
                !int.TryParse(txtDuration.Text, out int duration) ||
                !double.TryParse(ratingText,
                    System.Globalization.NumberFormatInfo.InvariantInfo,
                    out double rating))
            {
                MessageBox.Show("Перевірте правильність числових даних!",
                                "Помилка",
                                MessageBoxButton.OK,
                                MessageBoxImage.Warning);
                return;
            }

            
            if (year < 1888 || year > DateTime.Now.Year ||
                duration <= 0 ||
                double.IsNaN(rating) ||
                double.IsInfinity(rating) ||
                rating < 0 || rating > 10)
            {
                MessageBox.Show("Перевірте рік, тривалість та рейтинг!",
                                "Помилка",
                                MessageBoxButton.OK,
                                MessageBoxImage.Warning);
                return;
            }

            
            if (editingMovie == null)
            {
                NewMovie = new Movie
                {
                    Title = txtTitle.Text.Trim(),
                    Director = txtDirector.Text.Trim(),
                    Genre = txtGenre.Text.Trim(),
                    Year = year,
                    Country = txtCountry.Text.Trim(),
                    Duration = duration,
                    Rating = rating,
                    Description = txtDescription.Text.Trim()
                };
            }
            else
            {
                
                editingMovie.Title = txtTitle.Text.Trim();
                editingMovie.Director = txtDirector.Text.Trim();
                editingMovie.Genre = txtGenre.Text.Trim();
                editingMovie.Year = year;
                editingMovie.Country = txtCountry.Text.Trim();
                editingMovie.Duration = duration;
                editingMovie.Rating = rating;
                editingMovie.Description = txtDescription.Text.Trim();
            }

            DialogResult = true;
        }
    }
}
