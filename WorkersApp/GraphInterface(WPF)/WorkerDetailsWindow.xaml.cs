using System.Windows;
using WorkersApp.ORM;

namespace WorkersApp.GraphInterface_WPF_
{
    public partial class WorkerDetailsWindow : Window
    {
        private readonly Worker _worker;

        public WorkerDetailsWindow(Worker worker, string workplaceName)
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
        }

        // Открытие отдельного окна редактирования по кнопке
        private void OpenEdit_Click(object sender, RoutedEventArgs e)
        {
            EditWorkerWindow editWin = new EditWorkerWindow(_worker) { Owner = this };
            editWin.ShowDialog();

            // Перерисовываем актуальные данные после редактирования
            RefreshDisplay();
        }

        private void OpenRatings_Click(object sender, RoutedEventArgs e)
        {
            WorkerRatingsWindow ratingsWin = new WorkerRatingsWindow(_worker) { Owner = this };
            ratingsWin.ShowDialog();
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}