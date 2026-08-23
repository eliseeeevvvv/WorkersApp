using System.Windows;
using WorkersApp.ORM;

namespace WorkersApp.GraphInterface_WPF_
{
    public partial class EditWorkerWindow : Window
    {
        private readonly Worker _worker;
        private readonly DbCRUD _crud = new DbCRUD();

        public EditWorkerWindow(Worker worker)
        {
            InitializeComponent();
            _worker = worker;
            RefreshDisplay();
        }

        private void RefreshDisplay()
        {
            NameTxt.Text = _worker.Name;
            AgeTxt.Text = _worker.Age.ToString();
            TypeTxt.Text = _worker.TypeOfWork;
            DescTxt.Text = string.IsNullOrEmpty(_worker.Description) ? "Нет описания" : _worker.Description;

            EditNamePanel.Visibility = Visibility.Collapsed;
            EditAgePanel.Visibility = Visibility.Collapsed;
            EditTypePanel.Visibility = Visibility.Collapsed;
            EditDescPanel.Visibility = Visibility.Collapsed;
        }

        // 1. Имя
        private void EditName_Click(object sender, RoutedEventArgs e) { EditNameInput.Text = _worker.Name; EditNamePanel.Visibility = Visibility.Visible; }
        private void SaveName_Click(object sender, RoutedEventArgs e)
        {
            string val = EditNameInput.Text.Trim();
            if (!string.IsNullOrEmpty(val))
            {
                _crud.UpdateWorker(_worker.Id, 1, val);
                
                RefreshDisplay();
            }
        }

        // 2. Возраст
        private void EditAge_Click(object sender, RoutedEventArgs e) { EditAgeInput.Text = _worker.Age.ToString(); EditAgePanel.Visibility = Visibility.Visible; }
        private void SaveAge_Click(object sender, RoutedEventArgs e)
        {
            if (int.TryParse(EditAgeInput.Text.Trim(), out int val))
            {
                var a = _crud.UpdateWorker(_worker.Id, 2, val);
                if(a == false)
                {
                    MessageBox.Show(
                           "Возраст должен быть больше 0!",
                           "Ошибка валидации",
                           MessageBoxButton.OK,
                           MessageBoxImage.Error

                          ); ;
                }
                RefreshDisplay();
            }
        }

        // 3. Описание
        private void EditDesc_Click(object sender, RoutedEventArgs e) { EditDescInput.Text = _worker.Description; EditDescPanel.Visibility = Visibility.Visible; }
        private void SaveDesc_Click(object sender, RoutedEventArgs e)
        {
            string val = EditDescInput.Text.Trim();
            _crud.UpdateWorker(_worker.Id, 3, val);
            
            RefreshDisplay();
        }

        // 4. Должность
        private void EditType_Click(object sender, RoutedEventArgs e) { EditTypeInput.Text = _worker.TypeOfWork; EditTypePanel.Visibility = Visibility.Visible; }
        private void SaveType_Click(object sender, RoutedEventArgs e)
        {
            string val = EditTypeInput.Text.Trim();
            if (!string.IsNullOrEmpty(val))
            {
                _crud.UpdateWorker(_worker.Id, 4, val);
                
                RefreshDisplay();
            }
        }

        private void CancelEdit_Click(object sender, RoutedEventArgs e) => RefreshDisplay();
        private void Close_Click(object sender, RoutedEventArgs e) => this.Close();
    }
}