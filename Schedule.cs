using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace trpo_9_km
{
    public class Schedule
    {
        public int Lesson { get; set; }
        public string Discipline { get; set; } = "";
        public DateOnly? Date { get; set; }
        public TimeOnly TimeStart { get; set; }
        public TimeOnly TimeEnd { get; set; }
        public string Teacher { get; set; } = "";
        public string Auditorium { get; set; } = "";
    }
}
