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
        private int _numOfValidErrors;
        public bool Valid => _numOfValidErrors == 0;
        private bool _isCreate = true;
        public bool IsCreate
        {
            get => _isCreate;
            set { _isCreate = value; OnPropertyChanged(); }
        }
        private bool _isDate = true;
        public bool IsDate
        {
            get => _isDate;
            set { _isDate = value; OnPropertyChanged(); }
        }

        public SchedulePage(Schedule? schedule, bool date)
        {
            InitializeComponent();

            if (schedule != null)
            {
                this.Schedule = schedule;
                IsCreate = false;
            }
            IsDate = !date;
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (_schedule.TimeStart.AddMinutes(45) > _schedule.TimeEnd)
            {
                MessageBox.Show("Время окончания должно быть больше времени начала на 45 минут");
                return; // добавить в валидацию?
            }

            var subPath = Schedule.Date?.ToString("yyyy-MM-dd");
            DirectoryInfo dirInfo = new DirectoryInfo(path);
            dirInfo.CreateSubdirectory(subPath);

            var dirName = $"{path}/{subPath}";

            var schedules = new List<int>();
            var files = Directory.GetFiles(dirName);
            foreach (var s in files)
            {
                var name = Path.GetFileNameWithoutExtension(s);
                if (int.TryParse(name, out int lesson))
                    schedules.Add(lesson);
            }

            if (schedules.Contains(_schedule.Lesson) && IsCreate)
            {
                MessageBox.Show("Данный урок уже занят");
                return; // надо добавлять в валидацию?
            }

            var file = $"{dirName}/{_schedule.Lesson}.json";

            var options = new JsonSerializerOptions
            {
                WriteIndented = true,
            };

            var json = JsonSerializer.Serialize<Schedule>(_schedule, options);
            File.WriteAllText(file, json);

            MessageBox.Show("Занятие добавлено");
        }

        private void HandleValidationError(object sender, ValidationErrorEventArgs e)
        {
            if (e.Action == ValidationErrorEventAction.Added)
                _numOfValidErrors++;
            else
                _numOfValidErrors--;

            OnPropertyChanged(nameof(Valid));
        }

        private void ComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ComboBox? comboBox = sender as ComboBox;
            if (comboBox == null) return;

            Schedule oldSchedule = _schedule;

            Compiler compiler = new Compiler();
            ScheduleBuilder builder;

            var selected = (comboBox.SelectedItem as ComboBoxItem)?.Content?.ToString();

            switch (selected)
            {
                case "Первая пара":
                    builder = new FirstPair(_schedule.Discipline, _schedule.Teacher, _schedule.Auditorium);
                    Schedule = compiler.Compile(builder);
                    break;
                case "Физкультура":
                    builder = new PhysCulture(_schedule.Discipline, _schedule.Teacher,
                        _schedule.Lesson, _schedule.TimeStart, _schedule.TimeEnd);
                    Schedule = compiler.Compile(builder);
                    break;
                case "Поход":
                    builder = new Hike(_schedule.Discipline, _schedule.Teacher, _schedule.Lesson);
                    Schedule = compiler.Compile(builder);
                    break;
                default:
                    Schedule = oldSchedule;
                    break;
            }
        }

        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
