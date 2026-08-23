using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using WorkersApp.ORM;

namespace WorkersApp.GraphInterface_WPF_
{
    public partial class WorkerRatingsWindow : Window
    {
        private readonly Worker _worker;
        private readonly DbCRUD _crud = new DbCRUD();
        private List<string> _allRatings = new List<string>();

        public WorkerRatingsWindow(Worker worker)
        {
            InitializeComponent();
            _worker = worker;
            TitleTxt.Text = $"Оценки: {_worker.Name}";

            LoadRatings();
        }

        private void LoadRatings()
        {
            // Берем список строк оценок (если метод возвращает строку, разбиваем её или приводим)
            var ratingsList = _crud.GetWorkerRatings(_worker.Id);

            _allRatings = ratingsList ?? new List<string>();
            FilterRatings();
        }

        private void FilterRatings()
        {
            string query = SearchRateTextBox.Text?.ToLower().Trim() ?? "";

            if (string.IsNullOrEmpty(query))
            {
                RatingsListBox.ItemsSource = _allRatings;
            }
            else
            {
                RatingsListBox.ItemsSource = _allRatings
                    .Where(r => r != null && r.ToLower().Contains(query))
                    .ToList();
            }

            DeleteRateBtn.IsEnabled = false;
        }

        private void SearchRateTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            FilterRatings();
        }

        private void RatingsListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            DeleteRateBtn.IsEnabled = RatingsListBox.SelectedItem != null;
        }

        private void DeleteRate_Click(object sender, RoutedEventArgs e)
        {
            if (RatingsListBox.SelectedItem is string selectedRating)
            {
                
                var parts = selectedRating.Split(':');

                if (parts.Length > 0 && int.TryParse(parts[0], out int rateId))
                {
                    var result = MessageBox.Show($"Удалить оценку «{selectedRating}»?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);

                    if (result == MessageBoxResult.Yes)
                    {
                        
                        _crud.RemoveWorkerRating(rateId);

                        
                        LoadRatings();
                    }
                }
                else
                {
                    MessageBox.Show("Не удалось определить ID оценки для удаления.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}