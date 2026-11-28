using System.ComponentModel;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using VideoLibrary.Models;
using VideoLibrary.ViewModels;
using VideoLibrary.Views;

namespace VideoLibrary
{
   
    public partial class MainWindow : Window
    {
        private ICollectionView moviesView;
        public MainWindow()
        {
            InitializeComponent();
            DataContext = new MainViewModel();

            MainViewModel viewModel = (MainViewModel)DataContext;

            moviesView = CollectionViewSource.GetDefaultView(viewModel.Movies);

            moviesView.Filter = FilterMovies;
        }

        private void AddMovieButton_Click(object sender, RoutedEventArgs e)
        {
            AddMovieWindow window = new AddMovieWindow();

            window.Owner = this;

            if (window.ShowDialog() == true)
            {
                MainViewModel viewModel = (MainViewModel)DataContext;

                window.NewMovie.Id = viewModel.Movies.Count > 0
                     ? viewModel.Movies.Max(movie => movie.Id) + 1
                      :1;

                viewModel.Movies.Add(window.NewMovie);

                viewModel.SaveMovies();
            }
        }

        private void DeleteMovieButton_Click(object sender, RoutedEventArgs e)
        {
            if (MoviesDataGrid.SelectedItem == null)
            {
                MessageBox.Show("Спочатку виберіть фільм!",
                                "Увага",
                                MessageBoxButton.OK,
                                MessageBoxImage.Warning);
                return;
            }

            Movie selectedMovie = (Movie)MoviesDataGrid.SelectedItem;

            MessageBoxResult result = MessageBox.Show(
                $"Ви дійсно хочете видалити фільм «{selectedMovie.Title}»?",
                "Підтвердження видалення",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                MainViewModel viewModel = (MainViewModel)DataContext;
                viewModel.Movies.Remove(selectedMovie);

                viewModel.SaveMovies();
            }
        }

        private void EditMovieButton_Click(object sender, RoutedEventArgs e)
        {
            if (MoviesDataGrid.SelectedItem == null)
            {
                MessageBox.Show("Спочатку виберіть фільм!",
                                "Увага",
                                MessageBoxButton.OK,
                                MessageBoxImage.Warning);
                return;
            }

            Movie selectedMovie = (Movie)MoviesDataGrid.SelectedItem;

            AddMovieWindow window = new AddMovieWindow(selectedMovie);

            window.Owner = this;

            if (window.ShowDialog() == true)
            {
                MoviesDataGrid.Items.Refresh();

                MainViewModel viewModel = (MainViewModel)DataContext;

                viewModel.SaveMovies();
            }
        }

        private void txtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (moviesView != null)
            {
                moviesView.Refresh();
            }
        }

        private bool FilterMovies(object item)
        {
            Movie movie = (Movie)item;

            string searchText = txtSearch.Text.Trim();

            string selectedGenre =
                (cmbGenre.SelectedItem as ComboBoxItem)?.Content?.ToString();

            bool matchesTitle = movie.Title.Contains(
                searchText,
                StringComparison.OrdinalIgnoreCase);

            bool matchesGenre =
                string.IsNullOrEmpty(selectedGenre) ||
                selectedGenre == "Усі жанри" ||
                movie.Genre == selectedGenre;

            return matchesTitle && matchesGenre;
        }

        private void cmbGenre_SelectionChanged(
    object sender, SelectionChangedEventArgs e)
        {
            if (moviesView != null)
            {
                moviesView.Refresh();
            }
        }

        private void ApplySorting()
        {
            moviesView.SortDescriptions.Clear();

            string selectedSort =
                (cmbSort.SelectedItem as ComboBoxItem)?.Content.ToString();

            switch (selectedSort)
            {
                case "За назвою (А–Я)":
                    moviesView.SortDescriptions.Add(
                        new SortDescription("Title", ListSortDirection.Ascending));
                    break;

                case "За назвою (Я–А)":
                    moviesView.SortDescriptions.Add(
                        new SortDescription("Title", ListSortDirection.Descending));
                    break;

                case "За роком (спочатку старіші)":
                    moviesView.SortDescriptions.Add(
                        new SortDescription("Year", ListSortDirection.Ascending));
                    break;

                case "За роком (спочатку новіші)":
                    moviesView.SortDescriptions.Add(
                        new SortDescription("Year", ListSortDirection.Descending));
                    break;

                case "За рейтингом (від меншого)":
                    moviesView.SortDescriptions.Add(
                        new SortDescription("Rating", ListSortDirection.Ascending));
                    break;

                case "За рейтингом (від більшого)":
                    moviesView.SortDescriptions.Add(
                        new SortDescription("Rating", ListSortDirection.Descending));
                    break;
            }

            moviesView.Refresh();
        }

        private void cmbSort_SelectionChanged(
    object sender, SelectionChangedEventArgs e)
        {
            if (moviesView != null && cmbSort.SelectedItem != null)
            {
                ApplySorting();
            }
        }

    }
}