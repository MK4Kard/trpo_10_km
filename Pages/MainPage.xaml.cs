using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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
        public Schedule? SelectedSchedule { get; set; }

        public MainPage()
        {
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
            NavigationService.Navigate(new SchedulePage(null));
        }

        private void Update_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedSchedule == null)
            {
                MessageBox.Show("Выберите занятие");
                return;
            }

            NavigationService.Navigate(new SchedulePage(SelectedSchedule));
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            
        }

        private void Copy_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}
