using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using WorkersApp.ORM;

namespace WorkersApp.GraphInterface_WPF_
{
    public partial class MainWindow : Window
    {
        private readonly DbCRUD _crud = new DbCRUD();
        private readonly SystemOfRate _sysRate = new SystemOfRate();

        public MainWindow()
        {
            InitializeComponent();
        }

        private async void Window_Loaded(object sender, RoutedEventArgs e)
        {
            await RefreshWorkplaces();
            RefreshMainData();
        }

        // Общий метод обновления данных главного окна
        public void RefreshMainData()
        {
            LoadSelectedWorkers();
            UpdateStats();
        }

        // Обработчик кнопки "Обновить"
        private void RefreshAllData_Click(object sender, RoutedEventArgs e)
        {
            RefreshMainData();
        }

        private async Task RefreshWorkplaces()
        {
            try
            {
                var workplaces = await _crud.CheckWorkPlaces();
                if (WorkplacesListBox != null)
                {
                    WorkplacesListBox.ItemsSource = workplaces;
                    WorkplacesListBox.DisplayMemberPath = "Name";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке отделов: {ex.Message}", "Ошибка БД", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void UpdateStats()
        {
            try
            {
                var stats = _crud.GetWorkplaceStats();
                if (WorkplaceStatsList != null)
                {
                    WorkplaceStatsList.ItemsSource = stats;
                }

                var kpi = _crud.GetDashboardStats();
                if (TotalWorkplacesTxt != null) TotalWorkplacesTxt.Text = kpi.TotalWorkplaces.ToString();
                if (TotalWorkersTxt != null) TotalWorkersTxt.Text = kpi.TotalWorkers.ToString();
                if (TotalJobTypesTxt != null) TotalJobTypesTxt.Text = kpi.TotalJobTypes.ToString();
                if (NewWorkersTxt != null) NewWorkersTxt.Text = kpi.NewWorkersCount.ToString();
            }
            catch
            {
                
            }
        }

        private void WorkplacesListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (RemoveWpBtn != null)
            {
                RemoveWpBtn.IsEnabled = WorkplacesListBox.SelectedItem != null;
            }
            LoadSelectedWorkers();
        }

        private void LoadSelectedWorkers()
        {
            if (WorkplacesListBox?.SelectedItem is Workplace selectedWp)
            {
                var workers = _crud.CheckWorker(selectedWp.Name);
                if (WorkersDataGrid != null)
                {
                    WorkersDataGrid.ItemsSource = workers;
                }
            }
            else
            {
                if (WorkersDataGrid != null)
                {
                    WorkersDataGrid.ItemsSource = null;
                }
            }

            if (SelectedWorkerTextBlock != null) SelectedWorkerTextBlock.Text = "Не выбран";
            if (ApplySituationBtn != null) ApplySituationBtn.IsEnabled = false;
            if (RemoveWorkerBtn != null) RemoveWorkerBtn.IsEnabled = false;
        }

        private async void AddWorkplace_Click(object sender, RoutedEventArgs e)
        {
            string name = WorkplaceNameTextBox.Text.Trim();
            if (!string.IsNullOrEmpty(name))
            {
                await _crud.AddWorkPlace(name);
                WorkplaceNameTextBox.Clear();
                await RefreshWorkplaces();
                RefreshMainData();
            }
            else
            {
                MessageBox.Show("Введите название отдела!", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private async void RemoveWorkplace_Click(object sender, RoutedEventArgs e)
        {
            if (WorkplacesListBox.SelectedItem is Workplace selectedWp)
            {
                var result = MessageBox.Show($"Удалить отдел '{selectedWp.Name}'?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (result == MessageBoxResult.Yes)
                {
                    await _crud.RemoveWorkPlace(selectedWp.Name);
                    await RefreshWorkplaces();
                    RefreshMainData();
                }
            }
        }

        private async void AddWorker_Click(object sender, RoutedEventArgs e)
        {
            if (WorkplacesListBox.SelectedItem is Workplace selectedWp)
            {
                if (string.IsNullOrWhiteSpace(WorkerNameTextBox.Text))
                {
                    MessageBox.Show("Укажите имя сотрудника!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (int.TryParse(WorkerAgeTextBox.Text, out int age))
                {
                    var a = await _crud.AddWorker(
                        WorkerNameTextBox.Text.Trim(),
                        WorkerTypeTextBox.Text.Trim(),
                        age,
                        WorkerDescTextBox.Text.Trim(),
                        selectedWp.Name
                    );
                    if(a == false)
                    {
                        MessageBox.Show(
                           "Возраст должен быть больше 0!",
                           "Ошибка валидации",
                           MessageBoxButton.OK,
                           MessageBoxImage.Error

                          ); ;
                    }

                    WorkerNameTextBox.Clear();
                    WorkerTypeTextBox.Clear();
                    WorkerAgeTextBox.Clear();
                    WorkerDescTextBox.Clear();

                    RefreshMainData();
                }
                else
                {
                    MessageBox.Show("Укажите числовой возраст!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
            else
            {
                MessageBox.Show("Сначала выберите отдел из списка слева!", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private async void RemoveWorker_Click(object sender, RoutedEventArgs e)
        {
            if (WorkersDataGrid.SelectedItem is Worker selectedWorker)
            {
                var result = MessageBox.Show($"Вы уверены, что хотите удалить сотрудника {selectedWorker.Name}?", "Удаление", MessageBoxButton.YesNo, MessageBoxImage.Warning);
                if (result == MessageBoxResult.Yes)
                {
                    await _crud.RemoveWorker(selectedWorker.Name);
                    RefreshMainData();
                }
            }
        }

        private void WorkersDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (WorkersDataGrid.SelectedItem is Worker selectedWorker)
            {
                if (SelectedWorkerTextBlock != null) SelectedWorkerTextBlock.Text = $"{selectedWorker.Name} ({selectedWorker.TypeOfWork})";
                if (ApplySituationBtn != null) ApplySituationBtn.IsEnabled = true;
                if (RemoveWorkerBtn != null) RemoveWorkerBtn.IsEnabled = true;
            }
            else
            {
                if (SelectedWorkerTextBlock != null) SelectedWorkerTextBlock.Text = "Не выбран";
                if (ApplySituationBtn != null) ApplySituationBtn.IsEnabled = false;
                if (RemoveWorkerBtn != null) RemoveWorkerBtn.IsEnabled = false;
            }
        }

        // Открытие карточки сотрудника + Автоматическое обновление при закрытии
        private void WorkersDataGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            DependencyObject dep = (DependencyObject)e.OriginalSource;

            while (dep != null && !(dep is DataGridRow))
            {
                dep = VisualTreeHelper.GetParent(dep);
            }

            if (dep is DataGridRow row && row.Item is Worker selectedWorker)
            {
                string workplaceName = (WorkplacesListBox.SelectedItem is Workplace wp) ? wp.Name : "Не указан";

                WorkerDetailsWindow detailsWin = new WorkerDetailsWindow(selectedWorker, workplaceName)
                {
                    Owner = this
                };

                // Открываем диалоговое окно и после его закрытия пересчитываем статусы
                detailsWin.ShowDialog();
                RefreshMainData();
            }
        }

        private void ApplySituation_Click(object sender, RoutedEventArgs e)
        {
            if (WorkersDataGrid.SelectedItem is Worker selectedWorker && SituationsComboBox.SelectedIndex >= 0)
            {
                int code = SituationsComboBox.SelectedIndex + 1;

                _sysRate.SituationsWorker(code, selectedWorker.Name);
                _sysRate.AddRate(selectedWorker.Name);

                RefreshMainData();
            }
            else
            {
                MessageBox.Show("Выберите сотрудника и событие!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
    }
}