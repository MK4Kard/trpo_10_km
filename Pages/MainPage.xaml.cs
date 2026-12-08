using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace trpo_9_km.Pages
{
    /// <summary>
    /// Логика взаимодействия для MainPage.xaml
    /// </summary>
    public partial class MainPage : Page
    {
        private static string path = "Schedules";
        public ObservableCollection<Schedule> Schedules { get; set; } = new();
        public ICollectionView schedulesView { get; set; }
        public Schedule? SelectedSchedule { get; set; }
        public DateTime SelectedDate { get; set; } = DateTime.Now;

        public MainPage()
        {
            schedulesView = CollectionViewSource.GetDefaultView(Schedules);
            schedulesView.Filter = FilterForms;
            
            LoadFiles();
            InitializeComponent();
        }

        private void LoadFiles()
        {
            var dirs = Directory.GetDirectories(path);
            foreach (var d in dirs)
            {
                var files = Directory.GetFiles(d);
                foreach (var f in files)
                {
                    string json = File.ReadAllText(f);
                    Schedule? file = JsonSerializer.Deserialize<Schedule>(json);
                    Schedules.Add(file);
                }
            }
        }

        private void Create_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new SchedulePage(null, false));
        }

        private void Update_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedSchedule == null)
            {
                MessageBox.Show("Выберите занятие");
                return;
            }

            NavigationService.Navigate(new SchedulePage(SelectedSchedule, false));
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedSchedule == null)
            {
                MessageBox.Show("Выберите занятие");
                return;
            }

            var dateFolder = SelectedSchedule.Date?.ToString("yyyy-MM-dd");
            var pathDel = path + $"/{dateFolder}/{SelectedSchedule.Lesson}.json";
            File.Delete(pathDel);
            Schedules.Remove(SelectedSchedule);
        }

        private void Copy_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedSchedule == null)
            {
                MessageBox.Show("Выберите занятие");
                return;
            }

            Schedule clonedSchedule = SelectedSchedule.Clone(DateOnly.FromDateTime(DateTime.Now.AddDays(1)),
                SelectedSchedule.TimeStart, SelectedSchedule.TimeEnd);

            NavigationService.Navigate(new SchedulePage(clonedSchedule, true));
        }

        public bool FilterForms(object obj)
        {
            if (obj is not Schedule)
                return false;

            var schedule = (Schedule)obj;

            if (schedule.Date != DateOnly.FromDateTime(SelectedDate))
                return false;

            return true;
        }

        private void DatePicker_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
        {
            schedulesView.Refresh();
        }
    }
}
