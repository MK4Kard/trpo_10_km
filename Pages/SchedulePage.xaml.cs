using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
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

namespace trpo_9_km.Pages
{
    /// <summary>
    /// Логика взаимодействия для SchedulePage.xaml
    /// </summary>
    public partial class SchedulePage : Page, INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        private static string path = "Schedules";
        private Schedule _schedule = new();
        public Schedule Schedule
        {
            get => _schedule;
            set { _schedule = value; OnPropertyChanged(); }
        }
        public bool Valid { get; set; } = false;
        public bool IsCreate { get; set; } = true; 

        public SchedulePage(Schedule? schedule)
        {
            InitializeComponent();
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (_schedule.TimeStart.AddMinutes(45) >= _schedule.TimeEnd)
            {
                MessageBox.Show("Время окончания должно быть больше времени начала на 45 минут");
                return; // добавить в валидацию?
            }

            var subPath = $"{Schedule.Date.ToString()}";
            DirectoryInfo dirInfo = new DirectoryInfo(path);
            dirInfo.CreateSubdirectory(subPath);

            var dirName = $"{path}/{subPath}";

            var schedules = new List<int>();
            var files = Directory.GetFiles(dirName);
            foreach (var s in files)
            {
                var notDir = s.Substring(dirName.Length + 1);
                schedules.Add(Convert.ToInt32(notDir.Substring(0, notDir.Length - 5)));
            }

            if (schedules.Contains(Schedule.Lesson) && IsCreate)
            {
                MessageBox.Show("Данный урок уже занят");
                return; // надо добавлять в валидацию?
            }

            var file = $"{dirName}/{Schedule.Lesson}.json";

            var options = new JsonSerializerOptions
            {
                WriteIndented = true,
            };

            var json = JsonSerializer.Serialize<Schedule>(_schedule, options);
            File.WriteAllTextAsync(file, json);

            MessageBox.Show("Занятие добавлено");
        }

        protected void OnPropertyChanged([CallerMemberName] string?  propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
